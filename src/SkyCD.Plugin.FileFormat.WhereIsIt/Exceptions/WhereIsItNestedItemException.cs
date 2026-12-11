namespace SkyCD.Plugin.FileFormat.WhereIsIt.Exceptions;

public sealed class WhereIsItNestedItemException()
    : WhereIsItMalformedDocumentException("Nested ITEM elements are not supported.");
