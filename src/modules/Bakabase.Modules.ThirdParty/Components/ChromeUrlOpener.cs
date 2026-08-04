using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using Microsoft.Win32;

namespace Bakabase.Modules.ThirdParty.Components;

/// <summary>
/// Opens URLs in Chrome when available: a running Chrome window gets a new tab,
/// otherwise a fresh Chrome window is started. Falls back to the system default
/// browser when Chrome isn't installed.
/// </summary>
public static class ChromeUrlOpener
{
    public static void OpenUrlInChromeIfAvailable(string url)
    {
        if (OperatingSystem.IsWindows() && TryGetChromeExecutablePath(out var chromePath))
        {
            // Chrome is single-instance: launching chrome.exe with a URL forwards it to
            // the running instance. A visible main window means "open a new tab there";
            // when only background processes are alive (all windows closed), a plain URL
            // launch may be silently dropped, so force a new window instead.
            var hasWindow = Process.GetProcessesByName("chrome")
                .Any(p =>
                {
                    try
                    {
                        return p.MainWindowHandle != 0;
                    }
                    catch
                    {
                        return false;
                    }
                });

            var startInfo = new ProcessStartInfo(chromePath)
            {
                UseShellExecute = false
            };
            if (!hasWindow)
            {
                startInfo.ArgumentList.Add("--new-window");
            }
            startInfo.ArgumentList.Add(url);
            Process.Start(startInfo);
            return;
        }

        Process.Start(new ProcessStartInfo(url)
        {
            UseShellExecute = true
        });
    }

    [SupportedOSPlatform("windows")]
    private static bool TryGetChromeExecutablePath(out string path)
    {
        // 1. App Paths registration (written by the installer; per-user installs under HKCU)
        const string appPathsKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\chrome.exe";
        foreach (var root in new[] { Registry.LocalMachine, Registry.CurrentUser })
        {
            try
            {
                var registeredPath = root.OpenSubKey(appPathsKey)?.GetValue(null) as string;
                if (!string.IsNullOrWhiteSpace(registeredPath) && File.Exists(registeredPath))
                {
                    path = registeredPath;
                    return true;
                }
            }
            catch (Exception)
            {
                // Fall through to the next candidate.
            }
        }

        // 2. Well-known install locations
        var candidates = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                @"Google\Chrome\Application\chrome.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                @"Google\Chrome\Application\chrome.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                @"Google\Chrome\Application\chrome.exe")
        };

        foreach (var candidate in candidates)
        {
            if (File.Exists(candidate))
            {
                path = candidate;
                return true;
            }
        }

        path = null!;
        return false;
    }
}
