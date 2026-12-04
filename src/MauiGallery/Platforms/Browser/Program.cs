using Microsoft.Maui.Platform.Web;

namespace MauiGallery;

public sealed class GalleryWebApp : WebMauiApplication
{
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}

public static class Program
{
    public static async Task Main()
    {
        try
        {
            await new GalleryWebApp().RunAsync();
        }
        catch (Exception ex)
        {
            // The browser console otherwise shows only the message, without the .NET stack.
            await Console.Error.WriteLineAsync(ex.ToString());
            throw;
        }
    }
}
