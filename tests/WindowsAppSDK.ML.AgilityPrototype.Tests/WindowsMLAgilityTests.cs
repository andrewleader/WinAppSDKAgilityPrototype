using Xunit;

namespace WindowsAppSDK.ML.AgilityPrototype.Tests;

// Tests in this class mutate WindowsMLAgility's static state via UsePlatform, so they rely on
// xUnit running tests within a single class sequentially.
public class WindowsMLAgilityTests
{
    [Fact]
    public void GetVersionInfo_UsesInjectedPlatform_AndReportsRuntimePackage()
    {
        var platform = new FakeMachineLearningPlatform
        {
            RuntimePackage = new RuntimePackageInfo(
                "Microsoft.WindowsAppRuntime.1.7_8wekyb3d8bbwe",
                new Version(1, 7, 0, 0)),
        };
        WindowsMLAgility.UsePlatform(platform);

        MachineLearningVersionInfo info = WindowsMLAgility.GetVersionInfo();

        Assert.True(info.IsRuntimePackage);
        Assert.Equal(new Version(1, 7, 0, 0), info.Version);
    }

    [Fact]
    public void FindAllProviders_ReturnsProvidersFromPlatform()
    {
        var platform = new FakeMachineLearningPlatform
        {
            Providers = new[]
            {
                new ExecutionProviderInfo("Cpu"),
                new ExecutionProviderInfo("Dml"),
            },
        };
        WindowsMLAgility.UsePlatform(platform);

        IReadOnlyList<ExecutionProviderInfo> providers = WindowsMLAgility.FindAllProviders();

        Assert.Equal(new[] { "Cpu", "Dml" }, providers.Select(p => p.Name));
    }

    [Fact]
    public void UsePlatform_WithNull_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => WindowsMLAgility.UsePlatform(null!));
    }
}
