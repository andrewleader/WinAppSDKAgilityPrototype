using System.Reflection;

namespace WindowsAppSDK.ML.AgilityPrototype;

/// <summary>
/// Default, platform agnostic <see cref="IMachineLearningPlatform"/> implementation used when
/// the application is not running on Windows (for example in unit tests or on developer
/// machines). It always reports the self-carried version and never detects a runtime package.
/// </summary>
/// <remarks>
/// On Windows, <see cref="WindowsMLAgility"/> uses the real Windows App SDK ML backed platform
/// instead of this one. This implementation exists so the prototype and its sample can be
/// exercised on any operating system.
/// </remarks>
internal sealed class DefaultMachineLearningPlatform : IMachineLearningPlatform
{
    /// <inheritdoc />
    public Version SelfContainedVersion => SelfContainedVersionProvider.Version;

    /// <inheritdoc />
    public RuntimePackageInfo? TryGetRuntimePackage() => null;

    /// <inheritdoc />
    public IReadOnlyList<ExecutionProviderInfo> FindAllProviders() =>
        // The self-carried Windows App SDK ML binaries always provide a CPU execution
        // provider. Off Windows we cannot query the real catalog, so we report the provider
        // that is guaranteed to exist to keep the prototype demonstrable everywhere.
        new[] { new ExecutionProviderInfo("Cpu") };
}

/// <summary>
/// Resolves the version of the self-carried Windows App SDK ML binaries from assembly metadata.
/// </summary>
internal static class SelfContainedVersionProvider
{
    /// <summary>
    /// Gets the version of the self-carried Windows App SDK ML binaries.
    /// </summary>
    public static Version Version { get; } = ResolveVersion();

    private static Version ResolveVersion()
    {
        Assembly assembly = typeof(SelfContainedVersionProvider).Assembly;
        string? informational = assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

        // Strip any source-control or build metadata suffix (for example "1.0.0+abc123").
        if (!string.IsNullOrEmpty(informational))
        {
            int plusIndex = informational.IndexOf('+');
            if (plusIndex >= 0)
            {
                informational = informational.Substring(0, plusIndex);
            }

            if (Version.TryParse(informational, out Version? parsed))
            {
                return parsed;
            }
        }

        return assembly.GetName().Version ?? new Version(1, 0, 0, 0);
    }
}
