namespace SkyCD.Plugin.FileFormat.WhereIsIt.Exceptions;

public sealed class WhereIsItMissingReportRootException()
    : WhereIsItMalformedDocumentException("XML document has no report root element.");
