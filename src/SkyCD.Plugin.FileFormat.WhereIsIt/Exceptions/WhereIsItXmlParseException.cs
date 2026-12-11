using System;

namespace SkyCD.Plugin.FileFormat.WhereIsIt.Exceptions;

public sealed class WhereIsItXmlParseException(Exception innerException)
    : WhereIsItMalformedDocumentException("The XML catalog could not be parsed.", innerException);
