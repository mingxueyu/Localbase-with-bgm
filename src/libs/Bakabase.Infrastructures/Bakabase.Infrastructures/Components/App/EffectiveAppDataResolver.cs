using System.IO;

namespace Bakabase.Infrastructures.Components.App
{
    /// <summary>
    /// Resolves the effective AppData directory by following anchor redirects.
    /// </summary>
    public static class EffectiveAppDataResolver
    {
        public const string AppOptionsFileName = "app.json";

        public sealed class Result
        {
            public string DataDir { get; init; } = null!;
        }

        public static Result Resolve(string anchorDir)
        {
            var redirect = AnchorRedirect.TryRead(anchorDir);
            var dataDir = redirect ?? anchorDir;
            return new Result { DataDir = Path.TrimEndingDirectorySeparator(Path.GetFullPath(dataDir)) };
        }
    }
}
