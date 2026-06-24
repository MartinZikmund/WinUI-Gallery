# Uno Platform port of WinUI Gallery — Design Spec

**Date:** 2026-06-24
**Status:** Approved (autonomous execution authorized)
**Author:** Claude (with Martin Zikmund)

## Goal

Add an **Uno.Sdk-based Uno Platform** version of the WinUI Gallery to this fork, with
**1:1 functionality** (barring APIs Uno does not implement), **reusing as much of the
existing WinUI Gallery source as possible**, and **without changing the upstream WinUI
Gallery sources** so the fork can keep merging upstream `main`.

### Decisions (locked)

| Topic | Decision |
|---|---|
| Sharing architecture | **Approach A** — non-invasive linked-glob Uno single project |
| Target platforms | All major: `net10.0-desktop`, `net10.0-browserwasm`, `net10.0-android`, `net10.0-ios` |
| Renderer | **Skia renderer only** on every target (one uniform visual path) |
| Delivery | Full 1:1 in one go |
| Unsupported APIs | **Hybrid**: exclude truly-unsupportable samples (drop from build + nav), shim where graceful degradation is cheap, reuse everything else as-is |
| Uno version | **Uno.Sdk `6.7.0-dev.93`** (latest dev build, on nuget.org), **.NET 10** |
| Primary "must run" target | **Desktop (Win32 / Skia, `net10.0-desktop`)** — fully running and working |
| CI pipeline for Uno heads | Deferred (out of v1 scope) |
| Existing `tests/` | Out of scope for v1 (target WinAppSDK) |

### Toolchain confirmed present

- .NET SDK `10.0.301` (default), workloads `android` / `ios` / `wasm-tools` installed.
- Uno.Sdk 6 no longer requires the legacy `uno` dotnet workload.

## Existing architecture (what we reuse)

- **Single-project app** `WinUIGallery/` (`net9.0-windows10.0.22621.0`, WinAppSDK 2.1.3) that
  **implicitly globs** all `.cs`/`.xaml` under its folder.
- **121 sample folders** `Samples/{Control}/{Control}Page.xaml(.cs)` in namespace
  `WinUIGallery.ControlPages`, plus `.txt` code snippets shown in-app (Content).
- A Roslyn incremental **source generator** (`WinUIGallery.SourceGenerator`, `netstandard2.0`)
  reads `SampleSupport/Data/ControlInfoData.json` (an `AdditionalFiles`) and generates
  `NavigationPageMappings.PageDictionary` mapping `WinUIGallery.ControlPages.{UniqueId}Page` → `Type`.
- WinApp-SDK/Win32-only surface in places: CsWin32 `NativeMethods`, Win2D, `AppWindow`,
  `AppNotifications`/`BadgeNotifications`, `MapControl`, JumpList, `ContentIsland`, etc.

## Architecture: Approach A (linked-glob, non-invasive)

```
WinUI-Gallery/
├─ global.json                      # NEW: msbuild-sdks { Uno.Sdk: 6.7.0-dev.93 } only
├─ WinUIGallery.slnx                # +1 project entry (only upstream-touching change besides global.json)
├─ WinUIGallery/                    # UNTOUCHED upstream app
├─ WinUIGallery.SourceGenerator/    # reused as-is
└─ WinUIGallery.Uno/                # NEW — the only place we write code
   ├─ WinUIGallery.Uno.csproj       # Sdk="Uno.Sdk"
   ├─ nuget.config                  # NEW: adds nuget.org (merges with root config)
   ├─ App.xaml / App.xaml.cs        # Uno entry (replaces upstream App.*)
   ├─ Platforms/                    # Desktop/Android/iOS/WebAssembly heads, Skia renderer
   ├─ Assets/                       # Uno.Resizetizer icon + splash (new)
   ├─ Replacements/                 # per-file Uno shims mirroring upstream namespaces
   └─ build/
      ├─ Reuse.targets              # link-glob include of ..\WinUIGallery\**
      ├─ UnoExclusions.props        # SINGLE source of truth: excluded files + sample UniqueIds
      └─ ControlInfoData.targets    # derive filtered ControlInfoData.json into obj/
```

