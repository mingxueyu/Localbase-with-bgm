using Bakabase.Abstractions.Models.Domain;
using Bakabase.Abstractions.Models.Domain.Constants;
using Bakabase.Abstractions.Services;
using Microsoft.Extensions.Logging;

namespace Bakabase.Modules.ThirdParty.ThirdParties.Bangumi;

/// <summary>
/// Discovers Bangumi collection entries as resources.
/// Reads from the cached collection data populated by IBangumiCollectionService.
/// </summary>
public class BangumiResolver : IResourceResolver
{
    private readonly IBangumiCollectionService _bangumiCollectionService;
    private readonly ILogger<BangumiResolver> _logger;

    public BangumiResolver(
        IBangumiCollectionService bangumiCollectionService,
        ILogger<BangumiResolver> logger)
    {
        _bangumiCollectionService = bangumiCollectionService;
        _logger = logger;
    }

    public ResourceSource Source => ResourceSource.Bangumi;

    /// <summary>
    /// Discovers resources from cached Bangumi collection data.
    /// </summary>
    public async Task<List<ResolvedResource>> DiscoverResources(CancellationToken ct)
    {
        var collections = await _bangumiCollectionService.GetAll();
        var resources = new List<ResolvedResource>();

        foreach (var entry in collections)
        {
            ct.ThrowIfCancellationRequested();

            var coverUrls = entry.CoverUrl is not null ? new List<string> { entry.CoverUrl } : null;

            resources.Add(new ResolvedResource
            {
                SourceKey = entry.SubjectId.ToString(),
                DisplayName = entry.NameCn ?? entry.Name ?? $"Bangumi {entry.SubjectId}",
                Path = null,
                Source = ResourceSource.Bangumi,
                CoverUrls = coverUrls
            });
        }

        _logger.LogInformation("Bangumi resolver discovered {Count} resources", resources.Count);

        return resources;
    }

    public ResolverConfigurationSchema GetConfigurationSchema()
    {
        return new ResolverConfigurationSchema
        {
            Fields = []
        };
    }

    public Task<List<MigrationCandidate>> IdentifyMigrationCandidates(
        List<Resource> fileSystemResources, CancellationToken ct)
    {
        return Task.FromResult(new List<MigrationCandidate>());
    }

    public Task MigrateResources(List<MigrationCandidate> candidates, CancellationToken ct)
    {
        _logger.LogInformation("Bangumi migration is a no-op (resources are API-discovered)");
        return Task.CompletedTask;
    }

    public async Task<Dictionary<string, string>> GetDefaultDisplayNames(IEnumerable<string> sourceKeys)
    {
        var result = new Dictionary<string, string>();
        var subjectIds = sourceKeys
            .Where(k => int.TryParse(k, out _))
            .Select(k => int.Parse(k))
            .ToList();

        if (subjectIds.Count == 0) return result;

        var entries = await _bangumiCollectionService.GetBySubjectIds(subjectIds);
        foreach (var entry in entries)
        {
            var name = entry.NameCn ?? entry.Name ?? $"Bangumi {entry.SubjectId}";
            result[entry.SubjectId.ToString()] = name;
        }

        return result;
    }
}
