using System.Text.Json;
using Bakabase.Abstractions.Models.Domain;
using Bakabase.Abstractions.Models.Domain.Constants;
using Bakabase.Abstractions.Services;
using Bakabase.Modules.ThirdParty.Abstractions;
using Microsoft.Extensions.Logging;

namespace Bakabase.Modules.ThirdParty.ThirdParties.Bangumi;

public class BangumiMetadataProvider : IMetadataProvider
{
    private readonly IBangumiCollectionService _bangumiCollectionService;
    private readonly ILogger<BangumiMetadataProvider> _logger;

    public BangumiMetadataProvider(
        IBangumiCollectionService bangumiCollectionService,
        ILogger<BangumiMetadataProvider> logger)
    {
        _bangumiCollectionService = bangumiCollectionService;
        _logger = logger;
    }

    public DataOrigin Origin => DataOrigin.Bangumi;

    public List<SourceMetadataFieldInfo> GetPredefinedMetadataFields() =>
    [
        new(nameof(BangumiMetadataField.CollectionType), StandardValueType.String),
        new(nameof(BangumiMetadataField.Rate), StandardValueType.Decimal),
        new(nameof(BangumiMetadataField.EpStatus), StandardValueType.Decimal),
        new(nameof(BangumiMetadataField.VolStatus), StandardValueType.Decimal),
        new(nameof(BangumiMetadataField.Tags), StandardValueType.ListString),
        new(nameof(BangumiMetadataField.SubjectType), StandardValueType.String, ReservedProperty.BangumiSubjectType),
        new(nameof(BangumiMetadataField.SubjectId), StandardValueType.Decimal, ReservedProperty.BangumiSubjectId),
        new(nameof(BangumiMetadataField.Eps), StandardValueType.Decimal, ReservedProperty.EpisodeCount),
        new(nameof(BangumiMetadataField.AirDate), StandardValueType.String, ReservedProperty.AirDate),
        new(nameof(BangumiMetadataField.Rank), StandardValueType.Decimal),
        new(nameof(BangumiMetadataField.Summary), StandardValueType.String, ReservedProperty.Introduction),
    ];

    /// <summary>
    /// Fetches metadata for a Bangumi subject from the local cache.
    /// Does not make API calls — the cache is populated by SyncFromApi.
    /// </summary>
    public async Task<SourceDetailedMetadata?> FetchMetadataAsync(string sourceKey, CancellationToken ct)
    {
        if (!int.TryParse(sourceKey, out var subjectId)) return null;

        var entry = await _bangumiCollectionService.GetBySubjectId(subjectId);
        if (entry == null)
        {
            _logger.LogWarning("Bangumi subject {SubjectId} not found in cache", subjectId);
            return null;
        }

        var coverUrls = entry.CoverUrl is not null ? new List<string> { entry.CoverUrl } : null;

        return new SourceDetailedMetadata
        {
            RawJson = JsonSerializer.Serialize(entry, JsonSerializerOptions.Web),
            Name = entry.NameCn ?? entry.Name,
            CoverUrls = coverUrls,
            PredefinedFieldValues =
            {
                [nameof(BangumiMetadataField.CollectionType)] = BangumiLabelMaps.CollectionTypeLabel(entry.CollectionType),
                [nameof(BangumiMetadataField.Rate)] = entry.Rate is { } r ? (decimal)r : null,
                [nameof(BangumiMetadataField.EpStatus)] = entry.EpStatus is { } ep ? (decimal)ep : null,
                [nameof(BangumiMetadataField.VolStatus)] = entry.VolStatus is { } vol ? (decimal)vol : null,
                [nameof(BangumiMetadataField.Tags)] = entry.Tags,
                [nameof(BangumiMetadataField.SubjectType)] = BangumiLabelMaps.SubjectTypeLabelFromApi(entry.SubjectType),
                [nameof(BangumiMetadataField.SubjectId)] = (decimal)entry.SubjectId,
                [nameof(BangumiMetadataField.Eps)] = entry.Eps is { } eps ? (decimal)eps : null,
                [nameof(BangumiMetadataField.AirDate)] = entry.AirDate,
                [nameof(BangumiMetadataField.Rank)] = entry.Rank is { } rank ? (decimal)rank : null,
                [nameof(BangumiMetadataField.Summary)] = entry.Summary,
            }
        };
    }
}

/// <summary>
/// Metadata field names for Bangumi collection data.
/// These are the keys used in SourceDetailedMetadata.PredefinedFieldValues.
/// </summary>
public enum BangumiMetadataField
{
    CollectionType,
    Rate,
    EpStatus,
    VolStatus,
    Tags,
    SubjectType,
    SubjectId,
    Eps,
    AirDate,
    Rank,
    Summary,
}
