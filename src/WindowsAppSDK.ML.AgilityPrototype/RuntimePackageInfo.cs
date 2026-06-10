namespace WindowsAppSDK.ML.AgilityPrototype;

/// <summary>
/// Describes a Windows App SDK Runtime package that was detected on the device.
/// </summary>
public sealed class RuntimePackageInfo
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RuntimePackageInfo"/> class.
    /// </summary>
    /// <param name="packageFamilyName">The package family name of the runtime package.</param>
    /// <param name="version">The version of the runtime package.</param>
    public RuntimePackageInfo(string packageFamilyName, Version version)
    {
        PackageFamilyName = packageFamilyName ?? throw new ArgumentNullException(nameof(packageFamilyName));
        Version = version ?? throw new ArgumentNullException(nameof(version));
    }

    /// <summary>
    /// Gets the package family name of the Windows App SDK Runtime package.
    /// </summary>
    public string PackageFamilyName { get; }

    /// <summary>
    /// Gets the version of the Windows App SDK Runtime package.
    /// </summary>
    public Version Version { get; }

    /// <inheritdoc />
    public override string ToString() => $"{PackageFamilyName} ({Version})";
}
