using System;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace PowerPerfApp;

/// <summary>
/// Registers the running exe to start at user login via
/// HKCU\Software\Microsoft\Windows\CurrentVersion\Run.
///
/// Only supported when the app runs unpackaged (the published folder). An MSIX-packaged
/// exe launched directly from its install folder has no package identity and crashes, so
/// packaged runs (F5 / Debug deploy) report <see cref="IsSupported"/> = false.
/// </summary>
internal sealed class StartupRegistration
{
    public const string DefaultKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    public const string DefaultValueName = "PowerPerf";

    public static StartupRegistration Default { get; } = new(DefaultKeyPath, DefaultValueName);

    private readonly string _keyPath;
    private readonly string _valueName;

    public StartupRegistration(string keyPath, string valueName)
    {
        _keyPath = keyPath;
        _valueName = valueName;
    }

    public static bool IsSupported => !HasPackageIdentity() && Environment.ProcessPath is not null;

    /// <summary>The Run-key command for an exe path (quoted, so paths with spaces work).</summary>
    public static string CommandFor(string exePath) => $"\"{exePath}\"";

    /// <summary>True if the Run entry exists and points at <paramref name="exePath"/>.</summary>
    public bool IsEnabledFor(string exePath)
    {
        using var key = Registry.CurrentUser.OpenSubKey(_keyPath);
        return key?.GetValue(_valueName) is string cmd
            && string.Equals(cmd.Trim(), CommandFor(exePath), StringComparison.OrdinalIgnoreCase);
    }

    public void Enable(string exePath)
    {
        using var key = Registry.CurrentUser.CreateSubKey(_keyPath, writable: true);
        key.SetValue(_valueName, CommandFor(exePath), RegistryValueKind.String);
    }

    public void Disable()
    {
        using var key = Registry.CurrentUser.OpenSubKey(_keyPath, writable: true);
        key?.DeleteValue(_valueName, throwOnMissingValue: false);
    }

    private const int AppModelErrorNoPackage = 15700;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetCurrentPackageFullName(ref uint packageFullNameLength, char[]? packageFullName);

    private static bool HasPackageIdentity()
    {
        uint length = 0;
        return GetCurrentPackageFullName(ref length, null) != AppModelErrorNoPackage;
    }
}
