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
/// Crucially, it does <b>not</b> re-wrap the Windows App SDK ML API surface. Consumers keep
/// using the real <c>Microsoft.Windows.AI.MachineLearning</c> APIs (for example
/// <c>ExecutionProviderCatalog.FindAllProviders()</c>) directly; the underlying
/// <c>Microsoft.Windows.AI.MachineLearning.dll</c> is what gets redirected to the runtime package
/// when present. This class only adds <see cref="GetVersionInfo"/> to report which deployment and
/// version is actually in use.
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

    private static IMachineLearningPlatform CreateDefaultPlatform()
    {
#if WINDOWS
        return new Windows.WindowsMachineLearningPlatform();
#else
        return new DefaultMachineLearningPlatform();
#endif
    }
}
