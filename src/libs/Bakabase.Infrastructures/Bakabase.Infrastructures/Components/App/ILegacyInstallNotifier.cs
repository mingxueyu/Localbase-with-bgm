using System.Threading;
using System.Threading.Tasks;

namespace Bakabase.Infrastructures.Components.App
{
    /// <summary>
    /// Notifies interested parties (e.g. the web frontend via SignalR) that
    /// a legacy-install AppData directory was detected. Implementations live
    /// in the host project so they can reach host-specific services like
    /// <c>IHubContext</c>.
    /// </summary>
    public interface ILegacyInstallNotifier
    {
        Task NotifyAsync(string legacyPath, CancellationToken cancellationToken);
    }
}
