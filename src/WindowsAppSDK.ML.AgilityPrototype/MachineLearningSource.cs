namespace WindowsAppSDK.ML.AgilityPrototype;

/// <summary>
/// Identifies where the active Windows App SDK ML implementation is being loaded from.
/// </summary>
public enum MachineLearningSource
{
    /// <summary>
    /// The implementation is provided by the binaries that the application carries with
    /// itself (self-contained). This is the fallback used when no Windows App SDK Runtime
    /// package is present on the device.
    /// </summary>
    SelfContained,

    /// <summary>
    /// The implementation is provided by the Windows App SDK Runtime package that is
    /// installed on the device. This is preferred over the self-carried binaries when
    /// it is present.
    /// </summary>
    WindowsRuntime,
}
