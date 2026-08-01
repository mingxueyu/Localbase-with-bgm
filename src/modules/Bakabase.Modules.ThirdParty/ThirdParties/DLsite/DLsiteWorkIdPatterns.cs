using System.Text.RegularExpressions;

namespace Bakabase.Modules.ThirdParty.ThirdParties.DLsite;

/// <summary>
/// Canonical DLsite work-id patterns. The resolver (substring match on file/path
/// names) and DLsiteWorkService.ScanFolder (full-string match on directory names)
/// MUST recognize the SAME work-id token set so claims and scans stay consistent.
/// The set is the union of the two legacy sets: RJ/BJ/VJ (legacy resolver) +
/// RJ/RE/RB/RV (legacy ScanFolder). E-first codes (EJ...) are intentionally NOT
/// included — neither legacy site matched them.
/// </summary>
public static class DLsiteWorkIdPatterns
{
    private const string Core = @"(?:[Rr][JjEeBbVv]|[BbVv][Jj])";
    private const string Digits = @"\d{6,8}";

    /// <summary>Substring-with-word-boundary — matches work IDs inside file/path names (resolver).</summary>
    public static readonly Regex Resolver =
        new(@"\b" + Core + Digits + @"\b", RegexOptions.Compiled);

    /// <summary>Full-string — matches a directory name that is exactly a work ID (ScanFolder).</summary>
    public static readonly Regex DirectoryName =
        new("^" + Core + Digits + "$", RegexOptions.Compiled);
}
