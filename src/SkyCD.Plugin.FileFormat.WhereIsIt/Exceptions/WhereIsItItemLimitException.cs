using System.Collections.Generic;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.WhereIsIt.Exceptions;

public sealed class WhereIsItItemLimitException(int limit)
    : WhereIsItMalformedDocumentException($"Where Is It? XML report exceeds the maximum supported item count of {limit}."), IExceptionTranslationArguments
{
    public IReadOnlyList<object> TranslationArguments { get; } = [limit];
}
