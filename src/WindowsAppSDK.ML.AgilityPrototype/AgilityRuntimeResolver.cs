namespace WindowsAppSDK.ML.AgilityPrototype;

/// <summary>
/// Implements the core "Agility SDK" resolution policy: an application carries its own copy
/// of the Windows App SDK ML binaries, but if the Windows App SDK Runtime package is present
/// on the device that runtime is used instead.
/// </summary>
/// <remarks>
/// The resolution logic is deliberately platform agnostic. It depends only on the
/// <see cref="IMachineLearningPlatform"/> abstraction so it can be unit tested without a
/// Windows App SDK runtime being installed.
/// </remarks>
public static class AgilityRuntimeResolver
{
    /// <summary>
    /// Resolves which Windows App SDK ML implementation should be used and reports the
    /// corresponding version information.
    /// </summary>
    /// <param name="platform">The platform abstraction used to probe for a runtime package.</param>
    /// <returns>
    /// Version information describing the implementation that should be used. When a Windows
    /// App SDK Runtime package is present, the runtime package version is reported; otherwise
    /// the self-carried version is reported.
    /// </returns>
    public static MachineLearningVersionInfo Resolve(IMachineLearningPlatform platform)
    {
        ArgumentNullException.ThrowIfNull(platform);

        RuntimePackageInfo? runtimePackage = platform.TryGetRuntimePackage();
        if (runtimePackage is not null)
        {
            // The Windows App SDK Runtime package is present, so prefer it over the
            // self-carried binaries.
            return new MachineLearningVersionInfo(
                runtimePackage.Version,
                MachineLearningSource.WindowsRuntime,
                runtimePackage.PackageFamilyName);
        }

        // No runtime package present: fall back to the binaries the app carries itself.
        return new MachineLearningVersionInfo(
            platform.SelfContainedVersion,
            MachineLearningSource.SelfContained,
            "WindowsAppSDK.ML.AgilityPrototype (self-contained)");
    }
}
