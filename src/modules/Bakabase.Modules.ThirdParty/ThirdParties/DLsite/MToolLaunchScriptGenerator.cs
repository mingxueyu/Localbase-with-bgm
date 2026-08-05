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
///   - Games whose folder path contains non-ASCII characters are copied verbatim
///     to C:\Users\Public\MTool_Game_Tmp\&lt;hash&gt;, where the hash is the MD5
///     (UTF-8) of the exe path MTool was configured with — reverse-engineered from
///     the existing 21 copies / gameLaunchs records on this machine
///     (wolf games hash their MTool_Game.exe path, the others their Game.exe path).
///   - Wolf RPG Editor games get MTool's bundled engine (loaders\Wolf\Wolfexe*)
///     deployed as MTool_Game.exe, chosen by nearest engine exe size.
///   - The launch script then injects the engine-specific hook and opens MTool,
///     exactly like MTool's own generated file (UTF-8 no BOM, CRLF).
/// Games on pure-ASCII paths need no copy — MTool runs them in place.
/// </summary>
public class MToolLaunchScriptGenerator
{
    /// <summary>The launch script MTool generates next to a game.</summary>
    public const string LaunchBatFileName = "与工具一同启动.bat";

    /// <summary>Default MTool install root used when IDLsiteOptions.MToolPath isn't configured.</summary>
    public const string DefaultMToolPath = @"F:\galgame\MTool";

    /// <summary>Where MTool keeps its copies of games with non-ASCII paths.</summary>
    private const string CopyRoot = @"C:\Users\Public\MTool_Game_Tmp";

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

    /// <summary>
    /// MTool's bundled Wolf engines (loaders\Wolf\Wolfexe*). The exe size of the
    /// game's own engine picks the template for new copies (exact match first,
    /// nearest otherwise, base as last resort); existing copies carry MTool's own
    /// deployment which is reused as-is during repairs.
    /// </summary>
    private static readonly (string TemplateDir, string TemplateExe, long EngineSize)[] WolfTemplates =
    [
        ("Wolfexe", "Game.exe", 6365184),
        ("Wolfexe224p", "Game.exe", 6963200),
        ("Wolfexe300p", "GamePro.exe", 7578112),
        ("Wolfexe3322p", "GamePro.exe", 7919104),
        ("Wolfexe350p", "GamePro.exe", 12371456),
        ("Wolfexe3611p", "GamePro.exe", 12325376)
    ];

    private enum EngineKind
    {
        Rgss,
        Wolf,
        Mv,
        Mz,
        Srpg,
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
    /// generates one when missing, or recreates the MTool_Game_Tmp copy when an
    /// existing script's target copy is gone (ghost dirs). Returns true when a
    /// script whose inject target exists is in place afterwards.
    /// </summary>
    public bool TryEnsureLaunchScript(string gameDir, CancellationToken ct)
    {
        try
        {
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
                WriteGameLaunchConfigFor(mToolToolDir, gameDir, mainExe, engine, hookDll, ct);
                return true;
            }

            // Pure-ASCII folder: MTool runs the game in place, script only.
            if (IsPureAscii(gameDir))
            {
                WriteLaunchBat(gameDir, mainExe, mToolToolDir, injectExe, nwExe, hookDll, inPlace: true);
                WriteGameLaunchConfigFor(mToolToolDir, gameDir, mainExe, engine, hookDll, ct);
                return true;
            }

            // Non-ASCII folder: mirror MTool by copying the whole game to a hash dir.
            // The main exe often sits in a nested subfolder (game inside a
            // versioned child dir), so its location relative to gameDir must be
            // preserved in the copy — the script targets the same relative spot.
            var hash = Md5HexUtf8(mainExe);
            var copyDir = Path.Combine(CopyRoot, hash);
            var relExeDir = Path.GetDirectoryName(Path.GetRelativePath(gameDir, mainExe)) ?? "";
            var copyTarget = engine == EngineKind.Wolf
                ? Path.Combine(copyDir, relExeDir, "MTool_Game.exe")
                : Path.Combine(copyDir, relExeDir, Path.GetFileName(mainExe));
            EnsureCopyDir(copyDir, gameDir, engine, mToolToolDir, relExeDir, ct);

            WriteLaunchBat(gameDir, copyTarget, mToolToolDir, injectExe, nwExe, hookDll, inPlace: false);
            WriteGameLaunchConfigFor(mToolToolDir, gameDir, mainExe, engine, hookDll, ct);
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
    /// Ensures the copy at <paramref name="copyDir"/> exists and is healthy. A dir
    /// that exists but lacks the expected exe is a broken junction / leftover
    /// ("ghost dir") and is removed first — Directory.Exists lies about those, so
    /// the existence check goes through the actual file.
    /// </summary>
    private void EnsureCopyDir(string copyDir, string gameDir, EngineKind engine, string mToolToolDir, string relExeDir,
        CancellationToken ct)
    {
        var expectedExe = engine == EngineKind.Wolf ? "MTool_Game.exe" : "Game.exe";
        if (File.Exists(Path.Combine(copyDir, relExeDir, expectedExe)))
        {
            return; // healthy copy already in place
        }

        RemoveGhostDir(copyDir);
        Directory.CreateDirectory(copyDir);
        CopyDirectory(gameDir, copyDir, ct);

        if (engine == EngineKind.Wolf)
        {
            DeployWolfExtras(gameDir, copyDir, mToolToolDir, relExeDir);
        }
    }

    /// <summary>
    /// Removes a stale directory at <paramref name="path"/> without following
    /// reparse points (a broken junction must be deleted as a link, not recurse
    /// into whatever it points at). Directory.Exists is false for broken
    /// junctions, so existence is probed via attributes.
    /// </summary>
    private static void RemoveGhostDir(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
            return;
        }

        try
        {
            var attributes = File.GetAttributes(path);
            var isReparsePoint = (attributes & FileAttributes.ReparsePoint) != 0;
            Directory.Delete(path, recursive: !isReparsePoint);
        }
        catch (Exception)
        {
            // nothing there (or already gone) — proceeding to create is fine
        }
    }

