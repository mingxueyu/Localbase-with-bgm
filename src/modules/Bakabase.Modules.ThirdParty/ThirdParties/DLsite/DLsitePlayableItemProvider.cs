using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Bakabase.Abstractions.Models.Domain;
using Bakabase.Abstractions.Models.Domain.Constants;
using Bakabase.Abstractions.Services;
using Bakabase.Modules.ThirdParty.Abstractions.Http;
using Bootstrap.Components.Configuration.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using System.Runtime.Versioning;

namespace Bakabase.Modules.ThirdParty.ThirdParties.DLsite;

public class DLsitePlayableItemProvider : IPlayableItemProvider
{
    private readonly IDLsiteWorkService _workService;
    private readonly IBOptions<IDLsiteOptions> _options;
    private readonly ILogger<DLsitePlayableItemProvider> _logger;

    /// <summary>
    /// Default MTool install root used when <see cref="IDLsiteOptions.MToolPath"/>
    /// isn't configured.
    /// </summary>
    private const string DefaultMToolPath = @"F:\galgame\MTool";

    /// <summary>
    /// The launch script MTool generates next to a game once it has been
    /// configured inside MTool. Running it injects the translation hook and
    /// opens MTool in one go — same as the user double-clicking it.
    /// </summary>
    private const string MToolLaunchBatFileName = "与工具一同启动.bat";

