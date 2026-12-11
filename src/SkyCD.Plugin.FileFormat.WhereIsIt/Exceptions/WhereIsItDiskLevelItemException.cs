using System.Collections.Generic;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.WhereIsIt.Exceptions;

public sealed class WhereIsItDiskLevelItemException(string? rawItemType)
    : WhereIsItMalformedDocumentException($"incompatible kind of report: disk-level ITEM entries are not importable (ItemType=\"{rawItemType}\")."), IExceptionTranslationArguments
{
    public IReadOnlyList<object> TranslationArguments { get; } = [rawItemType ?? string.Empty];
}