**Upstream diff = one `.slnx` line + a new root `global.json`.** Everything else is new files
under `WinUIGallery.Uno/`. `global.json` `msbuild-sdks` only affects projects that declare
`Sdk="Uno.Sdk"`, so the WinUI app is unaffected.

### 1. Reuse mechanism (link-glob)

The Uno project keeps default globbing for its own files and adds explicit cross-folder includes:

- `<Compile Include="..\WinUIGallery\**\*.cs" Exclude="@(UnoExcludedCompile);..\WinUIGallery\obj\**;..\WinUIGallery\bin\**" Link="%(RecursiveDir)%(Filename)%(Extension)">`
- `<Page Include="..\WinUIGallery\**\*.xaml" Exclude="@(UnoExcludedPage);..\WinUIGallery\App.xaml" Link="...">`
- `<Content>` / `<UnoImage>` for `.txt` snippets, JSON and `Assets/**`, with `Link` preserving the
  upstream-relative path so every `ms-appx:///Styles/…`, `ms-appx:///Assets/…` resolves identically.
- Replicate upstream's own `<Compile Remove>` items (`ColorCode.internal/RichTextBlockFormatter`,
  `ColorCode.internal/ExtensionMethods`, `CollectionsInterop.cs`, `Behaviors/ImageScrollBehavior.cs`)
  inside `UnoExclusions.props`, since we do not import upstream's `.csproj`.

### 2. Exclusion list = single source of truth

`UnoExclusions.props` holds two item lists: excluded **files** (globs) and excluded **sample
UniqueIds**. From those, `ControlInfoData.targets` reads upstream
`SampleSupport/Data/ControlInfoData.json`, strips excluded UniqueIds (and now-empty groups), and
writes `obj/ControlInfoData.uno.json`, mapped back to the logical path
`SampleSupport/Data/ControlInfoData.json` for **both** the source generator (`AdditionalFiles`) and
the runtime Content. Excluded samples disappear from navigation, the generated `typeof(XxxPage)`
map, and the build — **upstream JSON untouched**. One edit (add a UniqueId to the exclude list)
propagates everywhere.

### 3. Per-file Uno replacements (the "shim" half of hybrid)

For each excluded file that reused code depends on, a new file in `Replacements/` mirrors the exact
namespace + type + member signatures with an Uno-safe body. Preliminary set (audit finalizes):

- `App.xaml` + `App.xaml.cs` — Uno bootstrap: load `ControlInfoDataSource`/`IconsDataSource`,
  build nav, navigate Home, activate. AppNotifications / JumpList / Win32 key-hook become no-ops
  or platform-gated.
- `Helpers/NativeMethods` (CsWin32) → hand-written stub type, same members (`IsAppPackaged => false`, …).
- `TitleBarHelper`, `Win32WindowHelper`, parts of `WindowHelper`, `IdleSynchronizer`,
  `JumpListHelper`, `ProcessInfoHelper`, `ProtocolActivationClipboardHelper` — shimmed only where
  they won't compile/run cross-platform.
- `MainWindow.xaml(.cs)` — reused if possible; any Win32 title-bar calls resolve to the shims.

Principle: **reuse by default, replace the minimal set.**

### 4. Capability audit (implementation workflow phase)

A fan-out workflow classifies all 121 samples → *reuse / shim / exclude*, by scanning each
sample's `.xaml`+`.xaml.cs` and cross-checking Uno's authoritative matrices (`implemented/*.md`,
`supported-features.md`, `controls/*.md`). Output = concrete `UnoExclusions.props` content + the
shim list + required `UnoFeatures`. Expectations: `MediaPlayerElement`/`WebView2` supported
(enable features); Win2D **effects** supported; likely exclude/shim `ContentIsland`, `AppWindow`
native-interop, `AppNotification`, `BadgeNotificationManager`, `JumpList`, `MapControl`,
`CaptureElementPreview`, some `AppWindowTitleBar` windowing, `ThemeShadow`, `SceneNode`/3D, Print,
clipboard-history.