    /// <summary>
    /// Exe names that are game support files rather than the game itself.
    /// </summary>
    private static readonly HashSet<string> AuxiliaryExeNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "notification_helper.exe",
        "config.exe",
        "unitycrashhandler32.exe",
        "unitycrashhandler64.exe",
        "unins000.exe",
        "unins001.exe",
        "unins002.exe"
    };

    public DLsitePlayableItemProvider(
        IDLsiteWorkService workService,
        IBOptions<IDLsiteOptions> options,
        ILogger<DLsitePlayableItemProvider> logger)
    {
        _workService = workService;
        _options = options;
        _logger = logger;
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

        // No local game to launch (pure web resource, or the folder moved
        // away) — fall back to the product page.
        var gameDir = resource.Path;
        if (string.IsNullOrEmpty(gameDir) || !Directory.Exists(gameDir))
        {
            OpenUrlInChromeIfAvailable(url);
            return Task.CompletedTask;
        }

        // MTool install must be present; otherwise the product page is the
        // best we can do.
        var mToolRoot = string.IsNullOrWhiteSpace(_options.Value.MToolPath)
            ? DefaultMToolPath
            : _options.Value.MToolPath;
        var mToolToolDir = Path.Combine(mToolRoot, "Tool");
        var nwExe = Path.Combine(mToolToolDir, "nw.exe");
        var injectExe = Path.Combine(mToolToolDir, "loaders", "inject.exe");
        if (!File.Exists(nwExe) || !File.Exists(injectExe))
        {
            OpenUrlInChromeIfAvailable(url);
            return Task.CompletedTask;
        }

        // 1. The game was already configured in MTool, which generated a
        //    launch script next to the game that injects the translation hook
        //    and opens MTool. Just run it, exactly as a manual double-click.
        //    (The script embeds MTool's path as of its creation; if MTool was
        //    moved since, MTool itself prompts to regenerate the script.)
        var launchBat = Path.Combine(gameDir, MToolLaunchBatFileName);
        if (File.Exists(launchBat))
        {
            StartHiddenCmd(launchBat, gameDir);
            return Task.CompletedTask;
        }

        // 2. Not configured in MTool yet: launch the game directly so it's
        //    immediately playable, and open MTool so the user can drop the
        //    exe in once. MTool then generates the launch script, and step 1
        //    takes over from the next play click on.
        var gameExe = FindMainGameExe(gameDir);
        if (gameExe != null)
        {
            StartProcess(gameExe, Path.GetDirectoryName(gameExe), null);

            try
            {
                StartProcess(nwExe, mToolToolDir, mToolToolDir);
            }
            catch (Exception ex)
            {
                // MTool UI failing to open shouldn't fail the play click —
                // the game itself is already running.
                _logger.LogWarning(ex, "Failed to open MTool ({NwExe})", nwExe);
            }

            return Task.CompletedTask;
        }

        // 3. No playable exe found under the game folder — product page it is.
        OpenUrlInChromeIfAvailable(url);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Finds the main game executable under <paramref name="dir"/>, scanning up
    /// to two levels deep (some games nest their exe one folder down). Support
    /// exes (Unity crash handler, config tool, uninstallers) are ignored.
    /// </summary>
    private static string? FindMainGameExe(string dir)
    {
        var candidates = new List<(string Path, int Score)>();
        var dirName = Path.GetFileName(dir.TrimEnd('\\', '/'));

        void Scan(string current, int depth)
        {
            foreach (var file in SafeEnumerateFiles(current, "*.exe"))
            {
                var fileName = Path.GetFileName(file);
                if (AuxiliaryExeNames.Contains(fileName))
                {
                    continue;
                }

                candidates.Add((file, Score(fileName, dirName)));
            }

            if (depth >= 2)
            {
                return;
            }

            foreach (var sub in SafeEnumerateDirectories(current))
            {
                Scan(sub, depth + 1);
            }
        }

        Scan(dir, 0);
        return candidates.OrderByDescending(c => c.Score).Select(c => c.Path).FirstOrDefault();
    }

    private static int Score(string fileName, string dirName)
    {
        if (fileName.Equals("Game.exe", StringComparison.OrdinalIgnoreCase))
        {
            return 100;
        }

        if (fileName.Equals("nw.exe", StringComparison.OrdinalIgnoreCase))
        {
            return 90;
        }

        // Game folders often carry a "[RJxxxxxx]" suffix; drop it before
        // comparing so "Lilitales~莉莉传说~ [RJ137150]" matches "Lilitales_cn".
        var dirBase = StripTrailingBrackets(dirName);
        var fileBase = Path.GetFileNameWithoutExtension(fileName);
        if (fileBase.StartsWith(dirBase, StringComparison.OrdinalIgnoreCase) ||
            dirBase.StartsWith(fileBase, StringComparison.OrdinalIgnoreCase))
        {
            return 80;
        }

        return 60;
    }

    private static string StripTrailingBrackets(string name)
    {
        while (true)
        {
            var lastOpen = name.LastIndexOf('[');
            if (lastOpen > 0 && name.EndsWith(']') && lastOpen < name.Length - 1)
            {
                name = name[..lastOpen].TrimEnd(' ', '-', '_');
            }
            else
            {
                return name;
            }
        }
    }

    private static IEnumerable<string> SafeEnumerateFiles(string dir, string pattern)
    {
        try
        {
            return Directory.EnumerateFiles(dir, pattern);
        }
        catch (Exception)
        {
            return [];
        }
    }

    private static IEnumerable<string> SafeEnumerateDirectories(string dir)
    {
        try
        {
            return Directory.EnumerateDirectories(dir);
        }
        catch (Exception)
        {
            return [];
        }
    }

    /// <summary>
    /// Runs a .bat through cmd without a visible console window.
    /// </summary>
    private static void StartHiddenCmd(string batPath, string workingDir)
    {
        var startInfo = new ProcessStartInfo("cmd.exe")
        {
            WorkingDirectory = workingDir,
            UseShellExecute = false,
            CreateNoWindow = true,
            WindowStyle = ProcessWindowStyle.Hidden
        };
        startInfo.ArgumentList.Add("/c");
        startInfo.ArgumentList.Add(batPath);
        Process.Start(startInfo);
    }

    private static void StartProcess(string exePath, string? workingDir, string? args)
    {
        var startInfo = new ProcessStartInfo(exePath)
        {
            WorkingDirectory = workingDir,
            UseShellExecute = true
        };
        if (args != null)
        {
            startInfo.ArgumentList.Add(args);
        }
        Process.Start(startInfo);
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
