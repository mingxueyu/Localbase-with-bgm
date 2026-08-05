using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading;
using Bakabase.Modules.ThirdParty.Abstractions.Http;
using Bootstrap.Components.Configuration.Abstractions;
using Microsoft.Extensions.Logging;

namespace Bakabase.Modules.ThirdParty.ThirdParties.DLsite;

/// <summary>
/// Generates and repairs the MTool launch script ("与工具一同启动.bat") for DLsite
/// games, reproducing MTool's own mechanism:
///   - Every game runs in place from its original folder, ASCII path or not —
///     MTool's modern mzHook flow handles non-ASCII paths natively (recorded
///     0805), so no whole-game copy to MTool_Game_Tmp is made anymore.
///   - The script injects the engine-specific hook and opens MTool, exactly
///     like MTool's own generated file (UTF-8 no BOM, CRLF), with a %~dp0
///     relative inject target so it stays valid wherever the folder lives.
///   - Companion config records (gameLaunchs\&lt;md5&gt; + gameLib\&lt;md5&gt;.gljson)
///     are written so MTool's UI lists the game and keeps its data editable.
/// </summary>
public class MToolLaunchScriptGenerator
{
    /// <summary>The launch script MTool generates next to a game.</summary>
    public const string LaunchBatFileName = "与工具一同启动.bat";

    /// <summary>Default MTool install root used when IDLsiteOptions.MToolPath isn't configured.</summary>
    public const string DefaultMToolPath = @"F:\galgame\MTool";

    /// <summary>Exe names that are game support files rather than the game itself.</summary>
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

    private enum EngineKind
    {
        Rgss,
        Wolf,
        Mv,
        Mz,
        Srpg,
        Agtk,
        Unsupported
    }

    private readonly IBOptions<IDLsiteOptions> _options;
    private readonly ILogger<MToolLaunchScriptGenerator> _logger;

    public MToolLaunchScriptGenerator(IBOptions<IDLsiteOptions> options, ILogger<MToolLaunchScriptGenerator> logger)
    {
        _options = options;
        _logger = logger;
    }

