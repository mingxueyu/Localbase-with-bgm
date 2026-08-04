using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Bakabase.Abstractions.Components.Localization;
using Bakabase.Abstractions.Components.Tasks;
using Bakabase.Abstractions.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Bakabase.Modules.ThirdParty.ThirdParties.DLsite;

/// <summary>
/// One-shot startup task that generates "与工具一同启动.bat" for every DLsite
/// game that lacks one (and recreates the MTool_Game_Tmp copy for scripts whose
/// copy is gone). Everything the MTool pipeline needs is in place before the
/// user clicks play, so playback never falls back to the manual flow.
/// </summary>
public class MToolLaunchScriptSyncTask : AbstractPredefinedBTaskBuilder
{
    public MToolLaunchScriptSyncTask(IServiceProvider serviceProvider, IBakabaseLocalizer localizer)
        : base(serviceProvider, localizer)
    {
    }

    public override string Id => "MToolLaunchScriptSync";

    public override bool IsEnabled()
    {
        // Only meaningful when an MTool install is present; without it there is
        // nothing to generate scripts for.
        return true;
    }

    public override TimeSpan? GetInterval() => null; // one-shot at startup

    public override async Task RunAsync(BTaskArgs args)
    {
        await using var scope = CreateScope();
        var workService = scope.ServiceProvider.GetRequiredService<IDLsiteWorkService>();
        var generator = scope.ServiceProvider.GetRequiredService<MToolLaunchScriptGenerator>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<MToolLaunchScriptSyncTask>>();

        var works = await workService.GetAll();
        var gameDirs = works
            .Where(w => !string.IsNullOrWhiteSpace(w.LocalPath))
            .Select(w => w.LocalPath!)
            .Where(Directory.Exists)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var generated = 0;
        var repaired = 0;
        for (var i = 0; i < gameDirs.Count; i++)
        {
            await args.YieldAsync();
            var gameDir = gameDirs[i];

            var bat = Path.Combine(gameDir, MToolLaunchScriptGenerator.LaunchBatFileName);
            var needsRepair = File.Exists(bat) && !MToolLaunchScriptGenerator.LaunchBatTargetsExistingGameCopy(bat);
            if (generator.TryEnsureLaunchScript(gameDir, args.CancellationToken))
            {
                if (needsRepair)
                {
                    repaired++;
                }
                else
                {
                    generated++;
                }
            }

            await args.UpdateTask(t =>
            {
                t.Percentage = (i + 1) * 100 / gameDirs.Count;
                t.Process = $"{i + 1}/{gameDirs.Count}";
            });
        }

        logger.LogInformation("MTool launch script sync: {Generated} generated, {Repaired} repaired, {Total} scanned",
            generated, repaired, gameDirs.Count);
    }
}
