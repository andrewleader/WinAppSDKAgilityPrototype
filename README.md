# WinAppSDKAgilityPrototype

Prototype of the **Agility SDK pattern** for Windows App SDK ML components.

## What this prototype demonstrates

The `WindowsAppSDK.ML.AgilityPrototype` NuGet package wraps
[`Microsoft.WindowsAppSDK.ML`](https://www.nuget.org/packages/Microsoft.WindowsAppSDK.ML)
and exposes its APIs using the "Agility SDK" pattern (similar to the DirectX Agility SDK):

- The consuming app **carries the Windows App SDK ML binaries with itself** (self-contained),
  so it works even on devices that do not have the Windows App SDK Runtime installed.
- **If the Windows App SDK Runtime package _is_ present on the device, that runtime is used
  instead** of the self-carried binaries.
- A small API reports **which version of Windows App SDK ML is in use** — either the
  self-carried version number, or, when the Runtime package is used, the runtime package
  version number.

## Layout

| Path | Description |
| --- | --- |
| `src/WindowsAppSDK.ML.AgilityPrototype` | The NuGet-packable library implementing the pattern. |
| `samples/AgilityPrototype.Sample` | Console sample that consumes the package. |
| `tests/WindowsAppSDK.ML.AgilityPrototype.Tests` | Unit tests for the resolution and version logic. |

## Public API

```csharp
using WindowsAppSDK.ML.AgilityPrototype;

// 1. Check which version of Windows App SDK ML is being used and where it comes from.
MachineLearningVersionInfo info = WindowsMLAgility.GetVersionInfo();
Console.WriteLine(info.Version);          // e.g. 1.8.250907003 (runtime) or 1.0.0 (self-contained)
Console.WriteLine(info.Source);           // WindowsRuntime or SelfContained
Console.WriteLine(info.IsRuntimePackage); // true when the device's runtime package is used

// 2. Enumerate execution providers via ExecutionProviderCatalog.FindAllProviders().
foreach (ExecutionProviderInfo provider in WindowsMLAgility.FindAllProviders())
{
    Console.WriteLine(provider.Name);     // e.g. "Cpu", "Dml"
}
```

## How the Agility resolution works

`AgilityRuntimeResolver` contains the platform-agnostic policy:

1. Probe the device for a Windows App SDK Runtime package
   (`Microsoft.WindowsAppRuntime.*`).
2. If one is present, report `MachineLearningSource.WindowsRuntime` together with the
   **runtime package version**.
3. Otherwise, report `MachineLearningSource.SelfContained` together with the **self-carried
   version** of the binaries shipped with the app.

The platform-specific work (detecting the runtime package and calling the real
`Microsoft.Windows.AI.MachineLearning.ExecutionProviderCatalog`) lives behind the
`IMachineLearningPlatform` abstraction. The real implementation
(`Windows/WindowsMachineLearningPlatform.cs`) is compiled only into the Windows target of the
library, where the Windows App SDK projections are available. A platform-agnostic fallback is
used elsewhere so the prototype and its sample can be built, run, and unit tested on any OS.

## Building and running

The library multi-targets `net8.0` (always) and `net8.0-windows10.0.19041.0` (only when
building on Windows, where the Windows App SDK packages restore).

```bash
# Build everything
dotnet build

# Run the unit tests
dotnet test

# Run the sample
dotnet run --project samples/AgilityPrototype.Sample
```

> On non-Windows hosts the sample exercises the self-contained fallback path. On Windows it
> calls into the real Windows App SDK ML APIs and reports the Runtime package version when a
> Windows App SDK Runtime is installed.
