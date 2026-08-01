using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Bakabase.Abstractions.Models.Db;
using Bakabase.Abstractions.Models.Domain;
using Bakabase.Abstractions.Models.Domain.Constants;
using Bakabase.Abstractions.Services;
using Bakabase.InsideWorld.Business.Services;
using Bakabase.TestKit.Utils;
using Bootstrap.Components.Tasks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Bakabase.Tests;

/// <summary>
/// Integration coverage for R4 — a virtual-source sync entry with a null local
/// path must never overwrite an existing real resource path with null. The
/// resource is matched via its source link and must keep its stored path.
/// </summary>
[TestClass]
public class ResourceSyncServicePathGuardTests
{
    private IServiceProvider _sp = null!;

    [TestInitialize]
    public async Task Setup()
    {
        _sp = await TestServiceBuilder.BuildServiceProvider(services =>
        {
            services.RemoveAll<IResourceResolver>();
            services.AddScoped<IResourceResolver, FakeSteamResolver>();
        });
    }

    [TestMethod]
    public async Task SyncVirtualEntry_WithNullPath_DoesNotOverwriteExistingPath()
    {
        var resourceService = _sp.GetRequiredService<IResourceService>();
        var sourceLinkService = _sp.GetRequiredService<IResourceSourceLinkService>();
        var syncService = _sp.GetRequiredService<ResourceSyncService>();

        // Pre-create a resource with a real path plus a Steam source link.
        var added = await resourceService.AddAll(new[]
        {
            new ResourceDbModel { Path = "/steam/fake-app-1", IsFile = false }
        });
        var resourceId = added[0].Id;
        await sourceLinkService.Add(new ResourceSourceLink
        {
            ResourceId = resourceId,
            Source = ResourceSource.Steam,
            SourceKey = "fake-app-1"
        });

        // Act: sync Steam — the fake resolver reports the app as virtual (no local path).
        await syncService.SyncResources(
            ResourceSource.Steam,
            null,
            null,
            new PauseToken(),
            CancellationToken.None);

        // Assert: the existing real path must be preserved.
        var resource = (await resourceService.GetByKeys(new[] { resourceId })).Single();
        resource.Path.Should().Be("/steam/fake-app-1",
            "a null local path from a virtual-source match must not wipe an existing real path");
    }

    private class FakeSteamResolver : IResourceResolver
    {
        public ResourceSource Source => ResourceSource.Steam;

        public Task<List<ResolvedResource>> DiscoverResources(CancellationToken ct) =>
            Task.FromResult(new List<ResolvedResource>
            {
                new()
                {
                    Source = ResourceSource.Steam,
                    SourceKey = "fake-app-1",
                    Path = null,
                    DisplayName = "Test"
                }
            });

        public ResolverConfigurationSchema GetConfigurationSchema() => new();

        public Task<List<MigrationCandidate>> IdentifyMigrationCandidates(
            List<Resource> pathMarkResources, CancellationToken ct) => throw new NotImplementedException();

        public Task MigrateResources(List<MigrationCandidate> candidates, CancellationToken ct) =>
            throw new NotImplementedException();

        public Task<Dictionary<string, string>> GetDefaultDisplayNames(IEnumerable<string> sourceKeys) =>
            throw new NotImplementedException();
    }
}
