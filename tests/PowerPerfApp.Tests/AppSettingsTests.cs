using System.IO;
using Xunit;

namespace PowerPerfApp.Tests;

/// <summary>
/// AppSettings is a static class, so these tests point it at a temp file and must not run
/// in parallel with each other.
/// </summary>
[Collection("AppSettings")]
public sealed class AppSettingsTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "PowerPerfTests", Guid.NewGuid().ToString("N"));
    private readonly string _originalPath = AppSettings.FilePath;

    public AppSettingsTests() => AppSettings.FilePath = Path.Combine(_dir, "settings.json");

    public void Dispose()
    {
        AppSettings.FilePath = _originalPath;
        try { Directory.Delete(_dir, recursive: true); } catch { }
    }

    [Fact]
    public void MissingFile_ReturnsDefaults()
    {
        Assert.Equal(PowerPerfService.FallbackThresholdGHz, AppSettings.ThresholdGHz);
        Assert.Equal(PowerPerfService.FallbackToggleDelayMs, AppSettings.ToggleDelayMs);
    }

    [Fact]
    public void Values_PersistAcrossReload()
    {
        AppSettings.ThresholdGHz = 2.3;
        AppSettings.ToggleDelayMs = 750;

        AppSettings.FilePath = AppSettings.FilePath; // drop the in-memory cache, re-read the file

        Assert.Equal(2.3, AppSettings.ThresholdGHz);
        Assert.Equal(750, AppSettings.ToggleDelayMs);
    }

    [Fact]
    public void CorruptFile_FallsBackToDefaults()
    {
        Directory.CreateDirectory(_dir);
        File.WriteAllText(AppSettings.FilePath, "{ not json");
        AppSettings.FilePath = AppSettings.FilePath;

        Assert.Equal(PowerPerfService.FallbackToggleDelayMs, AppSettings.ToggleDelayMs);
    }
}
