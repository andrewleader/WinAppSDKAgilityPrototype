namespace WindowsAppSDK.ML.AgilityPrototype;

/// <summary>
/// Abstraction over the platform specific pieces that the Agility resolver needs in order
/// to decide which Windows App SDK ML implementation to use. Implementations provide the
/// version of the self-carried binaries, detect whether a Windows App SDK Runtime package
/// is present, and enumerate execution providers from the underlying ML stack.
/// </summary>
/// <remarks>
/// This abstraction keeps the Agility resolution logic platform agnostic and unit testable.
/// The real Windows implementation calls into the Windows App SDK ML APIs, while tests can
/// supply a fake to exercise both the self-contained and runtime branches.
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

    /// <summary>
    /// Enumerates the execution providers reported by the underlying Windows App SDK ML
    /// <c>ExecutionProviderCatalog</c>.
    /// </summary>
    /// <returns>The execution providers available on the device.</returns>
    IReadOnlyList<ExecutionProviderInfo> FindAllProviders();
}
