using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using Microsoft.Maui.Platform.Web;

namespace MauiGallery;

/// <summary>
/// Describes the DOM element behind a view on the web, where a handler's platform view is a <see cref="WebElement"/>
/// wrapping a real HTML element: the badge shows the tag, and the inspector its JavaScript prototype chain.
/// </summary>
[SupportedOSPlatform("browser")]
internal static partial class DomInfo
{
    /// <summary>The element as markup, such as <c>&lt;button&gt;</c> or <c>&lt;input type="range"&gt;</c>.</summary>
    public static string Tag(WebElement element)
    {
        var tag = element.GetString("localName") ?? "element";
        return element.GetAttribute("type") is { Length: > 0 } type && tag == "input"
            ? $"<{tag} type=\"{type}\">"
            : $"<{tag}>";
    }

    /// <summary>The element's DOM interface, such as <c>HTMLButtonElement</c>, then its base interfaces up to Element.</summary>
    public static IReadOnlyList<string> InterfaceChain(WebElement element) => PrototypeChain(element.Js).Split('\n');

    [JSImport("globalThis.mauiGallery.prototypeChain")]
    private static partial string PrototypeChain(JSObject element);
}
