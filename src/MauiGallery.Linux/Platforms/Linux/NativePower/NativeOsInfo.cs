using System.Globalization;
using System.Runtime.InteropServices;

namespace MauiGallery.Features.NativePower;

public sealed partial class NativeOsInfo
{
    private const string OsReleasePath = "/etc/os-release";
    private const string ThermalZonePath = "/sys/class/thermal/thermal_zone0/temp";

    // The distribution's name from os-release (such as "Ubuntu 24.04.1 LTS"), then the kernel release.
    private static partial string ReadBuild()
    {
        var distribution = File.Exists(OsReleasePath)
            ? File.ReadLines(OsReleasePath)
                .Where(line => line.StartsWith("PRETTY_NAME=", StringComparison.Ordinal))
                .Select(line => line["PRETTY_NAME=".Length..].Trim('"'))
                .FirstOrDefault()
            : null;
        return distribution is { Length: > 0 }
            ? $"{distribution} ({RuntimeInformation.OSDescription})"
            : RuntimeInformation.OSDescription;
    }

    // The kernel reports the first thermal zone (usually the CPU package) in thousandths of a degree Celsius.
    private static partial string? ReadThermalState()
    {
        if (!File.Exists(ThermalZonePath))
        {
            return null;
        }

        return int.TryParse(File.ReadAllText(ThermalZonePath).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var millidegrees)
            ? string.Create(CultureInfo.CurrentCulture, $"{millidegrees / 1000.0:0.#} °C (CPU thermal zone)")
            : null;
    }
}
