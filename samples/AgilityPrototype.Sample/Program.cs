using WindowsAppSDK.ML.AgilityPrototype;

#if WINDOWS
using Microsoft.Windows.AI.MachineLearning;
#endif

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

// 2. Enumerate the available execution providers by calling the REAL Windows App SDK ML API
//    directly. The Agility package does not re-wrap this; the app uses
//    Microsoft.Windows.AI.MachineLearning.ExecutionProviderCatalog as-is, and the underlying
//    DLL is the self-carried or runtime one depending on what is present on the device.
Console.WriteLine("Execution providers (ExecutionProviderCatalog.FindAllProviders):");
#if WINDOWS
ExecutionProviderCatalog catalog = ExecutionProviderCatalog.GetDefault();
var providers = catalog.FindAllProviders();
if (providers.Count == 0)
{
    Console.WriteLine("  (none reported)");
}
else
{
    foreach (var provider in providers)
    {
        Console.WriteLine($"  - {provider.Name}");
    }
}
#else
Console.WriteLine("  (run on Windows to query ExecutionProviderCatalog.FindAllProviders())");
#endif
