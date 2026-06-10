using Xunit;

namespace WindowsAppSDK.ML.AgilityPrototype.Tests;

public class AgilityRuntimeResolverTests
{
    [Fact]
    public void Resolve_WhenRuntimePackagePresent_PrefersRuntimePackage()
    {
        var platform = new FakeMachineLearningPlatform
        {
            SelfContainedVersion = new Version(1, 2, 0, 0),
            RuntimePackage = new RuntimePackageInfo(
                "Microsoft.WindowsAppRuntime.1.7_8wekyb3d8bbwe",
                new Version(1, 7, 250, 606)),
        };

        MachineLearningVersionInfo info = AgilityRuntimeResolver.Resolve(platform);

        Assert.Equal(MachineLearningSource.WindowsRuntime, info.Source);
        Assert.True(info.IsRuntimePackage);
        Assert.Equal(new Version(1, 7, 250, 606), info.Version);
        Assert.Equal("Microsoft.WindowsAppRuntime.1.7_8wekyb3d8bbwe", info.PackageIdentity);
    }

    [Fact]
    public void Resolve_WhenNoRuntimePackage_FallsBackToSelfContained()
    {
        var platform = new FakeMachineLearningPlatform
        {
            SelfContainedVersion = new Version(1, 2, 3, 4),
            RuntimePackage = null,
        };

        MachineLearningVersionInfo info = AgilityRuntimeResolver.Resolve(platform);

        Assert.Equal(MachineLearningSource.SelfContained, info.Source);
        Assert.False(info.IsRuntimePackage);
        Assert.Equal(new Version(1, 2, 3, 4), info.Version);
    }

    [Fact]
    public void Resolve_WithNullPlatform_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => AgilityRuntimeResolver.Resolve(null!));
    }
}
