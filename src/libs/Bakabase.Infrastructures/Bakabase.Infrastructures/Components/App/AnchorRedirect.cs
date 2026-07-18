using System;
using System.IO;

namespace Bakabase.Infrastructures.Components.App
{
    /// <summary>
    /// Reads and writes an anchor redirect file that points from the default AppData
    /// directory to the actual data directory when the user has relocated their data.
    /// </summary>
    public static class AnchorRedirect
    {
        public const string FileName = ".bakabase-redirect";

        public static bool Exists(string anchorDir) =>
            File.Exists(Path.Combine(anchorDir, FileName));

        public static string? TryRead(string anchorDir)
        {
            var path = Path.Combine(anchorDir, FileName);
            if (!File.Exists(path)) return null;

            var content = File.ReadAllText(path).Trim();
            if (string.IsNullOrWhiteSpace(content)) return null;

            if (!Path.IsPathRooted(content))
                throw new InvalidOperationException(
                    $"Anchor redirect contains a relative path: '{content}'");

            return Path.TrimEndingDirectorySeparator(Path.GetFullPath(content));
        }

        public static void Write(string anchorDir, string targetDir)
        {
            if (!Path.IsPathRooted(targetDir))
                throw new ArgumentException("Target path must be absolute.", nameof(targetDir));

            var resolvedAnchor = Path.TrimEndingDirectorySeparator(Path.GetFullPath(anchorDir));
            var resolvedTarget = Path.TrimEndingDirectorySeparator(Path.GetFullPath(targetDir));

            if (string.Equals(resolvedAnchor, resolvedTarget, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "Cannot redirect anchor to itself.");

            File.WriteAllText(Path.Combine(anchorDir, FileName), resolvedTarget);
        }

        public static void Delete(string anchorDir)
        {
            var path = Path.Combine(anchorDir, FileName);
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
