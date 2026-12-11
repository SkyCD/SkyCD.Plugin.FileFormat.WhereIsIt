using System;
using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.WhereIsIt;

public sealed class WhereIsItTranslations : IPluginCapability
{
    public WhereIsItTranslations(ITranslationRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(WhereIsItTranslations).Assembly,
            "SkyCD.Plugin.FileFormat.WhereIsIt.Translations."));
    }
}
