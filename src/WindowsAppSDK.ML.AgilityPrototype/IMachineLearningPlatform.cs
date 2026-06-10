namespace WindowsAppSDK.ML.AgilityPrototype;

/// <summary>
/// Abstraction over the platform specific pieces that the Agility resolver needs in order to
/// report which Windows App SDK ML implementation is active. Implementations provide the version
/// of the self-carried binaries and detect whether a Windows App SDK Runtime package is present.
/// </summary>
/// <remarks>
/// This seam keeps the version-reporting logic platform agnostic and unit testable. It is
/// deliberately tiny: it does <b>not</b> re-expose the Windows App SDK ML API surface (for example
/// <c>ExecutionProviderCatalog</c>). Consumers call those real APIs directly; this package only
/// decides which deployment is in use and reports its version.
/// </remarks>
public interface IMachineLearningPlatform
{
    /// <summary>
    /// Gets the version of the Windows App SDK ML binaries that the application carries
    /// with itself (the self-contained version).
    /// </summary>
    Version SelfContainedVersion { get; }

    /// <summary>
    /// Detects whether a Windows App SDK Runtime package is present on the device.
    /// </summary>
    /// <returns>
    /// A <see cref="RuntimePackageInfo"/> describing the runtime package when one is present;
    /// otherwise <see langword="null"/>.
    /// </returns>
    RuntimePackageInfo? TryGetRuntimePackage();
}
