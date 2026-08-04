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
using Bakabase.Modules.ThirdParty.Components;
using Bootstrap.Components.Configuration.Abstractions;
using Microsoft.Extensions.Logging;

namespace Bakabase.Modules.ThirdParty.ThirdParties.DLsite;

public class DLsitePlayableItemProvider : IPlayableItemProvider
{
    private readonly IDLsiteWorkService _workService;
    private readonly IBOptions<IDLsiteOptions> _options;
    private readonly MToolLaunchScriptGenerator _launchScriptGenerator;
    private readonly ILogger<DLsitePlayableItemProvider> _logger;

    public DLsitePlayableItemProvider(
        IDLsiteWorkService workService,
        IBOptions<IDLsiteOptions> options,
        MToolLaunchScriptGenerator launchScriptGenerator,
        ILogger<DLsitePlayableItemProvider> logger)
    {
        _workService = workService;
        _options = options;
        _launchScriptGenerator = launchScriptGenerator;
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
            ChromeUrlOpener.OpenUrlInChromeIfAvailable(url);
            return Task.CompletedTask;
        }

        var mToolRoot = string.IsNullOrWhiteSpace(_options.Value.MToolPath)
            ? MToolLaunchScriptGenerator.DefaultMToolPath
            : _options.Value.MToolPath;
        var mToolToolDir = Path.Combine(mToolRoot, "Tool");

        // 1. The game was already configured in MTool, which generated a
        //    launch script next to the game that injects the translation hook
        //    and opens MTool. Just run it, exactly as a manual double-click.
        //    (The script embeds MTool's path as of its creation; if MTool was
        //    moved since, MTool itself prompts to regenerate the script.)
        var launchBat = Path.Combine(gameDir, MToolLaunchScriptGenerator.LaunchBatFileName);
        if (File.Exists(launchBat) && MToolLaunchScriptGenerator.LaunchBatTargetsExistingGameCopy(launchBat))
        {
            StartHiddenCmd(launchBat, gameDir);
            return Task.CompletedTask;
        }

        // 1.5. No working script yet (missing or its copy is gone): auto-generate
        //      one the way MTool would — copy the game to MTool_Game_Tmp for
        //      non-ASCII paths, deploy the engine hook, write the script. First
        //      play click after a game is added pays the copy cost; the
        //      MToolLaunchScriptSync task pre-warms everything at startup.
        if (File.Exists(Path.Combine(mToolToolDir, "nw.exe")) &&
            File.Exists(Path.Combine(mToolToolDir, "loaders", "inject.exe")) &&
            _launchScriptGenerator.TryEnsureLaunchScript(gameDir, ct))
        {
            StartHiddenCmd(launchBat, gameDir);
            return Task.CompletedTask;
        }

        // 2. Not configured in MTool yet (or unsupported engine): launch the
        //    game directly so it's immediately playable, and open MTool so the
        //    user can drop the exe in once. MTool then generates the launch
        //    script, and step 1 takes over from the next play click on.
        var gameExe = _launchScriptGenerator.FindMainGameExe(gameDir);
        if (gameExe != null)
        {
            var nwExe = Path.Combine(mToolToolDir, "nw.exe");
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
        ChromeUrlOpener.OpenUrlInChromeIfAvailable(url);
        return Task.CompletedTask;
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

    public Task InvalidateAsync(int resourceId)
    {
        return Task.CompletedTask;
    }
}
