namespace Bakabase.Infrastructures.Components.App
{
    /// <summary>
    /// Where the effective app data directory comes from.
    /// </summary>
    public enum DataPathSource
    {
        Default = 0,
        UserConfigured = 1,
        Environment = 2
    }
}
