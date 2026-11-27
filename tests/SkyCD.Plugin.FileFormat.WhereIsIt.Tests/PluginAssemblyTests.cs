using SkyCD.Testing;
using Xunit;

namespace SkyCD.Plugin.FileFormat.WhereIsIt.Tests;

public sealed class PluginAssemblyTests
{
    [Fact]
    public void AssemblyExposesPluginCapabilities()
    {
        var metadata = PluginAssemblyMetadata.Inspect(System.Reflection.Assembly.Load("SkyCD.Plugin.FileFormat.WhereIsIt"));

        Assert.NotEmpty(metadata.CapabilityTypes);
    }
}