    /// <summary>
    /// Deploys MTool's Wolf engine into the copy: MTool_Game.exe (the engine MTool
    /// launches and the script injects into), wolfDataLock.json + wolfVersionFixTo
    /// markers, and the template's GuruGuruSMF4.dll (the game's own is kept as
    /// _mtoolbak, matching MTool). Files MTool already deployed in the original
    /// folder (repairs) win over templates.
    /// </summary>
    private void DeployWolfExtras(string gameDir, string copyDir, string mToolToolDir, string relExeDir)
    {
        var mToolGameExe = Path.Combine(copyDir, relExeDir, "MTool_Game.exe");
        if (!File.Exists(mToolGameExe))
        {
            var original = Path.Combine(gameDir, relExeDir, "MTool_Game.exe");
            if (File.Exists(original))
            {
                File.Copy(original, mToolGameExe, overwrite: true);
            }
            else
            {
                var template = PickWolfTemplate(gameDir, mToolToolDir, relExeDir);
                File.Copy(Path.Combine(template.TemplateDir, template.TemplateExe), mToolGameExe, overwrite: true);
            }
        }

        // Empty markers MTool always places next to its engine.
        foreach (var (name, content) in new[]
                 {
                     ("wolfDataLock.json", "{}"),
                     ("wolfVersionFixTo", "")
                 })
        {
            var copyFile = Path.Combine(copyDir, relExeDir, name);
            var originalFile = Path.Combine(gameDir, relExeDir, name);
            if (!File.Exists(copyFile))
            {
                if (File.Exists(originalFile))
                {
                    File.Copy(originalFile, copyFile);
                }
                else
                {
                    File.WriteAllText(copyFile, content);
                }
            }
        }

        var copySmu = Path.Combine(copyDir, relExeDir, "GuruGuruSMF4.dll");
        if (!File.Exists(copySmu))
        {
            var originalSmu = Path.Combine(gameDir, relExeDir, "GuruGuruSMF4.dll");
            if (File.Exists(originalSmu))
            {
                File.Copy(originalSmu, copySmu);
            }
            else
            {
                File.Copy(Path.Combine(mToolToolDir, "loaders", "Wolf", "Wolfexe", "GuruGuruSMF4.dll"), copySmu);
            }
        }
    }

    private static (string TemplateDir, string TemplateExe) PickWolfTemplate(string gameDir, string mToolToolDir,
        string relExeDir)
    {
        // The game's own engine exe usually sits next to the script Data; size
        // matching against the bundled engines is the only reliable fingerprint
        // (most game exes ship without version resources).
        var ownSizes = new List<long>();
        var exeDir = Path.Combine(gameDir, relExeDir);
        var dataDir = Path.Combine(exeDir, "Data");
        if (Directory.Exists(dataDir))
        {
            ownSizes.AddRange(SafeEnumerateFiles(dataDir, "*.exe").Select(FileSize));
        }

        foreach (var ownDir in SafeEnumerateDirectories(exeDir))
        {
            ownSizes.AddRange(SafeEnumerateFiles(ownDir, "Game*.exe").Select(FileSize));
        }

        (string, string)? best = null;
        long bestDistance = long.MaxValue;
        foreach (var tpl in WolfTemplates)
        {
            foreach (var ownSize in ownSizes)
            {
                var distance = Math.Abs(ownSize - tpl.EngineSize);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = (tpl.TemplateDir, tpl.TemplateExe);
                }
            }
        }

        var templateDir = best?.Item1 ?? "Wolfexe";
        var templateExe = best?.Item2 ?? "Game.exe";
        return (Path.Combine(mToolToolDir, "loaders", "Wolf", templateDir), templateExe);
    }

    private static long FileSize(string path)
    {
        try
        {
            return new FileInfo(path).Length;
        }
        catch (Exception)
        {
            return 0;
        }
    }

