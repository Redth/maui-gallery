# Contributing to the .NET MAUI Gallery

Thanks for helping new .NET MAUI developers discover the framework. This guide covers the one thing most
contributions do: **adding a sample page**. For the visual language, see [docs/design-system.md](docs/design-system.md).

## Prerequisites

- .NET SDK 11.0.100 or later (see `global.json`) with the `maui` workload: `dotnet workload install maui`
- Xcode 27.2 for iOS and Mac Catalyst; Android SDK for Android; Windows for the Windows target
- Optional, for verifying UI: the `maui` CLI (`dotnet tool install -g Microsoft.Maui.Cli --prerelease`), which provides DevFlow

```bash
dotnet test tests/MauiGallery.Core.Tests            # fast, no device needed
dotnet build src/MauiGallery -f net11.0-maccatalyst  # or -ios, -android, -windows10.0.19041.0
```

### Maps keys

The Map sample needs a key for Google Maps on Android and for Azure Maps on Windows. Never commit them: pass your own
when you build, for example `dotnet build src/MauiGallery -f net11.0-android -p:MapsApiKey=<your key>` or
`-f net11.0-windows10.0.19041.0 -p:AzureMapsKey=<your key>`, or set `MapsApiKey` / `AzureMapsKey` environment
variables. Without a key the Map page says so instead of showing a map; on Windows it also lets you paste a key while
the app runs (Azure Maps reads it from `Platform.MapServiceToken`, so that works there; Google Maps only reads the
manifest). CI reads the `MAPS_API_KEY` and `AZURE_MAPS_KEY` repository secrets. iOS and Mac use Apple Maps, which
needs no key.

## Add a sample page

Every page in the app is an entry in the catalog plus a page that derives from `SamplePage`. The `Button` page,
`src/MauiGallery/Features/Controls/BasicInput/Button`, is the reference implementation: copy its structure.

### 1. Create the page

Create a folder per control under the category, for example `Features/Controls/BasicInput/Switch/`:

```xml
<!-- SwitchPage.xaml -->
<SamplePage x:Class="MauiGallery.Features.Controls.BasicInput.SwitchPage"
            x:DataType="SamplePageViewModel">
    <ScrollView>
        <VerticalStackLayout Style="{StaticResource PageContent}">
            <ControlPageHeader />

            <ControlExample Title="A simple switch"
                            Description="One sentence on what this example shows and when to use it."
                            XamlSource="SwitchBasic.xaml.txt"
                            CSharpSource="SwitchBasic.cs.txt">
                <Switch x:Name="SampleSwitch" IsToggled="True" />
                <ControlExample.Options>
                    <!-- Native controls that change the sample. Bind straight to the sample with x:Reference. -->
                </ControlExample.Options>
                <ControlExample.Substitutions>
                    <!-- One per $(Placeholder) in the snippets. -->
                </ControlExample.Substitutions>
            </ControlExample>

            <RelatedItems />
        </VerticalStackLayout>
    </ScrollView>
</SamplePage>
```

```csharp
// SwitchPage.xaml.cs
using MauiGallery.Features.Samples;

namespace MauiGallery.Features.Controls.BasicInput;

public sealed partial class SwitchPage : SamplePage
{
    public SwitchPage(SamplePageServices services)
        : base(services) => InitializeComponent();
}
```

Guidelines:

- **Samples use platform defaults.** Never style the sample itself unless the example is about styling. The stage's
  Styled toggle shows a branded look for you.
- Order examples from the simplest to the most advanced. Two to five examples is typical.
- Each example gets a title and a one-sentence description that explains *why*, not just *what*.
- Options bind directly to the sample with `{Binding ..., Source={x:Reference Name}, x:DataType=Type}`. Use
  code-behind only when a value is composite (see the image position option on the Button page).
- Raise `Output` for events (`MyExample.Output = "Toggled on"`), so readers see events happen.
- If the sample is a layout, set `NativeTarget` to the control the native badge should describe.
- Set `ShowRtlToggle="False"` only when switching to right-to-left can't change the sample on any platform, whatever
  its options: one centered control with fixed text, an image, a symmetric shape, web content or a map. Keep it when
  an option, user-entered text or a narrow window can make it direction-dependent, and remember that Windows
  mirrors more than iOS (control templates such as Stepper and DatePicker, translations, shapes).
- Give interactive sample controls an `AutomationId` starting with `sample-`, and options `option-`.

### 2. Add the code snippets

Put snippets in a `Snippets` folder next to the page. File names must be unique across the app:
`<Control><Example>.xaml.txt` and `<Control><Example>.cs.txt`. They are embedded automatically.

```xml
<Switch
    IsToggled="$(IsToggled)"
    OnColor="$(OnColor)" />
```

Each `$(Name)` needs a `Substitution` with the same `Key`:

| Property | Meaning |
| --- | --- |
| `Value` | The live value, usually bound to an option control. |
| `Default` | When `Value` equals this, the whole line is left out, so code only shows what the reader changed. |
| `IsExpression` | For C#: insert the value as code (`Button.ButtonContentLayout.ImagePosition.Top`), not as a string. |

