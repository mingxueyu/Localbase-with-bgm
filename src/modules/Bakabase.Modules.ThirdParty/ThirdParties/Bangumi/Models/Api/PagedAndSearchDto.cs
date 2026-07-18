using System.Text.Json.Serialization;

namespace Bakabase.Modules.ThirdParty.ThirdParties.Bangumi.Models.Api;

/// <summary>
/// Paginated response wrapper for Bangumi API v0 list endpoints.
/// </summary>
public class PagedDto<T>
{
    /// <summary>Total items available</summary>
    public int Total { get; set; }

    /// <summary>Current page offset</summary>
    public int Offset { get; set; }

    /// <summary>Page size limit</summary>
    public int Limit { get; set; }

    /// <summary>List of items</summary>
    public List<T>? Data { get; set; }
}

/// <summary>
/// Bangumi API v0 search request payload.
/// </summary>
public class SearchRequestDto
{
    /// <summary>Search keyword (required)</summary>
    public string Keyword { get; set; } = string.Empty;

    /// <summary>Sort order: match, heat, rank, score</summary>
    public string? Sort { get; set; }

    /// <summary>Filter criteria</summary>
    public SearchFilterDto? Filter { get; set; }
}

public class SearchFilterDto
{
    /// <summary>Subject types to include (OR relationship). 1=book, 2=anime, 3=music, 4=game, 6=real</summary>
    public List<int>? Type { get; set; }

    /// <summary>Meta tags (AND relationship)</summary>
    public List<string>? MetaTags { get; set; }

    /// <summary>User tags (AND relationship)</summary>
    public List<string>? Tag { get; set; }

    /// <summary>Air date range, e.g. [">=2020-07-01","<2020-10-01"]</summary>
    public List<string>? AirDate { get; set; }

    /// <summary>Rating range, e.g. [">=6","<8"]</summary>
    public List<string>? Rating { get; set; }

    /// <summary>Rating count range</summary>
    public List<string>? RatingCount { get; set; }

    /// <summary>Rank range</summary>
    public List<string>? Rank { get; set; }

    /// <summary>NSFW filter</summary>
    public bool? Nsfw { get; set; }
}

/// <summary>
/// OAuth access token response from bgm.tv/oauth/access_token.
/// </summary>
public class OAuthTokenResponseDto
{
    [JsonPropertyName("access_token")]
    public string AccessToken { get; set; } = string.Empty;

    [JsonPropertyName("refresh_token")]
    public string? RefreshToken { get; set; }

    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; set; }

    [JsonPropertyName("token_type")]
    public string TokenType { get; set; } = "Bearer";

    [JsonPropertyName("scope")]
    public string? Scope { get; set; }

    [JsonPropertyName("user_id")]
    public int? UserId { get; set; }
}
