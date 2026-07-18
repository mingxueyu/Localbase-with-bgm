using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Bakabase.Infrastructures.Components.App
{
    public static class OsShell
    {
        public static void Open(string path, bool openInDirectory)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                if (openInDirectory)
                {
                    Process.Start("explorer.exe", $"/select,\"{path}\"");
                }
                else
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = path,
                        UseShellExecute = true
                    });
                }
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                Process.Start("open", openInDirectory ? $"-R \"{path}\"" : $"\"{path}\"");
            }
            else
            {
                Process.Start("xdg-open", openInDirectory ? $"\"{System.IO.Path.GetDirectoryName(path)}\"" : $"\"{path}\"");
            }
        }
    }
}
