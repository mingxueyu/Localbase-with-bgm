using System;
using System.Threading;
using System.Threading.Tasks;

namespace Bakabase.Infrastructures.Components.Gui
{
    public interface IWebViewSession : IAsyncDisposable
    {
        Task NavigateAsync(string url);
        Task WaitForUserConfirmAsync(CancellationToken cancellationToken);
        void SetStatusText(string text);
        void OnNavigated(Func<string, Task> handler);
        Task DeleteCookieAsync(string url, string name);
        Task<string> GetCookiesAsync(string[] urls);
        Task MirrorCookiesAsync(string sourceUrl, string targetDomain, string[] cookieNames);
    }

    public class WebViewSessionOptions
    {
        public string? Title { get; set; }
        public string? ConfirmButtonText { get; set; }
        public string? CancelButtonText { get; set; }
        public string? InitialStatusText { get; set; }
        public string? InitialUrl { get; set; }
    }
}
