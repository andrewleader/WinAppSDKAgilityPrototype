namespace WindowsAppSDK.ML.AgilityPrototype;

/// <summary>
/// Reports which version of Windows App SDK ML is being used by the application and
/// where that implementation is loaded from (the self-carried binaries or the Windows
/// App SDK Runtime package installed on the device).
/// </summary>
public sealed class MachineLearningVersionInfo
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MachineLearningVersionInfo"/> class.
    /// </summary>
    /// <param name="version">The version of Windows App SDK ML that is in use.</param>
    /// <param name="source">Where the implementation is being loaded from.</param>
    /// <param name="packageIdentity">
    /// A human readable identifier for the implementation in use. For the runtime package
    /// this is its package family name; for the self-contained case this describes the
    /// self-carried binaries.
    /// </param>
    public MachineLearningVersionInfo(Version version, MachineLearningSource source, string packageIdentity)
    {
        Version = version ?? throw new ArgumentNullException(nameof(version));
        Source = source;
        PackageIdentity = packageIdentity ?? throw new ArgumentNullException(nameof(packageIdentity));
    }

    /// <summary>
    /// Gets the version of Windows App SDK ML that is in use. When the Windows App SDK
    /// Runtime package is present this is the runtime package version; otherwise it is the
    /// version of the self-carried binaries.
    /// </summary>
    public Version Version { get; }

    /// <summary>
    /// Gets a value indicating whether the implementation comes from the self-carried
    /// binaries or the Windows App SDK Runtime package.
    /// </summary>
    public MachineLearningSource Source { get; }

    /// <summary>
    /// Gets a human readable identifier for the implementation in use.
    /// </summary>
    public string PackageIdentity { get; }

    /// <summary>
    /// Gets a value indicating whether the active implementation is the Windows App SDK
    /// Runtime package installed on the device.
    /// </summary>
    public bool IsRuntimePackage => Source == MachineLearningSource.WindowsRuntime;

    /// <inheritdoc />
    public override string ToString() =>
        Source == MachineLearningSource.WindowsRuntime
            ? $"Windows App SDK ML {Version} (Runtime package: {PackageIdentity})"
            : $"Windows App SDK ML {Version} (self-contained: {PackageIdentity})";
}
