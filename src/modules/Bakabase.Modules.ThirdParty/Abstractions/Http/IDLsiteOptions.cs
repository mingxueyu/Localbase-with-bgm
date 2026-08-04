namespace Bakabase.Modules.ThirdParty.Abstractions.Http
{
    /// <summary>
    /// DLsite integration options. Implemented by the host app's DLsite options
    /// class so feature modules can read them without a concrete reference.
    /// </summary>
    public interface IDLsiteOptions
    {
        /// <summary>
        /// Root folder of the MTool installation (the directory containing the
        /// "Tool" folder with nw.exe). When set, DLsite playback launches the
        /// local game through MTool for on-the-fly translation; when empty,
        /// playback falls back to opening the DLsite product page.
        /// </summary>
        string? MToolPath { get; set; }
    }
}