    /// <summary>
    /// Writes the launch script with MTool's exact shape (UTF-8 no BOM, CRLF):
    /// chcp to UTF-8, cd to the game/copy dir, inject the hook, open MTool, and
    /// the do-not-modify notices MTool appends.
    /// </summary>
    private static void WriteLaunchBat(string batDir, string targetExe, string mToolToolDir, string injectExe, string nwExe,
        string hookDll, bool inPlace)
    {
        var bat = Path.Combine(batDir, LaunchBatFileName);
        var exeName = Path.GetFileName(targetExe);
        // The exe often sits in a nested subfolder of the game root (the script
        // itself is always written at the root). %~dp0 expands to the script's
        // dir, so resolve the exe relative to it — for in-place games that keeps
        // both the working dir and inject target correct without hardcoding.
        var relExe = inPlace ? Path.GetRelativePath(batDir, targetExe) : "";
        var relExeDir = inPlace ? Path.GetDirectoryName(relExe) ?? "" : "";
        var cdTarget = inPlace
            ? (relExeDir.Length == 0 ? "%~dp0" : $@"%~dp0{relExeDir}\")
            : Path.GetDirectoryName(targetExe);
        var injectTarget = inPlace ? $@"%~dp0{relExe}" : targetExe;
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
    /// Resolves the exe MTool actually launches (in-place path for ASCII games,
    /// MTool_Game_Tmp copy for the rest) and writes the gameLaunchs record for
    /// it — same target the launch script uses, so both layers agree.
    /// </summary>
    private static void WriteGameLaunchConfigFor(string mToolToolDir, string gameDir, string mainExe,
        EngineKind engine, string hookDll, CancellationToken ct)
    {
        // The UI library record (gameLib\*.gljson) is keyed on the *original*
        // exe path — the same game must appear in MTool's library whether it
        // runs in place or from a copy, exactly like a manually dragged one.
        WriteGameLibConfig(mToolToolDir, gameDir, mainExe, engine, hookDll);

        if (IsPureAscii(gameDir))
        {
            WriteGameLaunchConfig(mToolToolDir, gameExe: mainExe, originalExe: mainExe, engine, hookDll);
            return;
        }

        var hash = Md5HexUtf8(mainExe);
        var copyDir = Path.Combine(CopyRoot, hash);
        var relExeDir = Path.GetDirectoryName(Path.GetRelativePath(gameDir, mainExe)) ?? "";
        var copyTarget = engine == EngineKind.Wolf
            ? Path.Combine(copyDir, relExeDir, "MTool_Game.exe")
            : Path.Combine(copyDir, relExeDir, Path.GetFileName(mainExe));
        WriteGameLaunchConfig(mToolToolDir, gameExe: copyTarget, originalExe: mainExe, engine, hookDll);
    }

    /// <summary>
    /// Writes MTool's gameLaunchs configuration record so the MTool UI lists the
    /// game and its data stays editable. Reverse-engineered from MTool's own
    /// launch flow (www/data.json → js/logic/loaders.js → GameLoader.go()):
    ///   - record file name = MD5(UTF-8(finalExe path, lowercased)) under
    ///     Tool\gameLaunchs\ — deliberately lowercase, unlike the copy-dir hash
    ///     (both algorithms verified against the 43 pre-existing records)
    ///   - JSON mirrors JSON.stringify(P, null, 4): top-level gameExe is the
    ///     exe MTool actually launches (in-place path, or the MTool_Game_Tmp
    ///     copy for non-ASCII games), constArgs.gameExe keeps the original,
    ///     dllPath is the engine hook — Wolf games additionally flag
    ///     needEnglishPath/needEnglishExe and carry the wolf exclusion regex.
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
    /// MTool's launch script targets a copy under MTool_Game_Tmp; when that copy
    /// is gone the injector exits with ERROR_FILE_NOT_FOUND ("CPW exit with
    /// errorcode 2") and the game never starts. Returns false for that case so
    /// the caller can repair instead of running a dead script.
    /// </summary>
    public static bool LaunchBatTargetsExistingGameCopy(string batPath)
    {
        try
        {
            var text = File.ReadAllText(batPath);
            var m = System.Text.RegularExpressions.Regex.Match(text, @"loaders[\\/]inject\.exe""\s+""([^""]+\.exe)""");
            if (!m.Success)
            {
                return true; // not the MTool-generated shape — run it as-is
            }

            var target = m.Groups[1].Value;
            if (target.StartsWith("%~dp0", StringComparison.OrdinalIgnoreCase))
            {
                target = Path.Combine(Path.GetDirectoryName(batPath) ?? "", target[5..].TrimStart('\\', '/'));
            }

            return File.Exists(target);
        }
        catch (Exception)
        {
            return true;
        }
    }

    private static bool IsPureAscii(string path) => path.All(c => c <= 127);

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

    private static void CopyDirectory(string sourceDir, string destDir, CancellationToken ct)
    {
        foreach (var dir in SafeEnumerateDirectories(sourceDir))
        {
            CopyDirectory(dir, Path.Combine(destDir, Path.GetFileName(dir)), ct);
        }

        Directory.CreateDirectory(destDir);
        foreach (var file in SafeEnumerateFiles(sourceDir, "*"))
        {
            ct.ThrowIfCancellationRequested();
            File.Copy(file, Path.Combine(destDir, Path.GetFileName(file)), overwrite: true);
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
