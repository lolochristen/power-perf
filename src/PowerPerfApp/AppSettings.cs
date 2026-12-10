using Windows.Storage;

namespace PowerPerfApp;

internal static class AppSettings
{
    private const string KeyThreshold = "ThresholdGHz";

    public static double ThresholdGHz
    {
        get
        {
            var raw = ApplicationData.Current.LocalSettings.Values[KeyThreshold];
            return raw is double d ? d : PowerPerfService.FallbackThresholdGHz;
        }
        set => ApplicationData.Current.LocalSettings.Values[KeyThreshold] = value;
    }

    private const string KeyToggleDelay = "ToggleDelayMs";

    public static int ToggleDelayMs
    {
        get
        {
            var raw = ApplicationData.Current.LocalSettings.Values[KeyToggleDelay];
            return raw is int i && i >= 0 ? i : PowerPerfService.FallbackToggleDelayMs;
        }
        set => ApplicationData.Current.LocalSettings.Values[KeyToggleDelay] = value;
    }
}
