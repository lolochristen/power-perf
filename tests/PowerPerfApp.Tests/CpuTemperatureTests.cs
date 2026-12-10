using Xunit;

namespace PowerPerfApp.Tests;

/// <summary>
/// Reads the CPU temperature through the real "Thermal Zone Information" performance
/// counter. Read-only: does not change any system setting.
/// </summary>
public sealed class CpuTemperatureTests : IDisposable
{
    private readonly PowerPerfService _service = new();

    public void Dispose() => _service.Dispose();

    [Fact]
    public void CollectStatus_ReportsPlausibleCpuTemperature()
    {
        var status = _service.CollectStatus();

        Assert.SkipWhen(status.CpuTempC is null,
            "No ACPI thermal zone exposed on this machine.");

        Assert.InRange(status.CpuTempC!.Value, 0.0, 125.0);
    }
}
