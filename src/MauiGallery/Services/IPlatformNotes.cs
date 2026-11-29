namespace MauiGallery.Services;

/// <summary>
/// Notes about a gallery page on the platform the app runs on, such as an API that platform doesn't implement. Pages
/// show them above their samples. The native platforms run every sample as written and have none; other heads (the
/// browser version) register their own.
/// </summary>
public interface IPlatformNotes
{
    /// <summary>The note for a gallery item, or <see langword="null"/> when there is none.</summary>
    PlatformNote? Find(string itemId);
}

/// <summary>A short heading and an explanation of what differs, and why.</summary>
public sealed record PlatformNote(string Title, string Message);

/// <summary>No notes: every sample works as written.</summary>
public sealed class NoPlatformNotes : IPlatformNotes
{
    public PlatformNote? Find(string itemId) => null;
}
