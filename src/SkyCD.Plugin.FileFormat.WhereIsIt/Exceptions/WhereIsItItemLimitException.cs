namespace SkyCD.Plugin.FileFormat.WhereIsIt.Exceptions;

public sealed class WhereIsItItemLimitException(int limit)
    : WhereIsItMalformedDocumentException($"Where Is It? XML report exceeds the maximum supported item count of {limit}.");