    /// <summary>
    /// Makes sure a working launch script exists for <paramref name="gameDir"/>:
    /// generates one when missing, or rewrites one whose inject target is gone
    /// (a copy-era script still pointing into the deleted MTool_Game_Tmp).
    /// Returns true when a script whose inject target exists is in place
    /// afterwards.
    /// </summary>
    public bool TryEnsureLaunchScript(string gameDir, CancellationToken ct)
    {
        try
        {
            // DB-stored game dirs can carry forward slashes (registered by the
            // watcher scripts); MTool and the gameLaunchs hash algorithm use
            // backslashes throughout, so normalize before any Path.Combine or
            // md5 — a mixed-separator record key would never match the one
            // MTool computes from the exe path it knows.
            gameDir = gameDir.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);

            var mToolRoot = string.IsNullOrWhiteSpace(_options.Value.MToolPath)
                ? DefaultMToolPath
                : _options.Value.MToolPath;
            var mToolToolDir = Path.Combine(mToolRoot, "Tool");
            var injectExe = Path.Combine(mToolToolDir, "loaders", "inject.exe");
            var nwExe = Path.Combine(mToolToolDir, "nw.exe");
            if (!File.Exists(injectExe) || !File.Exists(nwExe))
            {
                _logger.LogWarning("MTool install incomplete ({Inject}, {Nw}) — cannot generate launch script", injectExe, nwExe);
                return false;
            }

            var mainExe = FindMainGameExe(gameDir);
            if (mainExe == null)
            {
                _logger.LogInformation("No game exe found under {Dir} — skip launch script", gameDir);
                return false;
            }

            var engine = DetectEngine(gameDir, mainExe);
            if (engine == EngineKind.Unsupported)
            {
                _logger.LogInformation("Unsupported engine for {Dir} (exe {Exe}) — MTool cannot hook it", gameDir, Path.GetFileName(mainExe));
                return false;
            }

            var hookDll = ResolveHookDll(engine, mainExe);
            if (hookDll == null)
            {
                _logger.LogInformation("No hook dll resolved for {Dir}", gameDir);
                return false;
            }

            // Script already working — still make sure the gameLaunchs config
            // record exists, since MTool's UI only lists games that have one.
            var bat = Path.Combine(gameDir, LaunchBatFileName);
            if (File.Exists(bat) && LaunchBatTargetsExistingGameCopy(bat))
            {
                // Trust the script's own target + hook — MTool's ground truth
                // for what it launches (Wolf/AGTK games run MTool's deployed
                // MTool_Game.exe, which FindMainGameExe never picks). The
                // record must key on that exe so the UI lookup agrees.
                var (batTarget, batHook) = ParseLaunchBat(bat);
                var batEngine = batHook is null ? null : EngineFromHook(batHook);
                if (batTarget != null && batEngine != null)
                {
                    WriteGameLaunchConfigFor(mToolToolDir, gameDir, batTarget, batEngine.Value, batHook!);
                }
                else
                {
                    WriteGameLaunchConfigFor(mToolToolDir, gameDir, mainExe, engine, hookDll);
                }

                return true;
            }

            // Every game runs in place, ASCII path or not — MTool's modern
            // mzHook flow handles non-ASCII paths natively (recorded 0805: the
            // UI launched 254 and 学園特警部 from their original Chinese/Japanese
            // paths, no copy involved). The old whole-game copy to
            // MTool_Game_Tmp was an artifact of the needEnglishPath era and
            // just multiplied disk usage for no benefit.
            WriteLaunchBat(gameDir, mainExe, mToolToolDir, injectExe, nwExe, hookDll);
            WriteGameLaunchConfigFor(mToolToolDir, gameDir, mainExe, engine, hookDll);
            return true;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Failed to generate MTool launch script for {Dir}", gameDir);
            return false;
        }
    }

    /// <summary>
    /// Writes the launch script with MTool's exact shape (UTF-8 no BOM, CRLF):
    /// chcp to UTF-8, cd to the game/copy dir, inject the hook, open MTool, and
    /// the do-not-modify notices MTool appends.
    /// </summary>
    private static void WriteLaunchBat(string batDir, string targetExe, string mToolToolDir, string injectExe, string nwExe,
        string hookDll)
    {
        var bat = Path.Combine(batDir, LaunchBatFileName);
        var exeName = Path.GetFileName(targetExe);
        // The exe often sits in a nested subfolder of the game root (the script
        // itself is always written at the root). %~dp0 expands to the script's
        // dir, so resolve the exe relative to it — that keeps both the working
        // dir and inject target correct without hardcoding.
        var relExe = Path.GetRelativePath(batDir, targetExe);
        var relExeDir = Path.GetDirectoryName(relExe) ?? "";
        var cdTarget = relExeDir.Length == 0 ? "%~dp0" : $@"%~dp0{relExeDir}\";
        var injectTarget = $@"%~dp0{relExe}";
        // The dll argument must be an absolute path: inject.exe resolves the
        // hook dll relative to its working directory (the bat cds to the game
        // dir), so a bare file name silently injects nothing — reproduced in
        // the 254 E2E (0 hooks with "mvHook.dll", all processes hooked with
        // the absolute loaders path).
        var injectDll = Path.Combine(mToolToolDir, "loaders", hookDll);
        var lines = new List<string>
        {
            "chcp 65001",
            $"@cd /d \"{cdTarget}\"",
            $"\"{injectExe}\" \"{injectTarget}\" \"{injectDll}\"",
            $"start \"\" \"{nwExe}\" \"{mToolToolDir}\"",
            $"@echo \"Please do not modify this file, it is automatically generated by the MTool. If there is an issue with the path, you can launch the tool and drag '{exeName}' into it, then click 'Start Game' to automatically regenerate the correct file.\"",
            "@echo \"If you want to package and release the game, and hope that users do not need to modify this file, please check 'Copy Tool to Game' when starting the game and follow the prompts.\"",
            $"@echo \"请不要修改该文件, 该文件由工具自动生成, 如果路径有问题, 你可以启动工具并将 '{exeName}' 拖动到工具中并点击 启动游戏 来重新自动生成正确的文件.\"",
            "@echo \"如果你想要打包发布游戏, 并且希望用户不需要修改该文件, 请在共启动游戏时勾选 '复制工具到游戏' 并根据提示操作.\""
        };
        File.WriteAllText(bat, string.Join("\r\n", lines) + "\r\n", new UTF8Encoding(false));
    }

    /// <summary>
    /// Writes the gameLaunchs record for the in-place main exe — the same
    /// target the launch script uses, so both layers agree.
    /// </summary>
    private static void WriteGameLaunchConfigFor(string mToolToolDir, string gameDir, string mainExe,
        EngineKind engine, string hookDll)
    {
        // The UI library record (gameLib\*.gljson) is keyed on the *original*
        // exe path — the same game must appear in MTool's library exactly like
        // a manually dragged one. Games run in place (no MTool_Game_Tmp copy),
        // so the gameLaunchs record points at the original exe throughout.
        WriteGameLibConfig(mToolToolDir, gameDir, mainExe, engine, hookDll);
        WriteGameLaunchConfig(mToolToolDir, gameExe: mainExe, originalExe: mainExe, engine, hookDll);
    }

    /// <summary>
    /// Writes MTool's gameLaunchs configuration record so the MTool UI lists the
    /// game and its data stays editable. Reverse-engineered from MTool's own
    /// launch flow (www/data.json → js/logic/loaders.js → GameLoader.go()):
    ///   - record file name = MD5(UTF-8(finalExe path, lowercased)) under
    ///     Tool\gameLaunchs\ (verified against the 43 pre-existing records)
    ///   - JSON mirrors JSON.stringify(P, null, 4): top-level gameExe is the
    ///     exe MTool actually launches (the original path — games run in
    ///     place), constArgs.gameExe is the same, dllPath is the engine
    ///     hook — Wolf games additionally flag needEnglishPath/needEnglishExe
    ///     and carry the wolf exclusion regex.
    /// </summary>
    private static void WriteGameLaunchConfig(string mToolToolDir, string gameExe, string originalExe,
        EngineKind engine, string hookDll)
    {
        try
        {
            var configDir = Path.Combine(mToolToolDir, "gameLaunchs");
            Directory.CreateDirectory(configDir);
            var recordName = Md5HexUtf8(gameExe.ToLowerInvariant());
            var dllPath = Path.Combine(mToolToolDir, "loaders", hookDll);
            var isWolf = engine == EngineKind.Wolf;

            // Key order follows the samples written by MTool itself (observed
            // in Tool\fakeLocalStorage.json lastLaunchLibConfig). lazyInject
            // stays false like the UI — the launch script injects via
            // inject.exe, no winmm/version dll trick; needEnglishPath is only
            // for Wolf, since the UI runs non-ASCII NW.js paths directly.
            var config = new Dictionary<string, object?>
            {
                ["gameExe"] = gameExe,
                ["injectAtOEP"] = true,
                ["makeLaunchBat"] = true,
                ["lazyInject"] = false,
                ["injectOnTheFly"] = false,
                ["waitExternalInject"] = false,
                ["packageRelease"] = false,
                ["selfNWStart"] = false,
                ["largeAddressAware"] = false,
                ["argAppend"] = "",
                ["forceStartGameOnly"] = false,
                ["constArgs"] = new Dictionary<string, object?>
                {
                    ["gameExe"] = originalExe,
                    ["dllPath"] = dllPath,
                    ["is64Bit"] = Is64BitExe(originalExe),
                    ["needEnglishPath"] = isWolf,
                    ["needEnglishExe"] = isWolf,
                    ["engPathRegxp"] = isWolf ? @"/Data|Save|_NetDownloadData|Game\.ini|Data\.wolf/" : null,
                    ["envAppend"] = new Dictionary<string, object?>()
                },
                ["dllPath"] = dllPath
            };

            var json = JsonSerializer.Serialize(config, new JsonSerializerOptions
            {
                WriteIndented = true,
                IndentSize = 4
            });
            File.WriteAllText(Path.Combine(configDir, recordName), json, new UTF8Encoding(false));
        }
        catch (Exception e)
        {
            // The config record is an enhancement on top of the launch script —
            // a failure here must not break script generation or playback.
            Console.Error.WriteLine($"Failed to write MTool gameLaunchs config for {gameExe}: {e.Message}");
        }
    }

    /// <summary>
    /// Writes MTool's game-library record (Tool\gameLib\&lt;hash&gt;.gljson) so the
    /// game appears in the MTool UI library exactly like a manually dragged one.
    /// Format captured live from a UI launch (学園特警部, 0805): the record name
    /// is MD5(UTF-8(original exe path, lowercased)) — the UI's libConfKey — and
    /// the JSON mirrors the captured gljson: launch params (no top-level
    /// gameExe/dllPath — those live in constArgs, dllPath relative to Tool)
    /// plus a libConf block with path/libConfKey/added/lastLaunchInLib.
    /// </summary>
    private static void WriteGameLibConfig(string mToolToolDir, string gameDir, string mainExe,
        EngineKind engine, string hookDll)
    {
        try
        {
            var libDir = Path.Combine(mToolToolDir, "gameLib");
            Directory.CreateDirectory(libDir);
            var recordName = Md5HexUtf8(mainExe.ToLowerInvariant());
            var isWolf = engine == EngineKind.Wolf;
            var now = DateTimeOffset.Now.ToUnixTimeMilliseconds();
            var dirName = Path.GetFileName(gameDir.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)) ?? "";
            var title = Regex.Replace(dirName, @"\s*\[RJ\d+\]\s*$", "");

            var config = new Dictionary<string, object?>
            {
                ["injectAtOEP"] = true,
                ["makeLaunchBat"] = true,
                ["lazyInject"] = false,
                ["injectOnTheFly"] = false,
                ["waitExternalInject"] = false,
                ["packageRelease"] = false,
                ["selfNWStart"] = false,
                ["largeAddressAware"] = false,
                ["argAppend"] = "",
                ["forceStartGameOnly"] = false,
                ["constArgs"] = new Dictionary<string, object?>
                {
                    ["gameExe"] = mainExe,
                    ["dllPath"] = $@"loaders\{hookDll}",
                    ["is64Bit"] = Is64BitExe(mainExe),
                    ["needEnglishPath"] = isWolf,
                    ["needEnglishExe"] = isWolf,
                    ["engPathRegxp"] = isWolf ? @"/Data|Save|_NetDownloadData|Game\.ini|Data\.wolf/" : null,
                    ["envAppend"] = new Dictionary<string, object?>()
                },
                ["libConf"] = new Dictionary<string, object?>
                {
                    ["path"] = mainExe,
                    ["libConfKey"] = recordName,
                    ["added"] = now,
                    ["lastLaunchInLib"] = now,
                    ["engine"] = "",
                    ["title"] = title,
                    ["titleTrs"] = title,
                    ["titleUser"] = "",
                    ["icon"] = "",
                    ["pic"] = "",
                    ["comment"] = ""
                }
            };

            var json = JsonSerializer.Serialize(config, new JsonSerializerOptions
            {
                WriteIndented = true,
                IndentSize = 4
            });
            File.WriteAllText(Path.Combine(libDir, recordName + ".gljson"), json, new UTF8Encoding(false));
        }
        catch (Exception e)
        {
            // Like the gameLaunchs record, the library entry is an enhancement —
            // a failure here must not break script generation or playback.
            Console.Error.WriteLine($"Failed to write MTool gameLib config for {mainExe}: {e.Message}");
        }
    }

    private static string? ResolveHookDll(EngineKind engine, string mainExe)
    {
        // MV and MZ share the mzHook* family — MTool's UI never uses mvHook
        // (verified: mvHook appears nowhere in loader.bin.ff, and 0 of the 43
        // UI-written gameLaunchs records reference it; our 254 E2E proved
        // mzHook32 loads under HVCI when the dll path resolves).
        return engine switch
        {
            EngineKind.Rgss => "RGSSHook.dll",
            EngineKind.Wolf => "wolfHook.dll",
            EngineKind.Mv => Is64BitExe(mainExe) ? "mzHook.dll" : "mzHook32.dll",
            EngineKind.Mz => Is64BitExe(mainExe) ? "mzHook.dll" : "mzHook32.dll",
            EngineKind.Srpg => "SRPGHook.dll",
            EngineKind.Agtk => "AgtkHook.dll",
            _ => null
        };
    }

    /// <summary>Detects the engine from markers around the main exe (2-level scan).</summary>
    private static EngineKind DetectEngine(string gameDir, string mainExe)
    {
        var exeDir = Path.GetDirectoryName(mainExe)!;
        foreach (var dir in new[] { exeDir, gameDir }.Distinct())
        {
            if (File.Exists(Path.Combine(dir, "Game.rgss3a")) || File.Exists(Path.Combine(dir, "Game.rgss2a")) ||
                File.Exists(Path.Combine(dir, "Game.rgss")) || File.Exists(Path.Combine(dir, "System", "RGSS301.dll")))
            {
                return EngineKind.Rgss;
            }

            if (HasWolfMarkers(dir))
            {
                return EngineKind.Wolf;
            }

            if (HasMakerJsMarker(dir, "rmmz_core.js"))
            {
                return EngineKind.Mz;
            }

            if (HasMakerJsMarker(dir, "rpg_core.js"))
            {
                return EngineKind.Mv;
            }

            if (SafeEnumerateFiles(dir, "*.rvproj").Any() || SafeEnumerateFiles(dir, "*.ssprj").Any())
            {
                return EngineKind.Srpg;
            }

            // NW.js shell games (single-file packed RPG Maker titles like
            // 学園特警部, whose 1GB Game_boxed.exe keeps only a save folder
            // under www) carry no rmmz/rpg_core marker. MTool treats every
            // NW.js game as MV/MZ and hooks mzHook32/mzHook by bitness — the
            // www directory is the shell's signature, mirror that.
            if (Directory.Exists(Path.Combine(dir, "www")))
            {
                return EngineKind.Mv;
            }

            // Electron apps ship an asar-packed shell (resources\app.asar,
            // like 淫界探偵アラカ) — same hook family as NW.js.
            if (File.Exists(Path.Combine(dir, "resources", "app.asar")))
            {
                return EngineKind.Mv;
            }

            // AGTK (Action Game Toolkit) exports ship the cocos2d-based player:
            // player.lib + VLC-style plugins\ + Resources\ at the game root.
            if (File.Exists(Path.Combine(dir, "player.lib")) &&
                Directory.Exists(Path.Combine(dir, "plugins")) &&
                Directory.Exists(Path.Combine(dir, "Resources")))
            {
                return EngineKind.Agtk;
            }
        }

        // Nested layouts keep markers one level down (game inside a subfolder).
        foreach (var sub in SafeEnumerateDirectories(gameDir))
        {
            if (File.Exists(Path.Combine(sub, "Game.rgss3a")) || File.Exists(Path.Combine(sub, "Game.rgss2a")) ||
                File.Exists(Path.Combine(sub, "Game.rgss")) || File.Exists(Path.Combine(sub, "System", "RGSS301.dll")))
            {
                return EngineKind.Rgss;
            }

            if (HasWolfMarkers(sub))
            {
                return EngineKind.Wolf;
            }

            if (HasMakerJsMarker(sub, "rmmz_core.js"))
            {
                return EngineKind.Mz;
            }

            if (HasMakerJsMarker(sub, "rpg_core.js"))
            {
                return EngineKind.Mv;
            }

            if (SafeEnumerateFiles(sub, "*.rvproj").Any() || SafeEnumerateFiles(sub, "*.ssprj").Any())
            {
                return EngineKind.Srpg;
            }

            if (Directory.Exists(Path.Combine(sub, "www")) ||
                File.Exists(Path.Combine(sub, "resources", "app.asar")))
            {
                return EngineKind.Mv;
            }

            if (File.Exists(Path.Combine(sub, "player.lib")))
            {
                return EngineKind.Agtk;
            }
        }

        return EngineKind.Unsupported;
    }

    private static bool HasWolfMarkers(string dir)
    {
        // Most Wolf games keep their scripts in Data\*.wolf; some titles ship a
        // single Data.wolf file at the game root instead (observed on
        // アイスハート and 异世界通信).
        if (File.Exists(Path.Combine(dir, "Data.wolf")))
        {
            return true;
        }

        var dataDir = Path.Combine(dir, "Data");
        if (Directory.Exists(dataDir))
        {
            foreach (var f in SafeEnumerateFiles(dataDir, "*.wolf"))
            {
                return true;
            }
        }

        return Directory.Exists(Path.Combine(dir, "Archive")) && Directory.Exists(Path.Combine(dir, "System"));
    }

    private static bool HasMakerJsMarker(string dir, string jsName)
    {
        foreach (var candidate in new[]
                 {
                     Path.Combine(dir, "www", "js", jsName),
                     Path.Combine(dir, "js", jsName)
                 })
        {
            if (File.Exists(candidate))
            {
                return true;
            }
        }

        var packageJson = Path.Combine(dir, "package.json");
        return File.Exists(packageJson) &&
               File.ReadAllText(packageJson).Contains(jsName.Replace("_core.js", ""), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Finds the main game executable, scanning up to two levels deep.</summary>
    public string? FindMainGameExe(string dir)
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

                // Games shipping a copy of MTool itself ("复制工具到游戏"
                // releases) carry a nested MTool\Tool tree — its nw.exe would
                // out-score the real game exe (90 vs 60) and hijack the
                // launch target, so its exes are never candidates.
                if (file.Contains($"{Path.DirectorySeparatorChar}MTool{Path.DirectorySeparatorChar}Tool{Path.DirectorySeparatorChar}",
                        StringComparison.OrdinalIgnoreCase))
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

    /// <summary>
    /// Returns false when the launch script still points into the legacy
    /// MTool_Game_Tmp copy root (a copy-era script whose target no longer
    /// exists after the copies were deleted), so the caller rewrites it
    /// in-place. When the target is gone the injector exits with
    /// ERROR_FILE_NOT_FOUND ("CPW exit with errorcode 2") and the game never
    /// starts — never run such a script.
    /// </summary>
    public static bool LaunchBatTargetsExistingGameCopy(string batPath)
    {
        try
        {
            var (target, _) = ParseLaunchBat(batPath);
            if (target == null)
            {
                return true; // not the MTool-generated shape — run it as-is
            }

            return File.Exists(target);
        }
        catch (Exception)
        {
            return true;
        }
    }

    /// <summary>
    /// Parses an MTool-generated launch script's inject line into the absolute
    /// exe target (resolving %~dp0 relative to the script) and the hook dll
    /// file name. Returns (null, null) when the script isn't MTool's shape.
    /// </summary>
    private static (string? Target, string? HookDll) ParseLaunchBat(string batPath)
    {
        var text = File.ReadAllText(batPath);
        var m = Regex.Match(text, @"loaders[\\/]inject\.exe""\s+""([^""]+\.exe)""\s+""[^""]*[\\/]([^""\\/]+\.dll)""");
        if (!m.Success)
        {
            return (null, null);
        }

        var target = m.Groups[1].Value;
        if (target.StartsWith("%~dp0", StringComparison.OrdinalIgnoreCase))
        {
            target = Path.Combine(Path.GetDirectoryName(batPath) ?? "", target[5..].TrimStart('\\', '/'));
        }

        return (target, m.Groups[2].Value);
    }

    /// <summary>Maps a hook dll back to the engine kind it belongs to.</summary>
    private static EngineKind? EngineFromHook(string hookDll)
    {
        return hookDll.ToLowerInvariant() switch
        {
            "rgsshook.dll" => EngineKind.Rgss,
            "wolfhook.dll" => EngineKind.Wolf,
            "mzhook.dll" or "mzhook32.dll" or "mvhook.dll" => EngineKind.Mv,
            "srpghook.dll" => EngineKind.Srpg,
            "agtkhook.dll" => EngineKind.Agtk,
            _ => null
        };
    }

    private static string Md5HexUtf8(string value)
    {
        var hash = MD5.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static bool Is64BitExe(string exePath)
    {
        try
        {
            using var fs = File.OpenRead(exePath);
            Span<byte> header = stackalloc byte[0x40];
            fs.ReadExactly(header);

            var peOffset = BitConverter.ToInt32(header[0x3c..0x40]);
            if (peOffset < 0 || peOffset + 6 > fs.Length)
            {
                return false;
            }

            fs.Position = peOffset + 4;
            Span<byte> machine = stackalloc byte[2];
            fs.Read(machine);
            return BitConverter.ToUInt16(machine) == 0x8664;
        }
        catch (Exception)
        {
            return false;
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
}
