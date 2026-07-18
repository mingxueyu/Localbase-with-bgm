using System.Text.Json.Serialization;

namespace Bakabase.Modules.ThirdParty.ThirdParties.Bangumi.Models.Api;

/// <summary>
/// DTO for Bangumi API v0 User (用户) responses.
/// </summary>
public class UserDto
{
    public int Id { get; set; }

    /// <summary>Unique username</summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>Display nickname</summary>
    public string Nickname { get; set; } = string.Empty;

    /// <summary>Signature/bio</summary>
    public string? Sign { get; set; }

    /// <summary>Avatar images</summary>
    public UserAvatarDto? Avatar { get; set; }

    /// <summary>Registration date (ISO 8601)</summary>
    [JsonPropertyName("reg_time")]
    public string? RegTime { get; set; }

    /// <summary>User group</summary>
    [JsonPropertyName("user_group")]
    public int UserGroup { get; set; }

    /// <summary>Statistics (only on /v0/me or /v0/users/{username})</summary>
    [JsonPropertyName("stats")]
    public UserStatsDto? Stats { get; set; }
}

public class UserAvatarDto
{
    public string Large { get; set; } = string.Empty;
    public string Medium { get; set; } = string.Empty;
    public string Small { get; set; } = string.Empty;
}

public class UserStatsDto
{
    /// <summary>Total collections count</summary>
    [JsonPropertyName("collections")]
    public int Collections { get; set; }
}
