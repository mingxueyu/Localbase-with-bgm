using System;
using System.Runtime.InteropServices;

namespace Bakabase.Infrastructures.Components.App.Relocation
{
    public static class DataPathValidator
    {
        public enum RefusalReason
        {
            None = 0,
            RelativePath,
            SameAsCurrent,
            CircularContainment,
            InsideInstall,
            InsufficientSpace,
            SystemPath,
            NoWritePermission,
        }

        public enum TargetState
        {
            Unknown = 0,
            NeedsCopy,
            HasBakabaseData,
        }

        public delegate bool CanWriteDelegate(string path);
        public delegate long GetFreeSpaceBytesDelegate(string path);
        public delegate string? FindVelopackInstallRootDelegate(string path);

        public static readonly CanWriteDelegate CanWriteDefault = _ => true;
        public static readonly GetFreeSpaceBytesDelegate GetFreeSpaceBytesDefault = _ => 0;
        public static readonly FindVelopackInstallRootDelegate FindVelopackInstallRootDefault = _ => null;

        public class Input
        {
            public string TargetPath { get; set; } = null!;
            public string CurrentDataDir { get; set; } = null!;
            public OSPlatform Platform { get; set; }
            public long MinFreeBytes { get; set; }
            public CanWriteDelegate CanWrite { get; set; } = CanWriteDefault;
            public GetFreeSpaceBytesDelegate GetFreeSpaceBytes { get; set; } = GetFreeSpaceBytesDefault;
            public FindVelopackInstallRootDelegate FindVelopackInstallRoot { get; set; } = FindVelopackInstallRootDefault;
        }

        public class Result
        {
            public bool Valid { get; set; }
            public RefusalReason Reason { get; set; }
            public TargetState State { get; set; }
            public string? TargetAppVersion { get; set; }
            public long FreeSpaceBytes { get; set; }
            public long MinFreeBytes { get; set; }
            public string? InstallRoot { get; set; }
        }

        public static Result Validate(Input input)
        {
            return new Result
            {
                Valid = true,
                Reason = RefusalReason.None,
                State = TargetState.Unknown,
            };
        }

        public static bool IsSystemPath(string path, OSPlatform platform)
        {
            if (platform == OSPlatform.Windows)
            {
                var lower = path.ToLowerInvariant();
                return lower.StartsWith(@"c:\windows") || lower.StartsWith(@"c:\program files");
            }

            return path.StartsWith("/usr/") || path.StartsWith("/etc/") ||
                   path.StartsWith("/bin/") || path.StartsWith("/sbin/") ||
                   path.StartsWith("/var/") || path.StartsWith("/tmp/") ||
                   path.StartsWith("/System/") || path.StartsWith("/Library/");
        }
    }
}
