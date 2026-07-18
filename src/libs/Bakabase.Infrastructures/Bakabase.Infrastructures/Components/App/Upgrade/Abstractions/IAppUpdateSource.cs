namespace Bakabase.Infrastructures.Components.App.Upgrade.Abstractions
{
    /// <summary>
    /// Resolves the base URL for the application update feed.
    /// Implementations supply a deployment-specific feed URL (e.g. a CDN
    /// base or an env-var override).
    /// </summary>
    public interface IAppUpdateSource
    {
        string GetBaseUrl();
    }
}
