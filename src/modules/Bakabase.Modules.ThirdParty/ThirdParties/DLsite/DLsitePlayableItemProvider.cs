using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Bakabase.Abstractions.Models.Domain;
using Bakabase.Abstractions.Models.Domain.Constants;
using Bakabase.Abstractions.Services;
using Microsoft.Win32;
using System.Runtime.Versioning;

namespace Bakabase.Modules.ThirdParty.ThirdParties.DLsite;

public class DLsitePlayableItemProvider : IPlayableItemProvider
{
    private readonly IDLsiteWorkService _workService;

    public DLsitePlayableItemProvider(IDLsiteWorkService workService)
    {
        _workService = workService;
    }

    public DataOrigin Origin => DataOrigin.DLsite;
    public int Priority => 10;

    public bool AppliesTo(Resource resource)
    {
        return resource.SourceLinks?.Any(l => l.Source == ResourceSource.DLsite) == true;
    }

    public DataStatus GetStatus(Resource resource) => DataStatus.Ready;

    public async Task<PlayableItemProviderResult> GetPlayableItemsAsync(Resource resource, CancellationToken ct)
    {
        var sourceLink = resource.SourceLinks?.FirstOrDefault(l => l.Source == ResourceSource.DLsite);
        if (sourceLink == null)
            return new PlayableItemProviderResult([]);

        var sourceKey = sourceLink.SourceKey;
        var work = await _workService.GetByWorkId(sourceKey);
        var displayName = work?.Title ?? sourceKey;

        return new PlayableItemProviderResult(
        [
            new PlayableItem
            {
                Origin = DataOrigin.DLsite,
                Key = sourceKey,
                DisplayName = displayName
            }
        ]);
    }

    public Task PlayAsync(Resource resource, PlayableItem item, CancellationToken ct)
    {
        var url = $"https://www.dlsite.com/maniax/work/=/product_id/{item.Key}.html";
        OpenUrlInChromeIfAvailable(url);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Opens the URL in Chrome when possible: a running Chrome window gets a new tab,
    /// otherwise a fresh Chrome window is started. Falls back to the system default
    /// browser when Chrome isn't installed.
    /// </summary>
    private static void OpenUrlInChromeIfAvailable(string url)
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

    public Task InvalidateAsync(int resourceId)
    {
        return Task.CompletedTask;
    }
}
