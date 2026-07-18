using System.Text.Json.Serialization;

namespace Bakabase.Modules.ThirdParty.ThirdParties.Bangumi.Models.Api;

/// <summary>
/// DTO for Bangumi API v0 Calendar (每日放送) responses.
/// </summary>
public class CalendarItemDto
{
    /// <summary>Weekday info</summary>
    public WeekdayDto? Weekday { get; set; }

    /// <summary>Subjects airing on this day</summary>
    public List<SubjectSmallDto> Items { get; set; } = [];
}

public class WeekdayDto
{
    /// <summary>English name, e.g. "Mon"</summary>
    public string? En { get; set; }

    /// <summary>Chinese name, e.g. "星期一"</summary>
    public string? Cn { get; set; }

    /// <summary>Japanese name, e.g. "月曜日"</summary>
    public string? Ja { get; set; }

    /// <summary>Numeric ID (1-7)</summary>
    public int Id { get; set; }
}

/// <summary>
/// DTO for Bangumi API v0 Character (角色) responses.
/// </summary>
public class CharacterDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("name_cn")]
    public string? NameCn { get; set; }

    /// <summary>Role type in the subject, e.g. "主角", "配角"</summary>
    [JsonPropertyName("role_name")]
    public string? RoleName { get; set; }

    /// <summary>Character images</summary>
    public CharacterImageDto? Images { get; set; }

    /// <summary>Short summary</summary>
    public string? Summary { get; set; }

    /// <summary>NSFW flag</summary>
    public bool Nsfw { get; set; }

    /// <summary>Related persons (voice actors, etc.)</summary>
    [JsonPropertyName("actors")]
    public List<PersonSmallDto>? Actors { get; set; }
}

public class CharacterImageDto
{
    public string Large { get; set; } = string.Empty;
    public string Medium { get; set; } = string.Empty;
    public string Small { get; set; } = string.Empty;
    [JsonPropertyName("grid")]
    public string Grid { get; set; } = string.Empty;
}

/// <summary>
/// DTO for Bangumi API v0 Person (人物/声优/制作人) responses.
/// </summary>
public class PersonDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("name_cn")]
    public string? NameCn { get; set; }

    /// <summary>Role in the subject, e.g. "配音", "导演"</summary>
    [JsonPropertyName("role_name")]
    public string? RoleName { get; set; }

    /// <summary>Person type: 1=individual, 2=corporation, 3=group</summary>
    [JsonPropertyName("type")]
    public int PersonType { get; set; }

    /// <summary>Images</summary>
    public CharacterImageDto? Images { get; set; }

    /// <summary>Short summary</summary>
    public string? Summary { get; set; }

    /// <summary>Career info (Japanese VA, manga artist, etc.)</summary>
    public string? Career { get; set; }

    /// <summary>NSFW flag</summary>
    public bool Nsfw { get; set; }
}

/// <summary>
/// Simplified person DTO used in character actor lists.
/// </summary>
public class PersonSmallDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("name_cn")]
    public string? NameCn { get; set; }
    [JsonPropertyName("role_name")]
    public string? RoleName { get; set; }
    [JsonPropertyName("type")]
    public int PersonType { get; set; }
    public CharacterImageDto? Images { get; set; }
}
