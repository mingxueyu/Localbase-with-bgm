using Bakabase.Modules.ThirdParty.ThirdParties.DLsite;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Bakabase.Modules.ThirdParty.Tests;

/// <summary>
/// Pure unit coverage for the canonical DLsite work-id patterns (R2).
/// The resolver (substring match) and DLsiteWorkService.ScanFolder (full-string
/// match) must recognize the SAME token set — this class locks down the union
/// (RJ/BJ/VJ from the legacy resolver + RJ/RE/RB/RV from the legacy ScanFolder).
/// </summary>
[TestClass]
public class DLsiteWorkIdPatternTests
{
    [DataTestMethod]
    [DataRow("RJ01248749")]
    [DataRow("rj01248749")]
    [DataRow("BJ01345678")]
    [DataRow("VJ006100")]
    [DataRow("vj006100")]
    [DataRow("RE123456")]
    [DataRow("RB123456")]
    [DataRow("RV123456")]
    [DataRow("/downloads/RJ01248749/game.exe")]
    public void Resolver_MatchesWorkIds(string input)
    {
        Assert.IsTrue(DLsiteWorkIdPatterns.Resolver.IsMatch(input),
            $"'{input}' should match the resolver pattern.");
    }

    [DataTestMethod]
    [DataRow("RJ01248749_cn")]
    [DataRow("XX12345678")]
    [DataRow("BK12345678")]
    [DataRow("RJ1234")]
    [DataRow("RJ1234567890")]
    [DataRow("EJ123456")]
    public void Resolver_DoesNotMatch(string input)
    {
        Assert.IsFalse(DLsiteWorkIdPatterns.Resolver.IsMatch(input),
            $"'{input}' should NOT match the resolver pattern.");
    }

    [DataTestMethod]
    [DataRow("RJ01248749")]
    [DataRow("RE123456")]
    [DataRow("RB123456")]
    [DataRow("RV123456")]
    [DataRow("BJ01345678")]
    [DataRow("VJ006100")]
    public void DirectoryName_MatchesWorkIds(string input)
    {
        Assert.IsTrue(DLsiteWorkIdPatterns.DirectoryName.IsMatch(input),
            $"'{input}' should match the directory-name pattern.");
    }

    [DataTestMethod]
    [DataRow("RJ01248749_cn")]
    [DataRow("RJ01248749_vol2")]
    [DataRow("XX12345678")]
    public void DirectoryName_DoesNotMatch(string input)
    {
        Assert.IsFalse(DLsiteWorkIdPatterns.DirectoryName.IsMatch(input),
            $"'{input}' should NOT match the directory-name pattern.");
    }

    [TestMethod]
    public void DirectoryName_DoesNotMatchTrailingSpace()
    {
        // Full-string match must reject any trailing whitespace.
        Assert.IsFalse(DLsiteWorkIdPatterns.DirectoryName.IsMatch("RJ01248749 "));
    }
}
