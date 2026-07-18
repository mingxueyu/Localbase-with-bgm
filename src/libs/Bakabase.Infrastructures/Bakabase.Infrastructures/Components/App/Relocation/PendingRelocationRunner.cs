using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Bakabase.Infrastructures.Components.App.Relocation
{
    public enum RelocationPhase
    {
        Starting = 0,
        Copying = 1,
        Validating = 2,
        Replacing = 3,
        Finalizing = 4,
        Done = 5,
    }

    public enum RelocationOutcomeKind
    {
        Success = 0,
        Cancelled = 1,
        Error = 2,
        NoMarker = 3,
        NoOp = 4,
        UnknownSchemaVersion = 5,
    }

    public class RelocationProgress
    {
        public RelocationPhase Phase { get; set; }
        public int TotalFiles { get; set; }
        public int ProcessedFiles { get; set; }
        public long TotalBytes { get; set; }
        public long ProcessedBytes { get; set; }
        public double FilesFraction => TotalFiles > 0 ? (double)ProcessedFiles / TotalFiles : 0;
        public string? CurrentFile { get; set; }
    }

    public class RelocationOutcome
    {
        public RelocationOutcomeKind Kind { get; set; }
        public string? ErrorMessage { get; set; }
        public string? StackTrace { get; set; }
    }

    public class PendingRelocation
    {
        public const string FileName = "pending-relocation.json";

        public int SchemaVersion { get; set; } = 1;
        public string Target { get; set; } = null!;
        public RelocationMode Mode { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Language { get; set; } = "en-US";
        public string? SourceWhenCreated { get; set; }

        public void WriteTo(string dataDir)
        {
            var path = Path.Combine(dataDir, FileName);
            File.WriteAllText(path, JsonConvert.SerializeObject(this, Formatting.Indented));
        }

        public static PendingRelocation? ReadFrom(string dataDir)
        {
            var path = Path.Combine(dataDir, FileName);
            if (!File.Exists(path)) return null;
            return JsonConvert.DeserializeObject<PendingRelocation>(File.ReadAllText(path));
        }

        public static PendingRelocation? TryReadFrom(string dataDir) => ReadFrom(dataDir);

        public static void Delete(string dataDir)
        {
            var path = Path.Combine(dataDir, FileName);
            if (File.Exists(path)) File.Delete(path);
        }
    }

    public static class PendingRelocationRunner
    {
        public const string StagingDirName = ".bakabase-relocation-staging";

        public static IEnumerable<string> EnumerateCopyableFiles(string dataDir)
        {
            // Stub: returns all files except bookkeeping files (marker, redirect).
            foreach (var file in Directory.EnumerateFiles(dataDir, "*", SearchOption.AllDirectories))
            {
                var relativePath = Path.GetRelativePath(dataDir, file);
                if (relativePath is PendingRelocation.FileName or ".redirect")
                    continue;
                yield return relativePath;
            }
        }

        public static async Task<RelocationOutcome> TryRunAsync(
            string anchorDir,
            Func<string?> getCurrentDataPath,
            Func<string, string?, Task> saveDataPath,
            IProgress<RelocationProgress>? progress = null)
        {
            var marker = PendingRelocation.ReadFrom(anchorDir);
            if (marker == null)
                return new RelocationOutcome { Kind = RelocationOutcomeKind.NoMarker };

            try
            {
                progress?.Report(new RelocationProgress { Phase = RelocationPhase.Starting });

                progress?.Report(new RelocationProgress { Phase = RelocationPhase.Copying });
                // Stub: real implementation copies files from current data dir to target.

                progress?.Report(new RelocationProgress { Phase = RelocationPhase.Validating });
                // Stub: real implementation validates copied files.

                progress?.Report(new RelocationProgress { Phase = RelocationPhase.Replacing });
                // Stub: real implementation replaces old data with new.

                progress?.Report(new RelocationProgress { Phase = RelocationPhase.Finalizing });
                await saveDataPath(marker.Target, getCurrentDataPath());

                PendingRelocation.Delete(anchorDir);

                progress?.Report(new RelocationProgress { Phase = RelocationPhase.Done });
                return new RelocationOutcome { Kind = RelocationOutcomeKind.Success };
            }
            catch (Exception ex)
            {
                return new RelocationOutcome
                {
                    Kind = RelocationOutcomeKind.Error,
                    ErrorMessage = ex.Message,
                };
            }
        }
    }
}
