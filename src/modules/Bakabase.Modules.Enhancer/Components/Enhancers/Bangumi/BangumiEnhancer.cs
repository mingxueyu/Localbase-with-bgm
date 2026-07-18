using Bakabase.Abstractions.Components.FileSystem;
using Bakabase.Abstractions.Models.Domain;
using Bakabase.Abstractions.Services;
using Bakabase.Modules.Enhancer.Abstractions.Components;
using Bakabase.Modules.Enhancer.Abstractions.Models.Domain;
using Bakabase.Modules.Enhancer.Extensions;
using Bakabase.Modules.Enhancer.Models.Domain.Constants;
using Bakabase.Modules.Property.Components;
using Bakabase.Modules.StandardValue.Abstractions.Components;
using Bakabase.Modules.StandardValue.Abstractions.Services;
using Bakabase.Modules.ThirdParty.ThirdParties.Bangumi;
using Bakabase.Modules.ThirdParty.ThirdParties.Bangumi.Models;
using Bootstrap.Extensions;
using Microsoft.Extensions.Logging;

namespace Bakabase.Modules.Enhancer.Components.Enhancers.Bangumi;

public class BangumiEnhancer(
    ILoggerFactory loggerFactory,
    BangumiClient client,
    BangumiApiClient apiClient,
    BangumiOAuthService oauthService,
    IFileManager fileManager,
    IStandardValueService standardValueService,
    ISpecialTextService specialTextService,
    IServiceProvider serviceProvider)
    : AbstractKeywordEnhancer<BangumiEnhancerTarget, BangumiEnhancerContext, IBangumiEnhancerOptions>(loggerFactory, fileManager,
        standardValueService, specialTextService, serviceProvider)
{
    private static string? GetCategoryString(BangumiSubjectType? type) => type switch
    {
        BangumiSubjectType.All => null,
        BangumiSubjectType.Anime => "anime",
        BangumiSubjectType.Book => "book",
        BangumiSubjectType.Music => "music",
        BangumiSubjectType.Game => "game",
        BangumiSubjectType.Real => "real",
        _ => null
    };

    private static BangumiSubjectType? ToBangumiSubjectType(int? v) => v switch
    {
        1 => BangumiSubjectType.Book,
        2 => BangumiSubjectType.Anime,
        3 => BangumiSubjectType.Music,
        4 => BangumiSubjectType.Game,
        6 => BangumiSubjectType.Real,
        _ => null
    };

    protected override async Task<BangumiEnhancerContext?> BuildContextInternal(string keyword, Resource resource,
        IBangumiEnhancerOptions options, EnhancementLogCollector logCollector, CancellationToken ct)
    {
        var authStatus = oauthService.GetStatus();
        var priorityType = options.BangumiPrioritySubjectType.HasValue
            ? (BangumiSubjectType)options.BangumiPrioritySubjectType.Value
            : (BangumiSubjectType?)null;

        BangumiDetail? detail = null;

        // Phase 1: Try the official API if authenticated
        if (authStatus.IsAuthenticated)
        {
            try
            {
                var subjectTypes = priorityType.HasValue
                    ? [(int)priorityType.Value]
                    : new List<int> { 2, 1, 4, 3, 6 }; // anime, book, game, music, real

                logCollector.LogInfo(EnhancementLogEvent.HttpRequest,
                    "Searching Bangumi via official API",
                    new { Keyword = keyword, Types = subjectTypes });

                var searchResult = await apiClient.SearchSubjects(keyword, subjectTypes, limit: 5, ct: ct);
                var firstResult = searchResult?.Data?.FirstOrDefault();

                if (firstResult != null)
                {
                    logCollector.LogInfo(EnhancementLogEvent.HttpResponse,
                        $"Found via API: {firstResult.Name} (id={firstResult.Id})",
                        new { firstResult.Id, firstResult.Name, firstResult.SubjectType });

                    // Get full subject details
                    var subject = await apiClient.GetSubject(firstResult.Id, ct);
                    if (subject != null)
                    {
                        // Convert API DTO to BangumiDetail (compatible with existing context)
                        detail = new BangumiDetail
                        {
                            Name = subject.Name,
                            Introduction = subject.Summary,
                            Rating = (decimal?)subject.Rating?.Score,
                            Tags = subject.Tags?.Select(t => new StandardValue.Models.Domain.TagValue(null, t.Name)).ToList(),
                            OtherPropertiesInLeftPanel = BuildInfoBox(subject.InfoBox)
                        };

                        // Format cover URL
                        if (subject.Images?.Large != null)
                        {
                            detail.CoverUrl = subject.Images.Large;
                        }

                        // Populate new API-specific fields for the context
                        detail.BangumiSubjectId = subject.Id;
                        detail.SubjectType = subject.SubjectType;
                        detail.ChineseName = subject.NameCn;
                        detail.TotalEpisodes = subject.Eps;
                        detail.AirDate = subject.AirDate;
                        detail.Rank = subject.Rating?.Rank;

                        if (subject.Collection != null)
                        {
                            detail.CollectionStats = new Dictionary<string, int>
                            {
                                ["wish"] = subject.Collection.Wish,
                                ["collect"] = subject.Collection.Collect,
                                ["doing"] = subject.Collection.Doing,
                                ["on_hold"] = subject.Collection.OnHold,
                                ["dropped"] = subject.Collection.Dropped
                            };
                        }

                        detail.Nsfw = subject.Nsfw;

                        logCollector.LogInfo(EnhancementLogEvent.HttpResponse,
                            $"Full subject data retrieved via API: {subject.Name}",
                            new { subject.Id, subject.Name, subject.NameCn, subject.Eps });
                    }
                }
                else
                {
                    logCollector.LogInfo(EnhancementLogEvent.HttpResponse,
                        "No results from API search, falling back to HTML scraping",
                        new { Keyword = keyword });
                }
            }
            catch (Exception ex)
            {
                logCollector.LogInfo(EnhancementLogEvent.HttpResponse,
                    $"API search failed: {ex.Message}, falling back to HTML scraping",
                    new { Keyword = keyword, Error = ex.Message });
            }
        }

        // Phase 2: Fall back to HTML scraping if API didn't return results
        if (detail == null)
        {
            var priorityCategory = GetCategoryString(priorityType);

            // If a priority category is set, try searching with it first
            if (!string.IsNullOrEmpty(priorityCategory))
            {
                var prioritySearchUrl = BangumiUrlBuilder.Search(keyword, priorityCategory).ToString();
                logCollector.LogInfo(EnhancementLogEvent.HttpRequest,
                    $"Searching Bangumi with priority category (HTML scrape)",
                    new { Url = prioritySearchUrl, Keyword = keyword, Category = priorityCategory });

                detail = await client.SearchAndParseFirst(keyword, priorityCategory);

                if (detail != null)
                {
                    logCollector.LogInfo(EnhancementLogEvent.HttpResponse,
                        $"Found Bangumi entry with priority category: {detail.Name}",
                        new { Found = true, Name = detail.Name, Category = priorityCategory });
                }
            }

            if (detail == null)
            {
                var searchUrl = BangumiUrlBuilder.Search(keyword).ToString();
                logCollector.LogInfo(EnhancementLogEvent.HttpRequest,
                    "Searching Bangumi (all categories, HTML scrape)",
                    new { Url = searchUrl, Keyword = keyword });

                detail = await client.SearchAndParseFirst(keyword);

                logCollector.LogInfo(EnhancementLogEvent.HttpResponse,
                    detail != null ? $"Found Bangumi entry: {detail.Name}" : "No Bangumi entry found",
                    new { Found = detail != null, Name = detail?.Name });
            }
        }

        if (detail != null)
        {
            var ctx = new BangumiEnhancerContext
            {
                Name = detail.Name,
                Introduction = detail.Introduction,
                OtherPropertiesInLeftPanel = detail.OtherPropertiesInLeftPanel,
                Rating = detail.Rating,
                Tags = detail.Tags,
                ChineseName = detail.ChineseName,
                BangumiSubjectId = detail.BangumiSubjectId,
                SubjectType = detail.SubjectType,
                TotalEpisodes = detail.TotalEpisodes,
                AirDate = detail.AirDate,
                Rank = detail.Rank,
                CollectionStats = detail.CollectionStats,
                Nsfw = detail.Nsfw
            };

            if (!string.IsNullOrEmpty(detail.CoverUrl))
            {
                logCollector.LogInfo(EnhancementLogEvent.HttpRequest,
                    "Downloading cover image",
                    new { Url = detail.CoverUrl });

                var imageData = await client.HttpClient.GetByteArrayAsync(detail.CoverUrl, ct);

                logCollector.LogInfo(EnhancementLogEvent.HttpResponse,
                    $"Cover image downloaded ({imageData.Length} bytes)",
                    new { Url = detail.CoverUrl, Size = imageData.Length });

                var queryIdx = detail.CoverUrl.IndexOf('?');
                var coverUrl = queryIdx == -1 ? detail.CoverUrl : detail.CoverUrl[..queryIdx];
                ctx.CoverPath = await SaveFile(resource, $"cover{Path.GetExtension(coverUrl)}", imageData);
                logCollector.LogInfo(EnhancementLogEvent.FileSaved,
                    $"Cover saved: {ctx.CoverPath}",
                    new { CoverPath = ctx.CoverPath });
            }

            return ctx;
        }

        return null;
    }

    /// <summary>
    /// Build an info box dictionary from API's structured infobox list.
    /// </summary>
    private static Dictionary<string, List<string>>? BuildInfoBox(
        List<global::Bakabase.Modules.ThirdParty.ThirdParties.Bangumi.Models.Api.SubjectInfoBoxItemDto>? infobox)
    {
        if (infobox == null || infobox.Count == 0) return null;

        var result = new Dictionary<string, List<string>>();
        foreach (var item in infobox)
        {
            if (string.IsNullOrEmpty(item.Key)) continue;

            var values = new List<string>();
            if (item.Value is System.Text.Json.JsonElement je)
            {
                if (je.ValueKind == System.Text.Json.JsonValueKind.Array)
                {
                    foreach (var elem in je.EnumerateArray())
                    {
                        var str = elem.GetString();
                        if (!string.IsNullOrWhiteSpace(str)) values.Add(str);
                    }
                }
                else
                {
                    var str = je.GetString();
                    if (!string.IsNullOrWhiteSpace(str)) values.Add(str);
                }
            }
            else if (item.Value != null)
            {
                values.Add(item.Value.ToString()!);
            }

            if (values.Count > 0)
                result[item.Key] = values;
        }

        return result.Count > 0 ? result : null;
    }

    protected override EnhancerId TypedId => EnhancerId.Bangumi;

    protected override async Task<List<EnhancementTargetValue<BangumiEnhancerTarget>>> ConvertContextByTargets(
        BangumiEnhancerContext context, IBangumiEnhancerOptions options, EnhancementLogCollector logCollector, CancellationToken ct)
    {
        var enhancements = new List<EnhancementTargetValue<BangumiEnhancerTarget>>();
        foreach (var target in SpecificEnumUtils<BangumiEnhancerTarget>.Values)
        {
            switch (target)
            {
                case BangumiEnhancerTarget.Name:
                case BangumiEnhancerTarget.Tags:
                case BangumiEnhancerTarget.Introduction:
                case BangumiEnhancerTarget.Rating:
                case BangumiEnhancerTarget.Cover:
                {
                    IStandardValueBuilder valueBuilder = target switch
                    {
                        BangumiEnhancerTarget.Name => new StringValueBuilder(context.Name),
                        BangumiEnhancerTarget.Rating => new DecimalValueBuilder(context.Rating),
                        BangumiEnhancerTarget.Tags => new ListTagValueBuilder(context.Tags),
                        BangumiEnhancerTarget.Introduction => new StringValueBuilder(context.Introduction),
                        BangumiEnhancerTarget.OtherPropertiesInLeftPanel or BangumiEnhancerTarget.ChineseName
                            or BangumiEnhancerTarget.BangumiSubjectId or BangumiEnhancerTarget.SubjectType
                            or BangumiEnhancerTarget.TotalEpisodes or BangumiEnhancerTarget.AirDate
                            or BangumiEnhancerTarget.Rank => throw new ArgumentOutOfRangeException(),
                        BangumiEnhancerTarget.Cover => new ListStringValueBuilder(
                            string.IsNullOrEmpty(context.CoverPath)
                                ? null
                                : [context.CoverPath]),
                        _ => throw new ArgumentOutOfRangeException()
                    };

                    if (valueBuilder.Value != null)
                    {
                        enhancements.Add(new EnhancementTargetValue<BangumiEnhancerTarget>(target, null, valueBuilder));
                    }

                    break;
                }
                case BangumiEnhancerTarget.ChineseName:
                {
                    if (!string.IsNullOrEmpty(context.ChineseName))
                        enhancements.Add(new EnhancementTargetValue<BangumiEnhancerTarget>(BangumiEnhancerTarget.ChineseName,
                            null, new StringValueBuilder(context.ChineseName)));
                    break;
                }
                case BangumiEnhancerTarget.BangumiSubjectId:
                {
                    if (context.BangumiSubjectId.HasValue)
                        enhancements.Add(new EnhancementTargetValue<BangumiEnhancerTarget>(BangumiEnhancerTarget.BangumiSubjectId,
                            null, new DecimalValueBuilder(context.BangumiSubjectId.Value)));
                    break;
                }
                case BangumiEnhancerTarget.SubjectType:
                {
                    if (context.SubjectType.HasValue)
                    {
                        var label = BangumiLabelMaps.SubjectTypeLabelFromApi(context.SubjectType.Value);
                        if (label != null)
                            enhancements.Add(new EnhancementTargetValue<BangumiEnhancerTarget>(BangumiEnhancerTarget.SubjectType,
                                null, new StringValueBuilder(label)));
                    }
                    break;
                }
                case BangumiEnhancerTarget.TotalEpisodes:
                {
                    if (context.TotalEpisodes.HasValue)
                        enhancements.Add(new EnhancementTargetValue<BangumiEnhancerTarget>(BangumiEnhancerTarget.TotalEpisodes,
                            null, new DecimalValueBuilder(context.TotalEpisodes.Value)));
                    break;
                }
                case BangumiEnhancerTarget.AirDate:
                {
                    if (!string.IsNullOrEmpty(context.AirDate))
                        enhancements.Add(new EnhancementTargetValue<BangumiEnhancerTarget>(BangumiEnhancerTarget.AirDate,
                            null, new StringValueBuilder(context.AirDate)));
                    break;
                }
                case BangumiEnhancerTarget.Rank:
                {
                    if (context.Rank.HasValue)
                        enhancements.Add(new EnhancementTargetValue<BangumiEnhancerTarget>(BangumiEnhancerTarget.Rank,
                            null, new DecimalValueBuilder(context.Rank.Value)));
                    break;
                }
                case BangumiEnhancerTarget.OtherPropertiesInLeftPanel:
                {
                    if (context.OtherPropertiesInLeftPanel != null)
                    {
                        foreach (var (key, values) in context.OtherPropertiesInLeftPanel)
                        {
                            enhancements.Add(new EnhancementTargetValue<BangumiEnhancerTarget>(
                                BangumiEnhancerTarget.OtherPropertiesInLeftPanel, key,
                                new ListStringValueBuilder(values)));
                        }
                    }

                    break;
                }
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        return enhancements;
    }
}
