using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;

namespace Bakabase.Infrastructures.Components.App
{
    /// <summary>
    /// Result of legacy-install AppData detection.
    /// </summary>
    public class LegacyInstallDetectionResult
    {
        public bool ShouldNotify { get; set; }
        public string? Reason { get; set; }
        public string? LegacyPath { get; set; }
    }

    /// <summary>
    /// Detects legacy-install AppData directories on startup and raises a
    /// dismissable notice via <see cref="ILegacyInstallNotifier"/>.
    /// </summary>
    public class LegacyInstallAppDataDetector : BackgroundService
    {
        private readonly ILegacyInstallNotifier _notifier;
        private readonly LegacyInstallNoticeState _state;
        private readonly AppService _appService;

        public LegacyInstallAppDataDetector(
            ILegacyInstallNotifier notifier,
            LegacyInstallNoticeState state,
            AppService appService)
        {
            _notifier = notifier;
            _state = state;
            _appService = appService;
        }

        /// <summary>
        /// Synchronous core detection logic, exposed as a static method so tests can
        /// drive it without spinning up an entire hosted service.
        /// </summary>
        public static LegacyInstallDetectionResult Detect(
            string baseDir,
            string userDataDir,
            DateTime? dismissedAt)
        {
            if (dismissedAt != null)
                return new LegacyInstallDetectionResult
                {
                    ShouldNotify = false,
                    Reason = "Dismissed",
                };

            var legacyAppData = Path.Combine(baseDir, "AppData");
            if (!Directory.Exists(legacyAppData))
                return new LegacyInstallDetectionResult
                {
                    ShouldNotify = false,
                    Reason = "absent",
                };

            if (Directory.GetFileSystemEntries(legacyAppData).Length == 0)
                return new LegacyInstallDetectionResult
                {
                    ShouldNotify = false,
                    Reason = "empty",
                };

            if (string.Equals(
                    Path.TrimEndingDirectorySeparator(Path.GetFullPath(legacyAppData)),
                    Path.TrimEndingDirectorySeparator(Path.GetFullPath(userDataDir)),
                    StringComparison.OrdinalIgnoreCase))
            {
                return new LegacyInstallDetectionResult
                {
                    ShouldNotify = false,
                    Reason = "user choice",
                };
            }

            return new LegacyInstallDetectionResult
            {
                ShouldNotify = true,
                LegacyPath = Path.TrimEndingDirectorySeparator(Path.GetFullPath(legacyAppData)),
            };
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Stub: real implementation detects legacy install paths on startup
            // and calls _notifier.NotifyAsync + sets _state.PendingPath.
            await Task.CompletedTask;
        }
    }
}
