using System.Collections.Generic;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.WhereIsIt.Exceptions;

public sealed class WhereIsItDepthLimitException(int limit)
    : WhereIsItMalformedDocumentException($"Where Is It? XML report nesting exceeds the maximum supported depth of {limit}."), IExceptionTranslationArguments
{
    public IReadOnlyList<object> TranslationArguments { get; } = [limit];
}
