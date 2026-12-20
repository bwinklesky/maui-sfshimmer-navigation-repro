# MAUI sample-content navigation reproduction

## Finding

The observed content loss occurs inside Syncfusion's `SfShimmer.OnHandlerChanged()` when MAUI detaches the handler during Shell navigation. The callback removes the logical content child. When the same shimmer instance gets a new handler, its Content property still references the original view, but the child is not put back in the visual tree.

This was demonstrated at runtime with Toolkit **1.0.8 and 1.0.13**, MAUI Controls **10.0.110**, .NET SDK **10.0.203**, and an **iOS 26.3 x64 simulator** (iPhone SE, 3rd generation).

| Constant-content comparison | Initial display | After navigating away and back |
| --- | --- | --- |
| Native MAUI ContentView + Label | Label present | Label present; content remains in tree |
| SfShimmer, IsActive=false, Label content | Label present | Label absent; children=0 |
| Same shimmer with diagnostic content reinsertion on reconnect | Label present | Label restored; children=1 |

All three cases experience handler detach and reattach. The shimmer Content object is retained throughout. Immediately before the base Syncfusion callback runs on detach, `children=1` and `contentInTree=True`; immediately afterward, `children=0` and `contentInTree=False`. Reconnecting the handler leaves it at zero. Reinserting the exact same Label restores it.

This isolates a Syncfusion lifecycle defect in the tested configuration. It does not establish the first affected version, which MAUI release exposed the behavior, or whether other platform configurations behave identically.

## Project origin and changes

Generated with the installed template:

```sh
dotnet new maui --sample-content --name MauiDashboardRepro --output Samples/MauiDashboardRepro --applicationId com.precisionfarms.dashboardrepro --no-restore --no-update-check
```

No Precision Farms or Klyk application code is referenced. The project pins Microsoft.Maui.Controls to 10.0.110. The original uninstrumented template reproduced blank chart/task content after Dashboard → Projects → Dashboard, while its CollectionView project cards remained visible.

Diagnostic additions:

- `Diagnostics/TracingShimmer.cs` records state before and after the base Syncfusion callback; normal instances otherwise use the stock lifecycle.
- The three generated shimmer controls use that tracing subclass.
- `Pages/LifecycleProbePage.cs` adds the constant-content comparison above, without bindings, database access, effects, charts, or pull-to-refresh.
- The project accepts `ToolkitVersion`, defaulting to the original template's 1.0.8.
- `App` records the Toolkit assembly version at startup.

## Reproduction

1. Build and launch the app. Open **Lifecycle probe** in the flyout.
2. Confirm all three labels appear initially.
3. Navigate to **Projects**, then back to **Lifecycle probe**.
4. Native content and the diagnostic reinsertion case remain visible. Stock shimmer content is blank.


## Build

```sh
dotnet build MauiDashboardRepro.csproj -f net10.0-ios -p:RuntimeIdentifier=iossimulator-x64 -p:EnableCodeSigning=true -p:CodesignKey=- -p:UseSharedCompilation=false -p:ToolkitVersion=1.0.13
xcrun simctl install booted bin/Debug/net10.0-ios/iossimulator-x64/MauiDashboardRepro.app
xcrun simctl launch booted com.precisionfarms.dashboardrepro
```

Omit `ToolkitVersion` or set it to 1.0.8 to repeat the baseline. Use `iossimulator-arm64` on Apple Silicon.

Both diagnostic versions built with zero errors. The template reports NuGet vulnerability warnings for its SQLite native dependency. Simulator signing must be enabled; the initial unsigned build failed code-signature validation before reaching managed code.

## Evidence

- [Toolkit 1.0.8 trace](Diagnostics/handler-trace-toolkit-1.0.8.txt)
- [Toolkit 1.0.13 trace](Diagnostics/handler-trace-toolkit-1.0.13.txt)

Logs are saved by the app under `FileSystem.AppDataDirectory/handler-probe.log`. The snapshots above include disconnect call stacks.

The content reinsertion experiment is **not a production workaround**: it only restores content and does not recreate the disposed shimmer drawable or validate loading animations. Production Precision Farms and Klyk source files were not changed during this experiment.

## .NET 10 MAUI regression boundary

The last passing MAUI release tested was **10.0.70**. The first failing release was **10.0.80**. Each build used .NET SDK 10.0.203, Xcode 26.3, Syncfusion Toolkit 1.0.13, and the same iPhone SE (3rd generation) iOS 26.3 x64 simulator. The test drove two Shell round trips from Lifecycle probe to Projects and back with `GoToAsync`.

| MAUI Controls NuGet version | Unmodified shimmer on both returns |
| --- | --- |
| 10.0.20, 10.0.70 | Content retained |
| 10.0.80, 10.0.100, 10.0.110 | Content absent |

On 10.0.70, the same shimmer instance retains its handler and content. On 10.0.80, Shell disconnects its handler and the child count drops from one to zero during `SfShimmer.OnHandlerChanged()`. A handler attaches again on return with zero children. MAUI's iOS Shell cleanup changed to recursively disconnect child handlers in [dotnet/maui#35031](https://github.com/dotnet/maui/pull/35031).

- [Passing MAUI 10.0.70 trace](Diagnostics/handler-trace-maui-10.0.70.txt)
- [Failing MAUI 10.0.80 trace](Diagnostics/handler-trace-maui-10.0.80.txt)

The trace startup banner records the MAUI assembly version `10.0.0.0` in both runs. The NuGet versions were verified in each build's restored assets. Use `-p:MauiVersion=10.0.70` or `-p:MauiVersion=10.0.80` with the build command above and repeat the same navigation manually.
