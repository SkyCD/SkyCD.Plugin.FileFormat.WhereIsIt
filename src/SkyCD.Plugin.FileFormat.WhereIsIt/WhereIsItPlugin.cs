using System;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;
using System.IO;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.FileFormats;
using SkyCD.SDK.FileFormats.Detection;
using SkyCD.SDK.FileFormats.Reading;
using SkyCD.Plugin.FileFormat.WhereIsIt.Exceptions;
using SkyCD.Plugin.FileFormat.WhereIsIt.Import;
using SkyCD.Plugin.FileFormat.WhereIsIt.Parsing;

namespace SkyCD.Plugin.FileFormat.WhereIsIt;

/// <summary>
/// File format capability plugin for importing Where Is It? XML reports (read-only).
/// </summary>
public sealed class WhereIsItPlugin : IFileReaderCapability, IContentAwareFileFormatCapability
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

    public async Task ReadAsync(string sourcePath, ICatalog catalog, CancellationToken cancellationToken = default)
    {
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal);
        await catalog.Items.ReplaceAsync(ReadRecordsAsync(sourcePath, metadata, cancellationToken), cancellationToken);
        foreach (var (name, value) in metadata)
        {
            catalog.Properties[name] = value;
        }
    }

    private async IAsyncEnumerable<CatalogItem> ReadRecordsAsync(string path,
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
            yield return new CatalogItem((string)row["id"]!, (string)row["name"]!, row["type"] switch
            {
                "media" => CatalogItemKind.Media,
                "folder" => CatalogItemKind.Folder,
                _ => CatalogItemKind.File
            })
            {
                ParentId = (string?)row["parentId"],
                Size = (long)row["size"]!,
                ChildrenCount = (long)row["childrenCount"]!,
                Properties = new SkyCD.SDK.Database.Catalog.Properties.PropertiesCollection((Dictionary<string, object?>)row["properties"]!)
            };
        }

        metadata["importSummary"] = document.Summary;
    }
}
