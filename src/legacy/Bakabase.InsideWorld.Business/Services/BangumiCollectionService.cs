using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Bakabase.Abstractions.Models.Db;
using Bakabase.Abstractions.Models.Domain;
using Bakabase.Abstractions.Models.Domain.Constants;
using Bakabase.Abstractions.Services;
using Bakabase.Modules.ThirdParty.ThirdParties.Bangumi;
using Bakabase.Modules.ThirdParty.ThirdParties.Bangumi.Models.Api;
using Bootstrap.Components.Configuration;
using Bootstrap.Components.Orm;
using Microsoft.Extensions.Logging;

namespace Bakabase.InsideWorld.Business.Services;

public class BangumiCollectionService(
    FullMemoryCacheResourceService<BakabaseDbContext, BangumiCollectionDbModel, int> orm,
    BangumiApiClient apiClient,
    BangumiOAuthService oauthService,
    AspNetCoreOptionsManager<BangumiOptions> bangumiOptions,
    ILogger<BangumiCollectionService> logger,
    IReservedPropertyValueService reservedPropertyValueService,
    IResourceSourceLinkService sourceLinkService,
    ISourceMetadataSyncService metadataSyncService)
    : IBangumiCollectionService
{
    public async Task<List<BangumiCollectionDbModel>> GetAll()
    {
        return await orm.GetAll();
    }

    public async Task<BangumiCollectionDbModel?> GetBySubjectId(int subjectId)
    {
        return await orm.GetFirstOrDefault(x => x.SubjectId == subjectId);
    }

    public async Task<List<BangumiCollectionDbModel>> GetBySubjectIds(IEnumerable<int> subjectIds)
    {
        var ids = subjectIds.ToHashSet();
        return await orm.GetAll(x => ids.Contains(x.SubjectId));
    }

    public async Task SyncFromApi(Func<int, int, Task>? onProgress = null, CancellationToken ct = default)
    {
        var options = bangumiOptions.Value;
        var status = oauthService.GetStatus();

        if (!status.IsAuthenticated)
        {
            if (status.HasRefreshToken && status.IsExpired)
            {
                logger.LogInformation("Bangumi access token expired, attempting refresh");
                var refreshResult = await oauthService.RefreshTokenAsync(ct);
                if (!refreshResult.IsSuccess)
                {
                    logger.LogWarning("Bangumi token refresh failed: {Error}", refreshResult.ErrorMessage);
                    return;
                }
                logger.LogInformation("Bangumi token refreshed successfully");
            }
            else
            {
                logger.LogWarning("Bangumi not authenticated, skipping collection sync");
                return;
            }
        }

        // bgm.tv v0 rejects "-" as the username on /v0/users/{username}/collections
        // (404), so resolve the authenticated user's real username first.
        var me = await apiClient.GetMe(ct);
        if (string.IsNullOrEmpty(me?.Username))
        {
            logger.LogWarning("Failed to resolve Bangumi username, skipping collection sync");
            return;
        }
        var username = me.Username;

        var subjectTypes = options.SyncSubjectTypes;
        var typesToSync = (subjectTypes is { Count: > 0 }
            ? subjectTypes
            : [1, 2, 3, 4, 6]).ToList();

        var interval = options.RequestInterval > 0 ? options.RequestInterval : 1000;
        var allCollections = new List<(CollectionDto Collection, SubjectSmallDto? Subject)>();
        var totalFetched = 0;

        foreach (var subjectType in typesToSync)
        {
            ct.ThrowIfCancellationRequested();
            var offset = 0;
            var limit = 50;

            while (true)
            {
                ct.ThrowIfCancellationRequested();
                var page = await apiClient.GetUserCollections(username, subjectType, null, limit, offset, ct);
                if (page?.Data == null || page.Data.Count == 0) break;

                foreach (var col in page.Data)
                {
                    allCollections.Add((col, col.Subject));
                }

                totalFetched += page.Data.Count;
                offset += limit;

                if (onProgress != null)
                {
                    await onProgress(totalFetched, 0);
                }

                if (page.Data.Count < limit) break;

                await Task.Delay(interval, ct);
            }
        }

        if (allCollections.Count == 0)
        {
            logger.LogInformation("No Bangumi collections found");
            return;
        }

        // Upsert to cache DB
        var existingCache = (await orm.GetAll()).ToDictionary(x => x.SubjectId);
        var toAdd = new List<BangumiCollectionDbModel>();
        var toUpdate = new List<BangumiCollectionDbModel>();
        var changedSubjectIds = new List<int>();
        var now = DateTime.Now;

        foreach (var (col, subject) in allCollections)
        {
            ct.ThrowIfCancellationRequested();
            var dbModel = ToDbModel(col, subject);

            if (existingCache.TryGetValue(col.SubjectId, out var existing))
            {
                if (HasChanged(existing, dbModel))
                {
                    // Preserve CreatedAt and ResourceId
                    dbModel.Id = existing.Id;
                    dbModel.CreatedAt = existing.CreatedAt;
                    dbModel.ResourceId = existing.ResourceId;
                    dbModel.EpisodeStatusesJson ??= existing.EpisodeStatusesJson;
                    dbModel.UpdatedAt = now;
                    toUpdate.Add(dbModel);
                    changedSubjectIds.Add(col.SubjectId);
                }
            }
            else
            {
                dbModel.CreatedAt = now;
                dbModel.UpdatedAt = now;
                toAdd.Add(dbModel);
                changedSubjectIds.Add(col.SubjectId);
            }
        }

        if (toUpdate.Count > 0)
        {
            await orm.UpdateRange(toUpdate);
        }

        if (toAdd.Count > 0)
        {
            await orm.AddRange(toAdd);
        }

        logger.LogInformation("Bangumi sync: {Total} collections ({Added} added, {Updated} updated)",
            allCollections.Count, toAdd.Count, toUpdate.Count);

        // Fetch episode collection status for new/changed entries
        foreach (var subjectId in changedSubjectIds)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                var epStatus = await apiClient.GetEpisodeCollectionStatus(subjectId, ct: ct);
                if (epStatus?.Data is { Count: > 0 })
                {
                    var cache = existingCache.GetValueOrDefault(subjectId)
                                ?? await orm.GetFirstOrDefault(x => x.SubjectId == subjectId);
                    if (cache != null)
                    {
                        cache.EpisodeStatusesJson = JsonSerializer.Serialize(epStatus.Data);
                        cache.UpdatedAt = DateTime.Now;
                        await orm.Update(cache);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to fetch episode status for subject {SubjectId}", subjectId);
            }

            await Task.Delay(interval, ct);
        }

        // Claiming pass (P8): match cached collections to local resources by BangumiSubjectId
        await ClaimResources(ct);

        if (onProgress != null)
        {
            await onProgress(allCollections.Count, allCollections.Count);
        }
    }

    /// <summary>
    /// Claim local resources by matching ReservedProperty.BangumiSubjectId to cached collections
    /// that don't already have a (Bangumi, subjectId) source link.
    /// Only creates a link when exactly one resource matches (ambiguous = skip + log).
    /// </summary>
    private async Task ClaimResources(CancellationToken ct)
    {
        var allCache = await orm.GetAll();
        var allLinks = await sourceLinkService.GetAll();
        var bangumiLinks = allLinks
            .Where(l => l.Source == ResourceSource.Bangumi)
            .ToLookup(l => l.SourceKey);

        foreach (var entry in allCache)
        {
            ct.ThrowIfCancellationRequested();
            var sourceKey = entry.SubjectId.ToString();

            // Skip if already linked
            if (bangumiLinks.Contains(sourceKey)) continue;

            // Find resources with matching BangumiSubjectId
            var matchingRpvs = await reservedPropertyValueService.GetAll(
                v => v.BangumiSubjectId == entry.SubjectId);

            if (matchingRpvs.Count == 0) continue;

            if (matchingRpvs.Count > 1)
            {
                logger.LogWarning(
                    "Ambiguous Bangumi claim: {Count} resources have BangumiSubjectId={SubjectId}, skipping",
                    matchingRpvs.Count, entry.SubjectId);
                continue;
            }

            var rpv = matchingRpvs[0];
            var link = new ResourceSourceLink
            {
                ResourceId = rpv.ResourceId,
                Source = ResourceSource.Bangumi,
                SourceKey = sourceKey,
                CoverUrls = entry.CoverUrl is not null ? [entry.CoverUrl] : null
            };
            await sourceLinkService.Add(link);

            // Mark metadata as needing refresh for changed entries
            entry.ResourceId = rpv.ResourceId;
            entry.UpdatedAt = DateTime.Now;
            await orm.Update(entry);

            logger.LogInformation("Claimed Bangumi subject {SubjectId} → resource {ResourceId}",
                entry.SubjectId, rpv.ResourceId);
        }
    }

    public async Task PushCollection(int resourceId, CancellationToken ct = default)
    {
        var links = await sourceLinkService.GetByResourceId(resourceId);
        var bangumiLink = links.FirstOrDefault(l => l.Source == ResourceSource.Bangumi);
        if (bangumiLink == null)
        {
            logger.LogWarning("No Bangumi source link for resource {ResourceId}, cannot push collection", resourceId);
            return;
        }

        if (!int.TryParse(bangumiLink.SourceKey, out var subjectId))
        {
            logger.LogWarning("Invalid Bangumi source key '{Key}' for resource {ResourceId}", bangumiLink.SourceKey, resourceId);
            return;
        }

        // Look up Rating from ReservedPropertyValues (Manual scope only)
        // RatingProperty.DefaultMaxValue = 5, convert to Bangumi 0-10 scale
        int? bangumiRate = null;
        var ratingRpv = await reservedPropertyValueService.GetFirst(
            v => v.ResourceId == resourceId && v.Scope == (int)PropertyValueScope.Manual);
        if (ratingRpv?.Rating is { } decRating)
        {
            bangumiRate = (int)Math.Clamp(Math.Round(decRating / 5m * 10m), 0, 10);
        }

        // Determine if update (cache exists) or create
        var existing = await orm.GetFirstOrDefault(x => x.SubjectId == subjectId);
        var collectionType = existing?.CollectionType ?? 3; // default to Doing
        var isUpdate = existing != null;

        var payload = new CollectionPayload
        {
            Type = collectionType,
            Rate = bangumiRate
        };

        await apiClient.SetCollection(subjectId, payload, isUpdate, ct);
        logger.LogInformation("Pushed collection for subject {SubjectId} (resource {ResourceId}), rate={Rate}, isUpdate={IsUpdate}",
            subjectId, resourceId, bangumiRate, isUpdate);
    }

    public async Task PushEpisodeProgress(int resourceId, List<int> episodeIds, string type, CancellationToken ct = default)
    {
        var links = await sourceLinkService.GetByResourceId(resourceId);
        var bangumiLink = links.FirstOrDefault(l => l.Source == ResourceSource.Bangumi);
        if (bangumiLink == null)
        {
            logger.LogWarning("No Bangumi source link for resource {ResourceId}, cannot push episode progress", resourceId);
            return;
        }

        if (!int.TryParse(bangumiLink.SourceKey, out var subjectId))
        {
            logger.LogWarning("Invalid Bangumi source key '{Key}' for resource {ResourceId}", bangumiLink.SourceKey, resourceId);
            return;
        }

        var epType = type.ToLowerInvariant() switch
        {
            "watched" => EpisodeCollectionType.Watched,
            "wish" => EpisodeCollectionType.Wish,
            "dropped" => EpisodeCollectionType.Dropped,
            _ => EpisodeCollectionType.Watched
        };

        await apiClient.SetEpisodeProgress(subjectId, episodeIds.ToArray(), epType, ct);
        logger.LogInformation("Pushed episode progress for subject {SubjectId}: {Count} episodes as {Type}",
            subjectId, episodeIds.Count, epType);
    }

    private static BangumiCollectionDbModel ToDbModel(CollectionDto col, SubjectSmallDto? subject)
    {
        return new BangumiCollectionDbModel
        {
            SubjectId = col.SubjectId,
            SubjectType = subject?.SubjectType ?? 0,
            CollectionType = col.CollectionType,
            Rate = col.Rate > 0 ? col.Rate : null,
            Comment = col.Comment,
            Tags = col.Tags is { Count: > 0 } ? JsonSerializer.Serialize(col.Tags) : null,
            EpStatus = col.EpStatus,
            VolStatus = col.VolStatus,
            CollectionUpdatedAt = col.UpdatedAt,
            Name = subject?.Name ?? col.Subject?.Name,
            NameCn = subject?.NameCn ?? col.Subject?.NameCn,
            Summary = null, // Summary not in collection list response
            Eps = subject?.Eps,
            AirDate = subject?.AirDate,
            CoverUrl = subject?.Images?.Large,
            Nsfw = false // not in collection list response
        };
    }

    private static bool HasChanged(BangumiCollectionDbModel existing, BangumiCollectionDbModel incoming)
    {
        return existing.CollectionType != incoming.CollectionType
               || existing.Rate != incoming.Rate
               || existing.Comment != incoming.Comment
               || existing.Tags != incoming.Tags
               || existing.EpStatus != incoming.EpStatus
               || existing.VolStatus != incoming.VolStatus
               || existing.CollectionUpdatedAt != incoming.CollectionUpdatedAt
               || existing.Name != incoming.Name
               || existing.NameCn != incoming.NameCn
               || existing.Eps != incoming.Eps
               || existing.AirDate != incoming.AirDate
               || existing.CoverUrl != incoming.CoverUrl
               || existing.Nsfw != incoming.Nsfw;
    }
}
