using System.Linq;
using System.Threading.Tasks;
using Bakabase.Abstractions.Models.Db;
using Bakabase.Abstractions.Models.Domain;
using Bakabase.Abstractions.Services;
using Bakabase.TestKit.Utils;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ReservedPropertyValue = Bakabase.Abstractions.Models.Domain.ReservedPropertyValue;

namespace Bakabase.Tests;

/// <summary>
/// Integration coverage for R3 — deleting a resource must cascade to
/// reserved-property values and DLsiteWork bindings: un-purchased (claim-created)
/// works are deleted outright; purchased works are kept but unbound.
/// </summary>
[TestClass]
public class ResourceDeleteCascadeTests
{
    private IServiceProvider _sp = null!;

    [TestInitialize]
    public async Task Setup()
    {
        _sp = await TestServiceBuilder.BuildServiceProvider();
    }

    [TestMethod]
    public async Task DeleteResource_CascadesRpvAndDlsiteWorkBindings()
    {
        var resourceService = _sp.GetRequiredService<IResourceService>();
        var rpvService = _sp.GetRequiredService<IReservedPropertyValueService>();
        var workService = _sp.GetRequiredService<IDLsiteWorkService>();

        // Create a resource.
        var added = await resourceService.AddAll(new[] { new ResourceDbModel { Path = "/test/cascade/r1", IsFile = false } });
        var resourceId = added[0].Id;

        // Reserved-property row.
        await rpvService.Add(new ReservedPropertyValue { ResourceId = resourceId, Scope = 1, Rating = 5m });

        // Claim-created DLsiteWork (not purchased) bound to the resource.
        await workService.AddOrUpdate(new DLsiteWorkDbModel
        {
            WorkId = "RJ444444",
            IsPurchased = false,
            IsDownloaded = true,
            LocalPath = "/pirate/RJ444444",
            ResourceId = resourceId
        });

        // Purchased DLsiteWork bound to the resource.
        await workService.AddOrUpdate(new DLsiteWorkDbModel
        {
            WorkId = "RJ555555",
            IsPurchased = true,
            IsDownloaded = true,
            LocalPath = "/official/RJ555555",
            ResourceId = resourceId
        });

        // Act: delete the resource without touching disk.
        await resourceService.DeleteByKeys(new[] { resourceId }, deleteFiles: false);

        // Reserved-property rows gone.
        (await rpvService.GetAll()).Should().BeEmpty("reserved-property values must cascade on resource delete");

        // Claim-created work deleted.
        (await workService.GetByWorkId("RJ444444")).Should().BeNull("un-purchased DLsiteWork must be deleted");

        // Purchased work kept, but unbound.
        var purchased = await workService.GetByWorkId("RJ555555");
        purchased.Should().NotBeNull("purchased DLsiteWork must survive resource delete");
        purchased!.ResourceId.Should().BeNull("purchased DLsiteWork must be unbound, not deleted");
    }
}
