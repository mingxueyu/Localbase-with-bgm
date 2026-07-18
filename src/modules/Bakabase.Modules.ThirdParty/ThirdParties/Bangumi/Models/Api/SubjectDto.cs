using System.Text.Json.Serialization;

namespace Bakabase.Modules.ThirdParty.ThirdParties.Bangumi.Models.Api;

/// <summary>
/// DTO for Bangumi API v0 Subject (条目) responses.
/// Maps to the official https://api.bgm.tv/v0/subjects/{id} JSON schema.
/// </summary>
public class SubjectDto
{
    public int Id { get; set; }

    /// <summary>Subject type: 1=book, 2=anime, 3=music, 4=game, 6=real</summary>
    [JsonPropertyName("type")]
    public int SubjectType { get; set; }

    /// <summary>Primary name (usually Japanese)</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Chinese name</summary>
    [JsonPropertyName("name_cn")]
    public string NameCn { get; set; } = string.Empty;

    /// <summary>Summary/description</summary>
    public string Summary { get; set; } = string.Empty;

    /// <summary>Total episode count (0 for non-anime)</summary>
    [JsonPropertyName("eps")]
    public int Eps { get; set; }

    /// <summary>Air/publish date, e.g. "2024-01"</summary>
    [JsonPropertyName("air_date")]
    public string? AirDate { get; set; }

    /// <summary>air_weekday for ongoing series</summary>
    [JsonPropertyName("air_weekday")]
    public int? AirWeekday { get; set; }

    /// <summary>Cover images</summary>
    public SubjectImageDto? Images { get; set; }

    /// <summary>Rating info</summary>
    public SubjectRatingDto? Rating { get; set; }

    /// <summary>Tags/popular tags</summary>
    public List<SubjectTagDto>? Tags { get; set; }

    /// <summary>Collection statistics</summary>
    public SubjectCollectionDto? Collection { get; set; }

    /// <summary>NSFW flag</summary>
    public bool Nsfw { get; set; }

    /// <summary>Staff info box values (keyed by type name like "原作", "导演")</summary>
    [JsonPropertyName("infobox")]
    public List<SubjectInfoBoxItemDto>? InfoBox { get; set; }
}

public class SubjectImageDto
{
    public string Large { get; set; } = string.Empty;
    public string Common { get; set; } = string.Empty;
    public string Medium { get; set; } = string.Empty;
    public string Small { get; set; } = string.Empty;
    public string Grid { get; set; } = string.Empty;
}

public class SubjectRatingDto
{
    /// <summary>Average rating (0-10)</summary>
    public double Score { get; set; }

    /// <summary>Total vote count</summary>
    public int Total { get; set; }

    /// <summary>Rank position</summary>
    public int Rank { get; set; }

    /// <summary>Rating distribution</summary>
    public Dictionary<string, int>? Count { get; set; }
}

public class SubjectTagDto
{
    public string Name { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class SubjectCollectionDto
{
    public int Wish { get; set; }
    public int Collect { get; set; }
    [JsonPropertyName("doing")]
    public int Doing { get; set; }
    [JsonPropertyName("on_hold")]
    public int OnHold { get; set; }
    public int Dropped { get; set; }
}

public class SubjectInfoBoxItemDto
{
    public string Key { get; set; } = string.Empty;
    [JsonPropertyName("value")]
    public object? Value { get; set; }
}

/// <summary>
/// Simplified subject DTO used in search results, calendar items, and relations.
/// </summary>
public class SubjectSmallDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("name_cn")]
    public string NameCn { get; set; } = string.Empty;
    [JsonPropertyName("type")]
    public int SubjectType { get; set; }
    public SubjectImageDto? Images { get; set; }
    public double? Score { get; set; }
    [JsonPropertyName("eps")]
    public int Eps { get; set; }
    [JsonPropertyName("air_date")]
    public string? AirDate { get; set; }
}
