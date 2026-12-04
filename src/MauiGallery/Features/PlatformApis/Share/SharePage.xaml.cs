using MauiGallery.Features.Samples;

namespace MauiGallery.Features.PlatformApis;

public sealed partial class SharePage : SamplePage
{
    private readonly IShare _share;
    private readonly IFileSystem _fileSystem;

    public SharePage(SamplePageServices services, IShare share, IFileSystem fileSystem)
        : base(services)
    {
        _share = share;
        _fileSystem = fileSystem;
        InitializeComponent();
        FileExample.NativeTarget = FileButton;
    }

    private async void OnShareTextClicked(object? sender, EventArgs e)
    {
        try
        {
            await _share.RequestAsync(new ShareTextRequest
            {
                Text = NullIfEmpty(TextText.Text),
                Uri = NullIfEmpty(TextUri.Text),
                Title = NullIfEmpty(TextTitle.Text),
                PresentationSourceBounds = TextButton.GetBoundsInWindow(),
            });
            TextExample.Output = "Share sheet closed";
        }
        catch (Exception ex)
        {
            TextExample.Output = $"Sharing failed: {ex.Message}";
        }
    }

    private async void OnShareFileClicked(object? sender, EventArgs e)
    {
        var name = string.IsNullOrWhiteSpace(FileName.Text) ? "shared.txt" : Path.GetFileName(FileName.Text.Trim());
        var path = Path.Combine(_fileSystem.CacheDirectory, name);
        try
        {
            await File.WriteAllTextAsync(path, FileContents.Text);

            await _share.RequestAsync(new ShareFileRequest
            {
                Title = NullIfEmpty(FileTitle.Text),
                File = new ShareFile(path),
                PresentationSourceBounds = FileButton.GetBoundsInWindow(),
            });
            FileExample.Output = $"Shared {name} ({new FileInfo(path).Length} bytes)";
        }
        catch (Exception ex)
        {
            FileExample.Output = $"Sharing {name} failed: {ex.Message}";
        }
    }

    private static string? NullIfEmpty(string? text) => string.IsNullOrWhiteSpace(text) ? null : text;
}
