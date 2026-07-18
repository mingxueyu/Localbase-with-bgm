using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Bakabase.Infrastructures.Components.App
{
    /// <summary>
    /// Resolves the default AppData directory for the current platform,
    /// respecting BAKABASE_DATA_DIR overrides.
    /// </summary>
    public static class DefaultAppDataPathResolver
    {
        /// <summary>
        /// On Windows, the AppData folder sits under LocalApplicationData with this
        /// distinct name so it is outside the Velopack install root — uninstall and
        /// repair both wipe the install root, and we don't want user data caught in
        /// that blast radius.
        /// </summary>
        public const string WindowsAppDataFolderName = "Bakabase.AppData";

        public static string Resolve(
            OSPlatform platform,
            Func<string, string?> getEnv,
            Func<Environment.SpecialFolder, string> getFolderPath,
            string folderName,
            bool isDebug = false)
        {
            var envOverride = getEnv("BAKABASE_DATA_DIR");
            if (!string.IsNullOrEmpty(envOverride))
            {
                if (!Path.IsPathRooted(envOverride))
                    throw new InvalidOperationException(
                        "BAKABASE_DATA_DIR must be an absolute path.");

                return Path.GetFullPath(envOverride);
            }

            if (platform == OSPlatform.Windows)
            {
                if (isDebug)
                {
                    var appData = getFolderPath(Environment.SpecialFolder.ApplicationData);
                    return Path.Combine(appData, folderName + ".Debugging");
                }
                var localAppData = getFolderPath(Environment.SpecialFolder.LocalApplicationData);
                return Path.Combine(localAppData, WindowsAppDataFolderName);
            }

            if (platform == OSPlatform.OSX)
            {
                var home = getFolderPath(Environment.SpecialFolder.UserProfile);
                return Path.Combine(home, "Library", "Application Support", folderName);
            }

            // Linux / other: XDG_DATA_HOME or ~/.local/share
            var xdgDataHome = getEnv("XDG_DATA_HOME");
            if (!string.IsNullOrEmpty(xdgDataHome))
                return Path.Combine(xdgDataHome, folderName);

            var profile = getFolderPath(Environment.SpecialFolder.UserProfile);
            return Path.Combine(profile, ".local", "share", folderName);
        }
    }
}
