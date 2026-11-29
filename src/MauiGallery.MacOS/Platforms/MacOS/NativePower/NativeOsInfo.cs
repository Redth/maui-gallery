using Foundation;

namespace MauiGallery.Features.NativePower;

public sealed partial class NativeOsInfo
{
    private static partial string ReadBuild() => $"macOS {NSProcessInfo.ProcessInfo.OperatingSystemVersionString}";

    private static partial string? ReadThermalState() => NSProcessInfo.ProcessInfo.ThermalState.ToString();
}
