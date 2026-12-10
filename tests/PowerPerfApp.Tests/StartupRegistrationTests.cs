using Microsoft.Win32;
using Xunit;

namespace PowerPerfApp.Tests;

/// <summary>
/// Exercises <see cref="StartupRegistration"/> against a throwaway HKCU key, never the
/// real Run key, so running the tests does not change what starts at login.
/// </summary>
public sealed class StartupRegistrationTests : IDisposable
{
    private const string ValueName = "PowerPerf";
    private readonly string _keyPath = @"Software\PowerPerfTests\" + Guid.NewGuid().ToString("N");
    private readonly StartupRegistration _reg;

    public StartupRegistrationTests() => _reg = new StartupRegistration(_keyPath, ValueName);

    public void Dispose() =>
        Registry.CurrentUser.DeleteSubKeyTree(_keyPath, throwOnMissingSubKey: false);

    [Fact]
    public void Enable_WritesQuotedExePath_AndReportsEnabled()
    {
        const string exe = @"C:\Program Files\PowerPerf\PowerPerfApp.exe";

        _reg.Enable(exe);

        using var key = Registry.CurrentUser.OpenSubKey(_keyPath);
        Assert.Equal("\"" + exe + "\"", key!.GetValue(ValueName));
        Assert.True(_reg.IsEnabledFor(exe));
    }

    [Fact]
    public void IsEnabledFor_IsFalse_WhenEntryPointsAtAnotherExe()
    {
        _reg.Enable(@"C:\old\PowerPerfApp.exe");

        Assert.False(_reg.IsEnabledFor(@"C:\new\PowerPerfApp.exe"));
    }

    [Fact]
    public void Disable_RemovesEntry_AndIsSafeWhenMissing()
    {
        const string exe = @"C:\PowerPerf\PowerPerfApp.exe";
        _reg.Enable(exe);

        _reg.Disable();
        _reg.Disable(); // second call: nothing to remove, must not throw

        Assert.False(_reg.IsEnabledFor(exe));
    }

    [Fact]
    public void IsEnabledFor_IsFalse_WhenKeyDoesNotExist()
    {
        Assert.False(_reg.IsEnabledFor(@"C:\PowerPerf\PowerPerfApp.exe"));
    }
}
