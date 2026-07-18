namespace Bakabase.Infrastructures.Components.App.Relocation
{
    public enum RelocationMode
    {
        /// <summary>
        /// Use the target directory as-is (it must already contain Bakabase data).
        /// </summary>
        UseTarget = 1,

        /// <summary>
        /// Merge the current AppData into the target, overwriting any conflicting files.
        /// </summary>
        MergeOverwrite = 2,
    }
}
