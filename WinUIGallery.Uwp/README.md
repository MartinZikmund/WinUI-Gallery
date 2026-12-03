# WinUI Gallery on Uno's UWP host (`WinUIGallery.Uwp`)

Runs the [Uno head](../WinUIGallery.Uno/README.md) on Uno's UWP CoreWindow host (`Uno.UI.Runtime.Uwp`), for Xbox
in Developer Mode and Windows desktop. It's a copy of Uno's `src/SamplesApp/SamplesApp.Uwp` pointed at the gallery:

- **A payload instead of a project reference.** `WinUIGallery.Uno` is a single-project Uno.Sdk head whose TFMs a
  `net10.0-windows` UWP project can't reference. `build-local.ps1` publishes its desktop target (portable,
  framework-dependent) to `obj\GalleryPayload\<Configuration>\`, and the head packages that folder as content.
  `Program.cs` loads the payload assemblies through an `AssemblyLoadContext.Resolving` handler.
- **JIT, self-contained.** No NativeAOT; JIT runs fine on Xbox.

## Which Uno runs

The UWP host only exists on the `dev/mazi/skia-uwp-host` branch of unoplatform/uno, so the head builds Uno from a
checkout of it (`-UnoHostSrcDir`, default `D:\Work\uno\uno-worktrees\skia-uwp-host-gallery\src`). Every Uno
assembly in the package comes from there: the payload's copies, which come from the Uno.WinUI package in
`global.json`, are dropped. The gallery still compiles against the package; both have assembly version
255.255.255.255, so the gallery binds to the host build as long as the members it uses exist there.

## Build

Needs Visual Studio's MSBuild (packaging) and Developer Mode.

```powershell
.\build-local.ps1 -Configuration Release   # loose layout, registered and launched on this PC
.\build-local.ps1 -Msix                    # Release, signed .msix under AppPackages
```

`-SkipPayload` reuses the last payload when only the head or Uno changed. `-Msix` signs with the
`CN=UnoUwpHostSampleTest` certificate that Uno's SamplesApp.Uwp creates in `CurrentUser\My`, or `-Thumbprint`.

## Xbox

```powershell
.\deploy-xbox.ps1 -XboxIp <console ip>
.\deploy-xbox.ps1 -XboxIp <console ip> -SkipInstall -LaunchArgs ListView
```

Device Portal can't pass launch arguments, so `-LaunchArgs` uploads them to `LocalState\launch-arguments.txt`, which
the app uses when its activation has none. Like upstream's launch arguments, a group id (`BasicInput`) opens that
section and an item id (`ListView`) opens that page. Each run saves a screenshot and `LocalState\uno.log` under
`shots\`; `get-xbox-file.ps1` fetches other LocalState files.