Compile-breaking samples are also caught by the compiler during the build-fix loop; the audit's
primary value is catching **runtime** `NotImplemented` cases that compile but throw.

### 5. Packages, UnoFeatures, theming

Uno project declares its **own** package set (upstream untouched): drop
`Microsoft.WindowsAppSDK`/`CsWin32`/`CsWinRT`/`SDK.BuildTools.MSIX`; map `CommunityToolkit.WinUI.*`,
`ColorCode`, and Win2D to their Uno-compatible packages; enable `UnoFeatures`
(`Hosting;Toolkit;MediaPlayerElement;WebView;Skia;…`, finalized by audit). **Fluent** theme to
match WinUI's look (explicitly not Material).

### 6. Platforms & rendering

`Uno.Sdk` single project generates the `Platforms/` heads. **Skia renderer on all four targets**
(Desktop via `net10.0-desktop`; Android/iOS forced to Skia rendering rather than native views).

## Verification / Definition of Done

- **Desktop (`net10.0-desktop`)**: builds clean **and runs**; navigation tree, search, theme
  switch, and a representative spread of sample pages render; excluded samples absent from nav;
  shimmed samples degrade gracefully. **This is the bar for the session.**
- WASM / Android / iOS: at least **build** (best effort; full mobile interaction sweep is follow-up).
- Upstream `WinUIGallery/` source tree byte-for-byte unchanged; only additions are `global.json`,
  one `.slnx` line, and the `WinUIGallery.Uno/` folder.

## Risks / open items

- Uno.Sdk `6.7.0-dev.93` is a dev build — pin exactly; watch for `UNOB0004/0005` version-match errors.
- Win2D `CanvasControl` direct-draw coverage (low risk — zero direct usage found in `Samples/`).
- Newer WinUI controls' Uno coverage (`ItemsView`, `AnnotatedScrollBar`, `AnimatedVisualPlayer`/Lottie,
  `BreadcrumbBar`, `TabView`) — audit verifies.
- Linked-asset `ms-appx:///` resolution across heads (esp. WASM/Android packaging) — validate at runtime.
- Maintaining the exclusion list as upstream adds samples — mitigated by single-source-of-truth design.

## Implementation results (2026-06-24)

Delivered on branch `feature/uno-platform-port`. The Uno head lives entirely in `WinUIGallery.Uno/`;
upstream changes are limited to a new root `global.json` and a new standalone `WinUIGallery.Uno.slnx`
(the upstream `WinUIGallery.slnx` is untouched).

**Build status:** all four TFMs build with 0 errors — `net10.0-desktop`, `net10.0-browserwasm`,
`net10.0-android`, `net10.0-ios`.

**Runtime status (Desktop / Win32 Skia):** fully working and verified via the `winapp ui` automation
CLI — shell, NavigationView tree, search, theming, Home hero, and interactive sample pages
(CheckBox/Slider/GridView confirmed with live controls, Output panels, image data templates, and code
presenters). 0 unhandled exceptions during navigation.

**Key runtime fix:** `ControlExample` + `SampleCodePresenter` both register a `"Substitutions"`
DependencyProperty with the same owner type; WinUI returns the existing DP on the duplicate, Uno
throws. That broke every sample page (empty content). Fixed by having the `ControlExample` replacement
reuse `SampleCodePresenter.SubstitutionsProperty`.

**Excluded samples:** ~27, listed in `WinUIGallery.Uno/README.md` and driven by
`build/UnoExclusions.props`. Some are inherently Windows-only; ~10 are blocked by current Uno gaps and
should return once those are fixed.

**Uno discrepancies:** 10 findings (F1–F10) logged as comments on `unoplatform/uno-private#2154`,
including two high-impact codegen/runtime bugs (F7 object-property quote escaping, F10 duplicate DP
registration).

**Follow-ups:** smoke-test WASM/Android/iOS at runtime; revisit the ~10 gap-blocked samples as the Uno
findings are addressed; replace the placeholder app icon/splash with the real gallery artwork; remove
the temporary `#if DEBUG` logging hook in `App.InitializeLogging` if not wanted.
