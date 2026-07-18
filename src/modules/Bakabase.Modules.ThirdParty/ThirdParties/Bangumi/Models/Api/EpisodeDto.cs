using System.Text.Json.Serialization;

namespace Bakabase.Modules.ThirdParty.ThirdParties.Bangumi.Models.Api;

/// <summary>
/// DTO for Bangumi API v0 Episode (章节) responses.
/// </summary>
public class EpisodeDto
{
    public int Id { get; set; }

    /// <summary>Episode type: 0=本篇(Episode), 1=SP, 2=OP, 3=ED</summary>
    [JsonPropertyName("type")]
    public int EpisodeType { get; set; }

    /// <summary>Episode name</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Chinese name</summary>
    [JsonPropertyName("name_cn")]
    public string NameCn { get; set; } = string.Empty;

    /// <summary>Sort order (numeric position)</summary>
    public double Sort { get; set; }

    /// <summary>Episode number, e.g. "1" or "SP1"</summary>
    [JsonPropertyName("ep")]
    public double? Ep { get; set; }

    /// <summary>Duration in seconds (if available)</summary>
    public string? Duration { get; set; }

    /// <summary>Air date string</summary>
    [JsonPropertyName("airdate")]
    public string? AirDate { get; set; }

    /// <summary>Comment count</summary>
    [JsonPropertyName("comment")]
    public int CommentCount { get; set; }

    /// <summary>Description</summary>
    public string? Description { get; set; }

    /// <summary>Subject ID this episode belongs to</summary>
    [JsonPropertyName("subject_id")]
    public int SubjectId { get; set; }

    /// <summary>Episode status: Air/NA</summary>
    public string? Status { get; set; }
}
