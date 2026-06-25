# WinUI Gallery on Uno Platform (`WinUIGallery.Uno`)

An [Uno Platform](https://platform.uno) head for the WinUI 3 Gallery. It **reuses the upstream
`WinUIGallery` sources unchanged** and adds only this folder, so the fork can keep merging
upstream `main`.

- **Targets:** `net10.0-desktop` (Win32/Skia), `net10.0-browserwasm`, `net10.0-android`, `net10.0-ios`
- **Renderer:** Uno Skia renderer on every platform
- **Uno.Sdk:** pinned in the root `global.json` (dev build, on nuget.org)

## Status

| Target | Builds | Runs |
|---|---|---|
| Desktop (`net10.0-desktop`) | ✅ | ✅ fully verified (shell, navigation, search, theming, interactive sample pages with live controls + code) |
| WebAssembly | ✅ | not yet smoke-tested |
| Android | ✅ | not yet smoke-tested |
| iOS | ✅ | not yet smoke-tested |

## Build & run

```powershell
# from this folder
dotnet build -f net10.0-desktop
dotnet run   -f net10.0-desktop          # launches the Win32/Skia desktop app

dotnet build -f net10.0-browserwasm      # WebAssembly
```

VS users can open `../WinUIGallery.Uno.slnx`.

## How the reuse works (Approach A)

Nothing is copied from the upstream gallery — it is **linked**:

- **`build/Reuse.targets`** glob-links `..\WinUIGallery\**` (`Compile`/`Page`/`Content`) with `Link`
  metadata that preserves each file's `ms-appx:///` logical path.
- **`build/UnoExclusions.props`** is the single source of truth for what the Uno head drops/replaces
  (`@(UnoExcludedFile)` non-sample files, `@(UnoExcludedSample)` whole sample folders). Add an entry
  and everything downstream follows.
- **`build/ControlInfoData.targets`** derives a *filtered* `ControlInfoData.json` (excluded samples
  removed) into `obj/`, fed to both the `NavigationPageMappings` source generator and the runtime —
  the upstream JSON stays pristine.
- **`Replacements/`** holds same-namespace Uno shims/replacements (e.g. `NativeMethods`,
  `IdleSynchronizer`, `JumpListHelper`, `VersionHelper`, `SettingsProviderFactory`,
  `ControlExample` + `ControlExampleSubstitution`, `HomePageHeader.xaml`, an `ItemsSourceView.IndexOf`
  extension, a `Microsoft.Windows.Storage` marker, and a `Windows.Win32.PInvoke` debugger shim).
- **`Platforms/`** has the per-platform entry points; **`App.xaml(.cs)`** is the Uno bootstrap.

## Excluded samples (on Uno, for now)

Driven by `build/UnoExclusions.props`. Each is either inherently Windows-only or blocked by a current
Uno gap tracked on the epic (see below). Remove the entry to re-enable once the gap is closed.

- **Windows-only platform APIs:** AppNotification, BadgeNotificationManager, JumpList, ContentIsland,
  AppWindow, AppWindowTitleBar, CreateMultipleWindows, MapControl, StoragePickers, Clipboard,
  MediaPlayerElement, RichEditBox, TitleBar, TabView, SystemBackdrops.
- **Blocked by an Uno gap (see epic):** AnimatedVisualPlayer / AnimatedIcon / IconElement (Lottie/Win2D),
  CustomXamlConditionals (IXamlCondition), Image (animated `BitmapImage`), and Button / CommandBar /
  HyperlinkButton / PersonPicture / ProgressRing / RepeatButton / ToggleButton (object-property
  quote-escaping codegen bug — these should return as soon as that's fixed).

## Uno discrepancies found

Logged as comments on **unoplatform/uno-private#2154** (one per finding, F1–F10). The two highest-impact
were a duplicate-`DependencyProperty.Register` that Uno throws on (F10, fixed via a shim) and an
object-property string-literal codegen bug (F7).
