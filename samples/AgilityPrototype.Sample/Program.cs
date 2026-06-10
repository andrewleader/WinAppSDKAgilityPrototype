using WindowsAppSDK.ML.AgilityPrototype;

Console.WriteLine("Windows App SDK ML Agility Prototype sample");
Console.WriteLine("===========================================");
Console.WriteLine();

// 1. Use the version-check API to discover which Windows App SDK ML implementation is active.
MachineLearningVersionInfo versionInfo = WindowsMLAgility.GetVersionInfo();

Console.WriteLine($"Windows App SDK ML version : {versionInfo.Version}");
Console.WriteLine($"Source                     : {versionInfo.Source}");
Console.WriteLine($"Implementation             : {versionInfo.PackageIdentity}");

if (versionInfo.IsRuntimePackage)
{
    Console.WriteLine("Using the Windows App SDK Runtime package installed on this device.");
}
else
{
    Console.WriteLine("No Windows App SDK Runtime package found; using the self-carried binaries.");
}

Console.WriteLine();

// 2. Enumerate the available execution providers via ExecutionProviderCatalog.FindAllProviders().
Console.WriteLine("Execution providers:");
IReadOnlyList<ExecutionProviderInfo> providers = WindowsMLAgility.FindAllProviders();
if (providers.Count == 0)
{
    Console.WriteLine("  (none reported)");
}
else
{
    foreach (ExecutionProviderInfo provider in providers)
    {
        Console.WriteLine($"  - {provider.Name}");
    }
}
