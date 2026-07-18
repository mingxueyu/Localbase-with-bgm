using System;
using System.Threading;
using System.Threading.Tasks;

namespace Bakabase.Infrastructures.Components.Gui
{
    /// <summary>
    /// A pre-cancelled <see cref="IWebViewSession"/> singleton used by headless
    /// (NullGuiAdapter) and test (TestGuiAdapter) environments where no real
    /// browser window is available.
    /// </summary>
    public sealed class CancelledWebViewSession : IWebViewSession
    {
        public static readonly CancelledWebViewSession Instance = new();

        private CancelledWebViewSession() { }

        public ValueTask DisposeAsync() => default;

        public Task NavigateAsync(string url) => Task.CompletedTask;

        public Task WaitForUserConfirmAsync(CancellationToken cancellationToken) =>
            Task.FromCanceled(cancellationToken);

        public void SetStatusText(string text) { }

        public void OnNavigated(Func<string, Task> handler) { }

        public Task DeleteCookieAsync(string url, string name) => Task.CompletedTask;

        public Task<string> GetCookiesAsync(string[] urls) => Task.FromResult(string.Empty);

        public Task MirrorCookiesAsync(string sourceUrl, string targetDomain, string[] cookieNames) =>
            Task.CompletedTask;
    }
}
