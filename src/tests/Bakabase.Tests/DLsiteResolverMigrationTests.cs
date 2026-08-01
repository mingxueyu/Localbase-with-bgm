using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Bakabase.Abstractions.Models.Db;
using Bakabase.Abstractions.Models.Domain;
using Bakabase.Abstractions.Models.Domain.Constants;
using Bakabase.Abstractions.Services;
using Bakabase.Modules.ThirdParty.ThirdParties.DLsite;
using Bakabase.TestKit.Utils;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Bakabase.Tests;

/// <summary>
/// Integration coverage for R1 — DLsite dedup must also consider DLsiteWork rows.
/// A local (pirate) copy may not claim an RJ that is already occupied by an
/// official DLsiteWork row: either bound to a resource, or downloaded with a
/// local path.
/// </summary>
[TestClass]
public class DLsiteResolverMigrationTests
{
    private IServiceProvider _sp = null!;

    [TestInitialize]
    public async Task Setup()
    {
        // Register ONLY the DLsite resolver. Resolving the full
        // IEnumerable&lt;IResourceResolver&gt; also activates the Bangumi resolver, which
        // depends on AspNetCoreOptionsManager&lt;BangumiOptions&gt; — not wired in the test
        // provider. These tests only exercise the DLsite resolver, so scope it out.
        _sp = await TestServiceBuilder.BuildServiceProvider(services =>
        {
            services.RemoveAll<IResourceResolver>();
            services.AddScoped<IResourceResolver, DLsiteResolver>();
        });
    }

    private IResourceResolver GetDlsiteResolver()
    {
        var resolver = _sp.GetRequiredService<IEnumerable<IResourceResolver>>()
            .FirstOrDefault(r => r.Source == ResourceSource.DLsite);
        resolver.Should().NotBeNull("DLsite resolver must be registered by the test service provider");
        return resolver!;
    }

    private async Task<Resource> CreateResource(string path)
    {
        var resourceService = _sp.GetRequiredService<IResourceService>();
        var added = await resourceService.AddAll(new[] { new ResourceDbModel { Path = path, IsFile = false } });
        return new Resource { Id = added[0].Id, Path = added[0].Path, IsFile = added[0].IsFile };
    }

    private static MigrationCandidate BuildCandidate(string sourceKey, Resource pirate)
        => new() { SourceKey = sourceKey, OriginalResource = pirate, Confidence = 0.8f };

    [TestMethod]
    public async Task OfficialDownloadedWork_OccupiesRj_PirateClaimSkipped()
    {
        const string rj = "RJ111111";
        var workService = _sp.GetRequiredService<IDLsiteWorkService>();
        await workService.AddOrUpdate(new DLsiteWorkDbModel
        {
            WorkId = rj,
            Title = "Official",
            IsPurchased = true,
            IsDownloaded = true,
            LocalPath = "/official/RJ111111",
            ResourceId = null
        });

        var pirate = await CreateResource("/pirate/RJ111111");
        var resolver = GetDlsiteResolver();

        await resolver.MigrateResources([BuildCandidate(rj, pirate)], CancellationToken.None);

        // No DLsite source link must have been created for the pirate copy.
        var sourceLinkService = _sp.GetRequiredService<IResourceSourceLinkService>();
        var links = await sourceLinkService.GetAll();
        links.Any(l => l.Source == ResourceSource.DLsite && l.SourceKey == rj && l.ResourceId == pirate.Id)
            .Should().BeFalse("official downloaded work occupies the RJ — pirate claim must be skipped");

        // Official work untouched.
        var work = await workService.GetByWorkId(rj);
        work.Should().NotBeNull();
        work!.ResourceId.Should().BeNull();
        work.LocalPath.Should().Be("/official/RJ111111");
    }

    [TestMethod]
    public async Task WorkBoundToAnotherResource_OccupiesRj_PirateClaimSkipped()
    {
        const string rj = "RJ222222";
        var owner = await CreateResource("/owner/RJ222222");
        var workService = _sp.GetRequiredService<IDLsiteWorkService>();
        await workService.AddOrUpdate(new DLsiteWorkDbModel
        {
            WorkId = rj,
            Title = "Bound",
            IsPurchased = true,
            IsDownloaded = false,
            LocalPath = null,
            ResourceId = owner.Id
        });

        var pirate = await CreateResource("/pirate/RJ222222");
        var resolver = GetDlsiteResolver();

        await resolver.MigrateResources([BuildCandidate(rj, pirate)], CancellationToken.None);

        var sourceLinkService = _sp.GetRequiredService<IResourceSourceLinkService>();
        var links = await sourceLinkService.GetAll();
        links.Any(l => l.Source == ResourceSource.DLsite && l.SourceKey == rj && l.ResourceId == pirate.Id)
            .Should().BeFalse("work bound to another resource occupies the RJ — pirate claim must be skipped");

        // Binding preserved on the owner resource.
        var work = await workService.GetByWorkId(rj);
        work.Should().NotBeNull();
        work!.ResourceId.Should().Be(owner.Id);
    }

    [TestMethod]
    public async Task NoWorkAndNoSourceLink_ClaimSucceeds()
    {
        const string rj = "RJ333333";
        var pirate = await CreateResource("/pirate/RJ333333");
        var resolver = GetDlsiteResolver();

        await resolver.MigrateResources([BuildCandidate(rj, pirate)], CancellationToken.None);

        // Source link created for the pirate resource.
        var sourceLinkService = _sp.GetRequiredService<IResourceSourceLinkService>();
        var links = await sourceLinkService.GetAll();
        links.Any(l => l.Source == ResourceSource.DLsite && l.SourceKey == rj && l.ResourceId == pirate.Id)
            .Should().BeTrue("no occupying DLsiteWork exists — pirate claim must succeed");

        // Claim-created work bound to the resource.
        var workService = _sp.GetRequiredService<IDLsiteWorkService>();
        var work = await workService.GetByWorkId(rj);
        work.Should().NotBeNull();
        work!.ResourceId.Should().Be(pirate.Id);
        work.IsDownloaded.Should().BeTrue();
        work.LocalPath.Should().Be("/pirate/RJ333333");
    }
}
