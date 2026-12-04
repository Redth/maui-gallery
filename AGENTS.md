# AGENTS.md

Guidance for AI coding agents (GitHub Copilot, Claude Code, Codex and others) working in this repository.
Humans should start with [README.md](README.md) and [CONTRIBUTING.md](CONTRIBUTING.md).

## What this repo is

The **.NET MAUI Gallery**: a showcase app for every .NET MAUI control, API and pattern, with live samples,
adjustable options and copyable source. It ships to the App Store, Mac App Store, Google Play and Microsoft Store,
so code quality and visual polish both matter.

## Repository map

| Path | Purpose |
| --- | --- |
| `src/MauiGallery` | The app (Android, iOS, Mac Catalyst, Windows, and the browser as `net11.0-browser`). Feature folders under `Features/`. |
| `src/MauiGallery/DesignSystem` | Design tokens, keyed chrome styles and chrome components (`ControlExample`, `CodeViewer`, ...). |
| `src/MauiGallery/Features/Catalog` | `GalleryCatalog`: every page, its route, metadata and category. Routes and DI come from it. |
| `src/MauiGallery/Features/Chrome` | `AppShell` view model, sidebar and menu bar. |
| `src/MauiGallery/Features/Samples` | `SamplePage` base class, page header and related items. |
| `src/MauiGallery/Features/Controls/...` | One folder per sample page, with a `Snippets` folder for its code. |
| `src/MauiGallery/Platforms/Browser` | The browser target (WebAssembly, [Platform.Maui.Web](https://github.com/shinyorg/mauiplatforms), built by `Platform.Maui.Web.Sdk`, versioned in `global.json`): its startup, platform notes and pages that replace native-only samples. `wwwroot/` here is the site's root (`index.html`); the app's own `wwwroot/` is BlazorWebView's. Shared code uses `#if BROWSER`. Published to GitHub Pages by `.github/workflows/web.yml`. |
| `src/MauiGallery.Linux` | The Linux head (GTK4, [dotnet/maui-labs Linux.Gtk4](https://github.com/dotnet/maui-labs/tree/main/platforms/Linux.Gtk4)). Links the app's XAML, C# and Razor components; `Platforms/Linux` holds its platform code, including `LinuxPlatformNotes`. Built by `.github/workflows/linux.yml`. |
| `src/MauiGallery.MacOS` | The native macOS head (AppKit, the [.NET MAUI macOS backend](https://github.com/dotnet/maui-labs/tree/main/platforms/MacOS) from maui-labs). Links the app's XAML and C# like the Linux head; `Platforms/MacOS` holds its startup, platform notes and platform code, and shared files use `#if MACOS` (AppKit types) next to `MACCATALYST` (UIKit). Built by `.github/workflows/macos.yml`. |
| `src/MauiGallery.Core` | Platform-agnostic logic (catalog model, search, snippet templates, syntax highlighting). No MAUI dependency. |
| `tests/MauiGallery.Core.Tests` | xUnit v3 tests for `MauiGallery.Core` (Microsoft.Testing.Platform). |
| `.github/skills` | Agent skills from [dotnet/maui-labs](https://github.com/dotnet/maui-labs) (installed with `maui ai init`) and the repo's own `add-gallery-sample`. |
| `docs/` | Design system, .NET MAUI gaps, agent setup, privacy policy. |
| `.maui/ai-assets.json` | Provenance of installed agent assets. Refresh with `maui ai update`. |

## Build, test, run

```bash
dotnet test tests/MauiGallery.Core.Tests                     # fast unit tests, run first
dotnet build src/MauiGallery -f net11.0-maccatalyst            # or net11.0-ios / net11.0-android
dotnet build src/MauiGallery.Linux                             # the Linux (GTK4) head, builds on any OS
dotnet build src/MauiGallery.MacOS -f net11.0-macos            # native macOS (AppKit) head; macos workload
```

Warnings are errors (analyzers, code style, XAML compilation and trimming). Fix the cause; do not suppress
without a comment explaining why.

Run and inspect the app with DevFlow (the agent is compiled into Debug builds only):

```bash
# Mac Catalyst: -t:Run launches the last build and returns immediately, so build first
dotnet build src/MauiGallery -f net11.0-maccatalyst -t:Build\;Run
# iOS simulator: blocks for the app lifetime, run it in the background
dotnet build src/MauiGallery -f net11.0-ios -t:Build\;Run -p:_DeviceName=:v2:udid=<UDID>
# Android emulator: deploy, then connect DevFlow through adb
dotnet build src/MauiGallery -f net11.0-android -t:Run -p:AdbTarget="-s <serial>"
adb -s <serial> reverse tcp:19223 tcp:19223      # broker
adb -s <serial> forward tcp:<port> tcp:<port>    # agent port from `maui devflow list`
# macOS (AppKit): build, then open the bundle; the app runs on its own
dotnet build src/MauiGallery.MacOS -f net11.0-macos
open "src/MauiGallery.MacOS/bin/Debug/net11.0-macos/osx-arm64/MAUI Gallery.app"

maui devflow wait --wait-platform <iOS|Android|MacCatalyst|macOS|WinUI>
```

Windows builds only on Windows. Without a Windows machine, push to `jfversluis-maui-gallery-build-windows` (or run
the Windows UI workflow from the default branch) to have `.github/workflows/windows-ui.yml` crawl every page on a
hosted runner and upload screenshots and logs; see [docs/windows-validation.md](docs/windows-validation.md).

Use the DevFlow MCP tools (`maui_tree`, `maui_query`, `maui_tap`, `maui_navigate`, `maui_resize`,
`maui_layout_diagnostics`, `maui_logs`) to verify UI changes on a running app. Pages are reachable by route:
`maui devflow ui navigate "//main/controls/<item-id>" --agent-port <port>`.
Use a dedicated simulator/emulator named `MauiGallery-*`; other projects may share this machine. With several apps
connected, always pass `--agent-port` (CLI) or `agentPort` (MCP), and `--wait-platform` to `maui devflow wait`.

Known quirks:

- The nuget.org DevFlow agent doesn't implement `maui_layout_diagnostics` yet: review screenshots and use
  `ui query --fields bounds`.
- Screenshots: prefer `maui devflow ui screenshot --output file.png` (CLI). On Mac Catalyst the MCP tool can crop the
  window, and on Android it can return a stale image; `adb exec-out screencap -p` is a reliable fallback.
- Switch themes through the app (Settings, then Theme, AutomationIds `theme-light` / `theme-dark`), or system-wide
  with `xcrun simctl ui <udid> appearance dark` and `adb shell cmd uimode night yes`. The nuget.org DevFlow agent
  does not implement `maui_set_theme` or `maui_menu_list` yet.
- On Mac Catalyst the app uses MAUI's default iPad idiom (`UIDeviceFamily` 2), scaled to 77%. Keep it that way: in
  the Mac idiom (6) UIKit throws `_UICatalystUnsupportedMacIdiomBehavior` for `UIStepper`, `UIRefreshControl` and the
  `UIPickerView` that `Picker` opens, and MAUI buttons lose custom backgrounds, borders and corner radius.
- `Shell` itself never receives a layout size. Use `Window.SizeChanged` for window-level breakpoints.
- Don't put `AdaptiveTrigger` in a shared `Style`: MAUI shares the trigger instances between every element that uses
  the style, so only the last one follows resizes (dotnet/maui#14259). Use `WindowSizeStates.IsEnabled` with
  `Compact`/`Medium`/`Expanded` visual states instead (see the `PageContent` style).
- DevFlow's Mac Catalyst screenshot crops wide windows at the screen width. For full-window captures use
  `screencapture -l <window id>`.
- A XAML `ContentView` subclass with `[ContentProperty]` must wrap its own root content in
  `<ContentView.Content>`, or the content is assigned to the custom property (see `ControlExample.xaml`).
- Snippet files are embedded with `WithCulture="false"`: MSBuild otherwise reads `Name.cs.txt` as the Czech culture.
- Navigation failures are caught and logged by `ShellNavigationService`; check `maui_logs` when a page does not open.
- Leftover `adb forward` entries keep their local ports. A Mac or iOS agent that falls back to one of them (often 9223)
  still registers it, and DevFlow then talks to the Android app instead. If `maui devflow logs` shows Android output
  for a Mac app, run `adb forward --remove-all` and relaunch.
- Mac Catalyst draws an inactive window's controls dimmed (grey instead of the accent color), and a locked screen stops
  layout altogether. Capture screenshots only while the gallery is the active app on an unlocked Mac.
- After a .NET MAUI version bump, incremental iOS and Mac Catalyst builds can fail to link with
  `Undefined symbols: _OBJC_CLASS_$_MauiKeyValueObserver`. Delete `src/MauiGallery/obj/<Configuration>/net11.0-ios*`
  (or `-maccatalyst*`) and build again. On Android, installing a Debug APK with `adb install` instead of `-t:Run` keeps
  the assemblies fast deployment left on the device; after a version bump they crash Shell with "No view found for id
  ... for fragment ShellItemWrapperFragment". Uninstall the app, or build with `-p:EmbedAssembliesIntoApk=true`.

## Architecture rules

- **Stock .NET MAUI first.** The gallery shows what .NET MAUI does out of the box, so the chrome is built from stock
  controls, layouts, styles, visual states and triggers, composed in XAML. Custom code (a `Layout` subclass, a handler
  or handler-mapper customization, `PlatformView` access, or an attached property or behavior that makes up for a
  missing API; see [docs/maui-gaps.md](docs/maui-gaps.md)) is the last resort, and this rule takes precedence over
  skills that suggest handlers or platform code for chrome. If stock .NET MAUI really can't do something, don't write
  the custom code yet: flag it in the pull request description (or ask) with what you tried and why it falls short,
  so the maintainers can decide to improve .NET MAUI, build something custom for now, or both. Custom code that stays gets a `TODO(maui-gap):` comment and a row in
  [docs/maui-gaps.md](docs/maui-gaps.md). Samples that teach custom code (Custom layout, handler customization,
  native views) are exempt.
- **Branded chrome, native stage.** The design system styles the chrome only, through keyed styles and components
  composed from stock controls. Never add implicit (un-keyed) styles for core controls: samples must render with
  platform defaults.
- MVVM with `CommunityToolkit.Mvvm` source generators. Pages and view models are resolved through DI in
  `MauiProgram.cs`. No service locators, no `BuildServiceProvider()`.
- Every XAML file sets `x:DataType`; bindings are compiled (`MauiStrictXamlCompilation` is on).
- XAML uses .NET 11 implicit namespaces: no `xmlns` declarations for MAUI types. App namespaces are mapped to the
  global XAML namespace in `GlobalXmlns.cs`.
- Navigation uses Shell routes; receive parameters with `IQueryAttributable` (trim-safe), not `[QueryProperty]`.
- Keep platform code behind interfaces or in `Platforms/` partial classes; avoid `#if` in shared code where possible.
- Put logic that does not need MAUI in `MauiGallery.Core` and cover it with tests.
- Mark every workaround for a .NET MAUI bug with a `TODO(maui-bug):` comment describing the bug. After a .NET MAUI
  update, `git grep "TODO(maui-bug)"` and retest each one; remove those that are fixed.

## C# conventions

File-scoped namespaces, `sealed` by default, primary constructors where they help, nullable enabled,
no `async void` except event handlers, `ConfigureAwait` not needed in app code. Chrome strings live in
`Resources/Strings/AppResources.resx`.

## Skills to load

| Task | Skill |
| --- | --- |
| Run, inspect, screenshot, fix UI | `maui-devflow-debug`, `devflow-automation` |
| DI, MVVM, Shell routing | `maui-app-architecture` |
| Layout, templates, state | `maui-ui-patterns`, `maui-controls-deep-dive` |
| Themes, RTL, localization | `maui-localization-theming` |
| Handlers and native views | `maui-custom-handlers`, `maui-platform-invoke` |
| Accessibility | `maui-accessibility` |
| Startup, trimming, AOT | `maui-performance` |
| Essentials and permissions | `maui-device-capabilities` |
| WebView, HybridWebView, Blazor | `maui-blazor-hybrid` |
| Deep links | `maui-notifications-deep-links` |
| Icons, splash, assets | `maui-app-assets-lifecycle`, `maui-project-structure` |
| Add a gallery page | `add-gallery-sample` (this repo's own workflow) |
