using System;
using System.IO;

namespace Bakabase.Infrastructures.Components.App
{
    /// <summary>
    /// One-shot migrator that reads <c>app.json</c> at the anchor directory and,
    /// when it contains a non-anchor DataPath, writes an AnchorRedirect and
    /// moves the file to the target.
    /// </summary>
    public static class LegacyAnchorAppJsonMigrator
    {
        public static void RunIfNeeded(string anchorDir)
        {
            // Short-circuit: if a redirect already exists, nothing to do.
            if (AnchorRedirect.Exists(anchorDir)) return;

            var appJsonPath = Path.Combine(anchorDir, EffectiveAppDataResolver.AppOptionsFileName);
            if (!File.Exists(appJsonPath)) return;

            // Stub: real implementation reads DataPath from app.json, writes redirect,
            // and moves the file. For now we're a no-op to unblock the build.
        }
    }
}
