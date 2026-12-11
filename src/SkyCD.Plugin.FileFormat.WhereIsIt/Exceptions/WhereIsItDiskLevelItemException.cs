namespace SkyCD.Plugin.FileFormat.WhereIsIt.Exceptions;

public sealed class WhereIsItDiskLevelItemException(string? rawItemType)
    : WhereIsItMalformedDocumentException($"incompatible kind of report: disk-level ITEM entries are not importable (ItemType=\"{rawItemType}\").");
