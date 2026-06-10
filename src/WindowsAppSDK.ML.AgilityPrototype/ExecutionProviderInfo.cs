namespace WindowsAppSDK.ML.AgilityPrototype;

/// <summary>
/// Describes an execution provider returned by the underlying Windows App SDK ML
/// <c>ExecutionProviderCatalog</c>.
/// </summary>
public sealed class ExecutionProviderInfo
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExecutionProviderInfo"/> class.
    /// </summary>
    /// <param name="name">The name of the execution provider (for example <c>"Cpu"</c> or <c>"Dml"</c>).</param>
    public ExecutionProviderInfo(string name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    /// <summary>
    /// Gets the name of the execution provider (for example <c>"Cpu"</c> or <c>"Dml"</c>).
    /// </summary>
    public string Name { get; }

    /// <inheritdoc />
    public override string ToString() => Name;
}
