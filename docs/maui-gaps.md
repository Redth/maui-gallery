# .NET MAUI gaps

This gallery shows what .NET MAUI does out of the box, so it is built with stock .NET MAUI wherever possible (see
"Stock .NET MAUI first" in [AGENTS.md](../AGENTS.md#architecture-rules)). This page lists the places where stock
.NET MAUI wasn't enough, what the gallery does instead, and what .NET MAUI would need. Each one is input for
improving .NET MAUI; once .NET MAUI covers it, the gallery switches back to the stock API.

Code that exists because of a gap is marked `TODO(maui-gap):`, so `git grep "TODO(maui-gap)"` finds it. Bugs are
different: a workaround for something .NET MAUI does wrong is marked `TODO(maui-bug):` instead.

## What counts as custom

Stock means .NET MAUI's own controls, layouts (`Grid`, `FlexLayout`, the stack layouts), styles, visual states,
triggers and `GraphicsView` drawing, composed in XAML. Custom means C# that:

- subclasses `Layout` or writes a layout manager,
- writes or customizes a handler (including handler mappers), or touches `PlatformView`,
- adds an attached property or behavior to make up for a missing API.

Composing stock controls in a `ContentView` (such as `Chip` or `ControlExample`) isn't custom.

## How to handle a new gap

1. Try the stock options first, including the visual states the app already drives from the window size with
   `WindowSizeStates` (itself a workaround for dotnet/maui#14259).
2. If none of them can do it, don't write custom code yet. Flag the gap instead: in the pull request description, or
   by asking, say what you tried and why each option falls short.
3. The maintainers decide: improve .NET MAUI (file an issue or a pull request on
   [dotnet/maui](https://github.com/dotnet/maui)), build something custom for the time being, or both.
4. If custom code goes in, add a row below and a `TODO(maui-gap):` comment at the code. Link the dotnet/maui issue in
   the Upstream column once it's filed.

## Current gaps

| Gap | Where | What the gallery does | What .NET MAUI would need | Status | Upstream |
| --- | --- | --- | --- | --- | --- |
| `FlexLayout` has no gap between items | `WrapRow`, `ActionRow` styles (`Chrome.xaml`) | Each item gets `WrapItemMargin` and the row a negative margin, which cancels it at the edges | `ColumnSpacing` and `RowSpacing` (CSS `column-gap`/`row-gap`) on `FlexLayout` | Stock workaround | Not filed |
| No layout picks an arrangement by whether its content fits | `ActionRowButton`, `HeroActionButton` styles (`Chrome.xaml`) | Side by side from the Medium breakpoint up, a full-width stack below it. This follows the window width, not the text: in a Medium or Expanded window with very large text, the labels can clip instead of the buttons stacking | A row that stacks when its items don't fit (SwiftUI's `ViewThatFits`) | Stock workaround | Not filed |
| No uniform grid whose column count follows its own width | `AdaptiveGrid` (`DesignSystem/Layouts`) | A custom `Layout`. Stock options follow the window rather than the grid's own width, which differs next to the sidebar and the options pane, and can't balance the rows | A uniform grid layout with a minimum item width (WinUI's `UniformGridLayout`, CSS `repeat(auto-fill, minmax(...))`) | Custom | Not filed |
| `Entry` can't drop its platform border or underline | `BorderlessEntry` (`DesignSystem/Components`) | Handler mapper customization per platform | A cross-platform property to hide the border | Custom | Not filed |
| Scrolling views can't dismiss the keyboard on drag | `KeyboardDismissal` (`DesignSystem/Behaviors`) | Sets the native scroll view's keyboard dismiss mode on iOS | A keyboard dismiss mode on `ScrollView` and `CollectionView` | Custom | Not filed |
| No deferred loading of part of a page | `DeferredView` (`DesignSystem/Components`) | Creates its content from a template a frame after the page appears | Deferred loading in XAML (WinUI's `x:Load`) | Custom | Not filed |
| No window backdrop or title visibility API | `WindowChrome.cs` | Sets standard Mica on Windows (.NET MAUI always uses Mica Alt) and hides the Mac Catalyst title text in gallery windows | Cross-platform window backdrop and title visibility properties | Platform code | Not filed |
