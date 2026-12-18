using System;
using System.IO;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SkyCD.SDK.Capabilities.Catalog;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.FileFormats;
using SkyCD.Plugin.FileFormat.WhereIsIt.Exceptions;
using SkyCD.Plugin.FileFormat.WhereIsIt.Import;
using SkyCD.Plugin.FileFormat.WhereIsIt.Parsing;

namespace SkyCD.Plugin.FileFormat.WhereIsIt;

/// <summary>
/// File format capability plugin for importing Where Is It? XML reports (read-only).
/// </summary>
public sealed class WhereIsItPlugin : IFileReader, IContentAwareFileFormatCapability
{
    public FileFormatDescriptor SupportedFormat =>
        new(
            FormatId: "whereisit-xml-report",
            DisplayName: "Where Is It? XML Report (*.xml)",
            Extensions: [".xml"],
            MimeTypes: ["text/xml", "application/xml", "application/vnd.whereisit.report+xml"],
            CanRead: true,
            CanWrite: false);

    /// <summary>
    /// Inspects the stream content to verify it is a Where Is It? XML report.
    /// Preserves the stream position.
    /// </summary>
    public bool CanHandleContent(Stream stream, string? fileName = null)
    {
        if (!stream.CanRead)
        {
            return false;
        }

        var initialPosition = stream.CanSeek ? stream.Position : -1;
        try
        {
            return WhereIsItRecognizer.IsWhereIsItXml(stream);
        }
        catch
        {
            return false;
        }
        finally
        {
            if (initialPosition >= 0 && stream.CanSeek)
            {
                stream.Position = initialPosition;
            }
        }
    }

    public FileReadResult ReadAsync(string sourcePath, CancellationToken cancellationToken = default)
    {
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal);
        return new FileReadResult(ReadRecordsAsync(sourcePath, metadata, cancellationToken), metadata.AsReadOnly());
    }

    private async IAsyncEnumerable<CatalogRecord> ReadRecordsAsync(string path,
        Dictionary<string, object?> metadata, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await using var source = File.OpenRead(path);
        if (!CanHandleContent(source))
        {
            throw new WhereIsItUnsupportedSchemaException();
        }

        var document = await Task.Run(() => WhereIsItHierarchyBuilder.Compose(
            WhereIsItParser.Parse(source, cancellationToken)), cancellationToken).ConfigureAwait(false);
        foreach (var row in document.Rows)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return new CatalogRecord((string)row["id"]!, (string)row["name"]!, row["type"] switch
            {
                "media" => CatalogRecordKind.Media,
                "folder" => CatalogRecordKind.Folder,
                _ => CatalogRecordKind.File
            })
            {
                ParentId = (string?)row["parentId"],
                Size = (long)row["size"]!,
                ChildrenCount = (long)row["childrenCount"]!,
                Properties = new SkyCD.SDK.Properties.PropertiesCollection((Dictionary<string, object?>)row["properties"]!)
            };
        }

        metadata["importSummary"] = document.Summary;
    }
}