Booleans, numbers and colors are formatted for XAML and C# automatically.

### 3. Register it in the catalog

Add an entry to the category's file, `Features/Catalog/GalleryCatalog.<Category>.cs`. Routing, dependency injection, navigation, search and
deep links (`mauigallery://item/{id}`) all come from this entry.

```csharp
new()
{
    Id = "switch",                                  // kebab-case: also the route and deep-link id
    Title = "Switch",
    Description = "Turns an option on or off.",     // one sentence, shown on cards and in search
    CategoryId = CategoryIds.BasicInput,
    IconGlyph = FluentIconsRegular.ToggleLeft24,
    PageType = typeof(SwitchPage),
    Keywords = ["toggle", "on", "off"],
    NativeMappings = [new(GalleryPlatforms.iOS, "UISwitch"), /* ... */],
    RelatedIds = ["checkbox"],
    DocsUrl = new(DocsRoot + "user-interface/controls/switch"),
    ApiUrl = new(ApiRoot + "microsoft.maui.controls.switch"),
    SourceUrl = new(SourceRoot + "Controls/BasicInput/Switch"),
},
```

The catalog is validated at startup (unique kebab-case ids, known categories, valid related items).

### 4. Verify

```bash
dotnet test tests/MauiGallery.Core.Tests   # every snippet must be well-formed XAML, names unique
```

Then run the app and check the page on at least one mobile and one desktop target, in light and dark:

- The page opens from the sidebar, from search and from `mauigallery://item/{id}`.
- Every option changes the sample **and** the code.
- No clipped or overlapping content at phone width and at a wide desktop window.

With DevFlow: `maui devflow ui navigate "//main/controls/{id}"`, then `maui devflow ui screenshot`, and
`maui devflow ui query --fields bounds` for anything that looks clipped. AI agents can follow the `add-gallery-sample` skill in `.github/skills`.

To check the RTL toggles, Debug builds have a DevFlow action that captures each example's stage in both directions:
invoke `audit-rtl` with the item id (with the DevFlow MCP tools: `maui_invoke_action` with `actionName: "audit-rtl"`
and `argsJson: '["switch"]'`). It saves the images in the app's data folder (`Folder` in the report) and flags each
example `Identical` when both directions look the same. That only counts when the example is also `Stable` (it looked
the same twice in a row), and only for the options the sample has at that moment, on that window size and platform. An
identical example either has nothing that can mirror, or has a right-to-left bug worth a look. `list-sample-ids`
returns every id, to audit the whole gallery.

### 5. Platform screenshots ("Same code, every platform")

Pages whose subject is one native control end with screenshots of their first example on iOS, Android, macOS and
Windows. The page ids are listed in `src/MauiGallery.Core/Catalog/PlatformShots.cs`, the page adds
`<PlatformShowcase />` before `<RelatedItems />`, and the images live in
`src/MauiGallery/Resources/Raw/platform-shots/<id>/<platform>-<light|dark>.png`. A test fails when an image is
missing or orphaned. To add a page, or to refresh the images after changing a first example:

```bash
# iOS, Android and Mac Catalyst: run the Debug app with DevFlow (see AGENTS.md), then for each platform
eng/platform-shots/capture.sh ios --agent-port <port> [--pages button,switch]   # or android, maccatalyst
python3 eng/platform-shots/normalize.py --platforms ios                          # needs Pillow
```

`capture.sh` switches the app's theme, opens each page and saves a DevFlow element screenshot of the sample (it has
a transparent background) to `artifacts/platform-shots/raw`. `normalize.py` trims it, scales it to 2 pixels per
unit so every platform shows the control at the same size, adds a uniform margin and writes an optimized PNG.
For Windows, run the **Windows UI** workflow with mode `platform-shots` (or push to its branch with
`[platform-shots]` in the commit message) and copy the `platform-shots/normalized` folder of its artifact into
`Resources/Raw/platform-shots`.

## Code conventions

The build treats warnings as errors and enforces code style, so `dotnet build` is the first reviewer.
[AGENTS.md](AGENTS.md) lists the architecture rules; the short version:

- MVVM with CommunityToolkit.Mvvm source generators, constructor injection, no service locators.
- `x:DataType` on every page, view and template.
- File-scoped namespaces, `sealed` classes, nullable reference types.
- Chrome uses design-system resources; samples never do.
- Build with stock .NET MAUI: controls, layouts, styles and visual states. If something really isn't possible, flag
  it in your pull request before writing custom code, so we can decide whether to improve .NET MAUI, build it
  ourselves for now, or both. Custom code that stays is marked `TODO(maui-gap):` and listed in
  [docs/maui-gaps.md](docs/maui-gaps.md).
- Logic without a MAUI dependency goes in `MauiGallery.Core`, with tests.
- Mark code that works around a .NET MAUI bug with a `TODO(maui-bug):` comment that says what the bug is, so
  `git grep "TODO(maui-bug)"` finds every workaround to retest after a .NET MAUI update.

## Commits and pull requests

Keep commits focused and describe *why*. Include screenshots for UI changes (light and dark, phone and desktop).
