using System.Text.Json.Serialization;

namespace Bakabase.Modules.ThirdParty.ThirdParties.Bangumi.Models.Api;

/// <summary>
/// DTO for Bangumi API v0 User Collection (收藏) responses.
/// </summary>
public class CollectionDto
{
    /// <summary>Subject ID</summary>
    [JsonPropertyName("subject_id")]
    public int SubjectId { get; set; }

    /// <summary>Collection type: 1=wish, 2=collect, 3=do, 4=on_hold, 5=dropped</summary>
    [JsonPropertyName("type")]
    public int CollectionType { get; set; }

    /// <summary>User rating (0-10)</summary>
    public int Rate { get; set; }

    /// <summary>User comment</summary>
    public string? Comment { get; set; }

    /// <summary>Tags added by user</summary>
    public List<string>? Tags { get; set; }

    /// <summary>Episode progress: total watched episodes count</summary>
    [JsonPropertyName("ep_status")]
    public int EpStatus { get; set; }

    /// <summary>Volume progress</summary>
    [JsonPropertyName("vol_status")]
    public int VolStatus { get; set; }

    /// <summary>Last update time (ISO 8601)</summary>
    [JsonPropertyName("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>Whether the collection entry is private</summary>
    [JsonPropertyName("private")]
    public bool IsPrivate { get; set; }

    /// <summary>Nested subject data (populated when using $expand or in list responses)</summary>
    [JsonPropertyName("subject")]
    public SubjectSmallDto? Subject { get; set; }
}

/// <summary>
/// Payload for POST/PATCH to set (create/update) a collection entry.
/// </summary>
public class CollectionPayload
{
    /// <summary>Collection type: 1=wish, 2=collect, 3=do, 4=on_hold, 5=dropped</summary>
    public int Type { get; set; }

    /// <summary>User rating 0-10</summary>
    public int? Rate { get; set; }

    /// <summary>User comment</summary>
    public string? Comment { get; set; }

    /// <summary>Tags</summary>
    public List<string>? Tags { get; set; }

    /// <summary>Is private</summary>
    [JsonPropertyName("private")]
    public bool? IsPrivate { get; set; }
}

/// <summary>
/// Episode collection type enum for the Bangumi API.
/// </summary>
public enum EpisodeCollectionType
{
    /// <summary>Not collected</summary>
    None = 0,
    /// <summary>Wish to watch</summary>
    Wish = 1,
    /// <summary>Watched</summary>
    Watched = 2,
    /// <summary>Dropped</summary>
    Dropped = 3
}
