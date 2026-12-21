using SkyCD.SDK.Localization;
using System;
using SkyCD.SDK.Plugins;

namespace SkyCD.Plugin.FileFormat.WhereIsIt;

public sealed class WhereIsItTranslations : IPluginCapability
{
    public WhereIsItTranslations(ITranslationService registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(WhereIsItTranslations).Assembly,
            "SkyCD.Plugin.FileFormat.WhereIsIt.Translations."));
    }
}
