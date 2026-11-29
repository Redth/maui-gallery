namespace MauiGallery.Features.NativePower;

public sealed partial class NativeOsInfo
{
    // The browser's user agent string is the closest thing a web page has to an OS build string.
    private static partial string ReadBuild() => DeviceInfo.Current.Model is { Length: > 0 } model
        ? $"{DeviceInfo.Current.Platform} {DeviceInfo.Current.VersionString} ({model})"
        : $"{DeviceInfo.Current.Platform} {DeviceInfo.Current.VersionString}";

    // Browsers don't expose the device's thermal state.
    private static partial string? ReadThermalState() => null;
}
