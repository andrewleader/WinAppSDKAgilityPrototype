# WinAppSDKAgilityPrototype

Prototype of the **Agility SDK pattern** for Windows App SDK ML components.

## What this prototype demonstrates

The `WindowsAppSDK.ML.AgilityPrototype` NuGet package builds on
[`Microsoft.WindowsAppSDK.ML`](https://www.nuget.org/packages/Microsoft.WindowsAppSDK.ML)
to deliver the "Agility SDK" deployment model (similar to the DirectX Agility SDK):

- The consuming app **carries the Windows App SDK ML binaries with itself** (self-contained),
  so it works even on devices that do not have the Windows App SDK Runtime installed.
- **If the Windows App SDK Runtime package _is_ present on the device, the underlying
  `Microsoft.Windows.AI.MachineLearning.dll` is redirected to that runtime** instead of the
  self-carried copy.
- A small API reports **which version of Windows App SDK ML is in use** — either the
  self-carried version number, or, when the Runtime package is used, the runtime package
  version number.

> **It does not re-define the Windows App SDK ML API surface.** The app keeps calling the real
> `Microsoft.Windows.AI.MachineLearning` APIs (such as `ExecutionProviderCatalog.FindAllProviders()`)
> directly. This package only handles the self-contained-with-runtime-fallback deployment and adds
> the version-check API on top.

## Layout

| Path | Description |
| --- | --- |
| `src/WindowsAppSDK.ML.AgilityPrototype` | The NuGet-packable library: deployment props + version-check API. |
| `samples/AgilityPrototype.Sample` | Console sample that consumes the package. |
| `tests/WindowsAppSDK.ML.AgilityPrototype.Tests` | Unit tests for the version-reporting logic. |

## How an app uses it

```csharp
using WindowsAppSDK.ML.AgilityPrototype;
using Microsoft.Windows.AI.MachineLearning; // the real Windows App SDK ML APIs

// 1. Added by this package: check which Windows App SDK ML deployment is in use.
MachineLearningVersionInfo info = WindowsMLAgility.GetVersionInfo();
Console.WriteLine(info.Version);          // runtime package version, or self-carried version
Console.WriteLine(info.Source);           // WindowsRuntime or SelfContained
Console.WriteLine(info.IsRuntimePackage); // true when the device's runtime package is used

// 2. The real Windows App SDK ML API, called directly (NOT re-wrapped by this package).
//    Whether this runs against the self-carried DLL or the runtime package's DLL is handled
//    by the Agility deployment, transparently to this code.
ExecutionProviderCatalog catalog = ExecutionProviderCatalog.GetDefault();
foreach (var provider in catalog.FindAllProviders())
{
    Console.WriteLine(provider.Name);     // e.g. "Cpu", "Dml"
}
```

Referencing the package automatically opts the app into self-contained deployment via
`buildTransitive/WindowsAppSDK.ML.AgilityPrototype.props` (which sets
`WindowsAppSDKSelfContained=true`); a consumer can override that property to opt out.

## How the version-check API works

`AgilityRuntimeResolver` contains the platform-agnostic policy:

1. Probe the device for a Windows App SDK Runtime package
   (`Microsoft.WindowsAppRuntime.*`).
2. If one is present, report `MachineLearningSource.WindowsRuntime` together with the
   **runtime package version**.
3. Otherwise, report `MachineLearningSource.SelfContained` together with the **self-carried
   version** of the binaries shipped with the app.

The platform-specific probe (detecting the runtime package via `PackageManager`) lives behind
the small `IMachineLearningPlatform` seam. Its real implementation
(`Windows/WindowsMachineLearningPlatform.cs`) is compiled only into the Windows target of the
library; a platform-agnostic fallback is used elsewhere so the prototype and its sample can be
built, run, and unit tested on any OS. This seam deliberately does **not** re-expose any Windows
App SDK ML API.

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

> On non-Windows hosts the sample exercises the self-contained fallback path and notes that
> `ExecutionProviderCatalog` is Windows-only. On Windows it calls the real Windows App SDK ML APIs
> and reports the Runtime package version when a Windows App SDK Runtime is installed.
