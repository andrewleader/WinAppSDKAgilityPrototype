namespace WindowsAppSDK.ML.AgilityPrototype.Tests;

/// <summary>
/// Configurable fake platform used to exercise the Agility resolution logic without a real
/// Windows App SDK runtime being installed.
/// </summary>
internal sealed class FakeMachineLearningPlatform : IMachineLearningPlatform
{
    public Version SelfContainedVersion { get; init; } = new(1, 0, 0, 0);

    public RuntimePackageInfo? RuntimePackage { get; init; }

    public IReadOnlyList<ExecutionProviderInfo> Providers { get; init; } =
        new[] { new ExecutionProviderInfo("Cpu") };

    public RuntimePackageInfo? TryGetRuntimePackage() => RuntimePackage;

    public IReadOnlyList<ExecutionProviderInfo> FindAllProviders() => Providers;
}
