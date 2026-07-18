using Bakabase.Abstractions.Models.Domain.Constants;
using Bakabase.Modules.Enhancer.Abstractions;
using Bakabase.Modules.Enhancer.Abstractions.Attributes;
using Bakabase.Modules.Enhancer.Abstractions.Models.Domain.Constants;
using Bakabase.Modules.Enhancer.Components.EnhancementConverters;

namespace Bakabase.Modules.Enhancer.Components.Enhancers.Bangumi;

public enum BangumiEnhancerTarget
{
    [EnhancerTarget(StandardValueType.String, PropertyType.SingleLineText,
        [EnhancerTargetOptionsItem.AutoBindProperty])]
    Name = 1,

    [EnhancerTarget(StandardValueType.ListTag, PropertyType.Tags,
        [EnhancerTargetOptionsItem.AutoBindProperty])]
    Tags = 2,

    [EnhancerTarget(StandardValueType.String, PropertyType.MultilineText,
        [EnhancerTargetOptionsItem.AutoBindProperty],
        reservedPropertyCandidate: ReservedProperty.Introduction)]
    Introduction = 3,

    [EnhancerTarget(StandardValueType.Decimal, PropertyType.Rating,
        [EnhancerTargetOptionsItem.AutoBindProperty], false, typeof(RatingMax10),
        reservedPropertyCandidate: ReservedProperty.Rating)]
    Rating = 4,

    [EnhancerTarget(StandardValueType.ListString, PropertyType.MultipleChoice,
        [EnhancerTargetOptionsItem.AutoBindProperty], true)]
    OtherPropertiesInLeftPanel = 5,

    [EnhancerTarget(StandardValueType.ListString, PropertyType.Attachment,
        [EnhancerTargetOptionsItem.AutoBindProperty, EnhancerTargetOptionsItem.CoverSelectOrder], reservedPropertyCandidate: ReservedProperty.Cover)]
    Cover = 6,

    /// <summary>Chinese name from official API</summary>
    [EnhancerTarget(StandardValueType.String, PropertyType.SingleLineText,
        [EnhancerTargetOptionsItem.AutoBindProperty])]
    ChineseName = 7,

    /// <summary>Bangumi subject ID for stable cross-referencing</summary>
    [EnhancerTarget(StandardValueType.Decimal, PropertyType.Number,
        [EnhancerTargetOptionsItem.AutoBindProperty],
        reservedPropertyCandidate: ReservedProperty.BangumiSubjectId)]
    BangumiSubjectId = 8,

    /// <summary>Subject type (1=book, 2=anime, 3=music, 4=game, 6=real)</summary>
    [EnhancerTarget(StandardValueType.String, PropertyType.SingleChoice,
        [EnhancerTargetOptionsItem.AutoBindProperty],
        reservedPropertyCandidate: ReservedProperty.BangumiSubjectType)]
    SubjectType = 9,

    /// <summary>Total episode/volume count</summary>
    [EnhancerTarget(StandardValueType.Decimal, PropertyType.Number,
        [EnhancerTargetOptionsItem.AutoBindProperty],
        reservedPropertyCandidate: ReservedProperty.EpisodeCount)]
    TotalEpisodes = 10,

    /// <summary>Air/publish date</summary>
    [EnhancerTarget(StandardValueType.String, PropertyType.Date,
        [EnhancerTargetOptionsItem.AutoBindProperty],
        reservedPropertyCandidate: ReservedProperty.AirDate)]
    AirDate = 11,

    /// <summary>Rating rank on Bangumi</summary>
    [EnhancerTarget(StandardValueType.Decimal, PropertyType.Number,
        [EnhancerTargetOptionsItem.AutoBindProperty])]
    Rank = 12,
}