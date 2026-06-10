namespace WindowsAppSDK.ML.AgilityPrototype;

/// <summary>
/// Entry point for the Windows App SDK ML Agility prototype.
/// </summary>
/// <remarks>
/// <para>
/// This class implements the "Agility SDK" pattern: the application carries its own copy of the
/// Windows App SDK ML binaries (self-contained) but automatically uses the Windows App SDK
/// Runtime package instead when one is present on the device.
/// </para>
/// <para>
/// Use <see cref="GetVersionInfo"/> to discover which implementation and version is in use, and
/// <see cref="FindAllProviders"/> to enumerate the available execution providers.
/// </para>
/// </remarks>
public static class WindowsMLAgility
{
    private static readonly object SyncRoot = new();
    private static IMachineLearningPlatform? _platform;
    private static MachineLearningVersionInfo? _versionInfo;

    /// <summary>
    /// Gets the active platform abstraction, creating the default one for the current operating
    /// system on first use.
    /// </summary>
    private static IMachineLearningPlatform Platform
    {
        get
        {
            if (_platform is null)
            {
                lock (SyncRoot)
                {
                    _platform ??= CreateDefaultPlatform();
                }
            }

            return _platform;
        }
    }

    /// <summary>
    /// Overrides the platform abstraction used by the prototype. This is primarily intended for
    /// testing and advanced scenarios; most callers should rely on the default platform that is
    /// selected automatically for the current operating system.
    /// </summary>
    /// <param name="platform">The platform abstraction to use.</param>
    public static void UsePlatform(IMachineLearningPlatform platform)
    {
        ArgumentNullException.ThrowIfNull(platform);

        lock (SyncRoot)
        {
            _platform = platform;
            _versionInfo = null;
        }
    }

    /// <summary>
    /// Gets information about which version of Windows App SDK ML is being used and whether it
    /// comes from the self-carried binaries or the Windows App SDK Runtime package on the device.
    /// </summary>
    /// <returns>The resolved <see cref="MachineLearningVersionInfo"/>.</returns>
    public static MachineLearningVersionInfo GetVersionInfo()
    {
        if (_versionInfo is null)
        {
            lock (SyncRoot)
            {
                _versionInfo ??= AgilityRuntimeResolver.Resolve(Platform);
            }
        }

        return _versionInfo;
    }

    /// <summary>
    /// Enumerates the execution providers reported by the underlying Windows App SDK ML
    /// <c>ExecutionProviderCatalog</c>.
    /// </summary>
    /// <returns>The execution providers available on the device.</returns>
    public static IReadOnlyList<ExecutionProviderInfo> FindAllProviders() => Platform.FindAllProviders();

    private static IMachineLearningPlatform CreateDefaultPlatform()
    {
#if WINDOWS
        return new Windows.WindowsMachineLearningPlatform();
#else
        return new DefaultMachineLearningPlatform();
#endif
    }
}
