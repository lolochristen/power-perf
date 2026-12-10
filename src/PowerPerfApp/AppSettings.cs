using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PowerPerfApp;

/// <summary>
/// User settings persisted as JSON in %LOCALAPPDATA%\PowerPerf\settings.json.
/// A plain file (rather than ApplicationData.LocalSettings) works both when the app runs
/// MSIX-packaged and when it runs unpackaged from a published folder.
/// </summary>
internal static class AppSettings
{
    internal sealed class Data
    {
        public double? ThresholdGHz { get; set; }
        public int? ToggleDelayMs { get; set; }
    }

    private static readonly object Gate = new();
    private static Data? _data;
    private static string _filePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "PowerPerf", "settings.json");

    /// <summary>Settings file location. Settable so tests can use a temp file.</summary>
    internal static string FilePath
    {
        get => _filePath;
        set { lock (Gate) { _filePath = value; _data = null; } }
    }

    public static double ThresholdGHz
    {
        get => Read(d => d.ThresholdGHz) is double v && v > 0 ? v : PowerPerfService.FallbackThresholdGHz;
        set => Update(d => d.ThresholdGHz = value);
    }

    public static int ToggleDelayMs
    {
        get => Read(d => d.ToggleDelayMs) is int v && v >= 0 ? v : PowerPerfService.FallbackToggleDelayMs;
        set => Update(d => d.ToggleDelayMs = value);
    }

    private static T Read<T>(Func<Data, T> get)
    {
        lock (Gate) return get(Load());
    }

    private static void Update(Action<Data> set)
    {
        lock (Gate)
        {
            var data = Load();
            set(data);
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
                var tmp = _filePath + ".tmp";
                File.WriteAllText(tmp, JsonSerializer.Serialize(data, SettingsJsonContext.Default.Data));
                File.Move(tmp, _filePath, overwrite: true);
            }
            catch { /* settings are best-effort; keep the in-memory value */ }
        }
    }

    private static Data Load()
    {
        if (_data is not null) return _data;
        try
        {
            _data = File.Exists(_filePath)
                ? JsonSerializer.Deserialize(File.ReadAllText(_filePath), SettingsJsonContext.Default.Data) ?? new Data()
                : new Data();
        }
        catch
        {
            _data = new Data(); // unreadable/corrupt file → defaults
        }
        return _data;
    }
}

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(AppSettings.Data))]
internal sealed partial class SettingsJsonContext : JsonSerializerContext;
