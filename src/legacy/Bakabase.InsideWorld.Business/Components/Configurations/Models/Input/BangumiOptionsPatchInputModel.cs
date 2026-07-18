using System;
using System.Collections.Generic;
using Bakabase.Modules.ThirdParty.Abstractions.Http;

namespace Bakabase.InsideWorld.Business.Components.Configurations.Models.Input;

public class BangumiOptionsPatchInputModel
{
    public List<ThirdPartyAccount>? Accounts { get; set; }
    public int? MaxConcurrency { get; set; }
    public int? RequestInterval { get; set; }
    public string? Cookie { get; set; }
    public string? UserAgent { get; set; }
    public string? Referer { get; set; }
    public Dictionary<string, string>? Headers { get; set; }
    /// <summary>
    /// Bangumi OAuth access token for the official API.
    /// </summary>
    public string? AccessToken { get; set; }
    /// <summary>
    /// Bangumi OAuth refresh token.
    /// </summary>
    public string? RefreshToken { get; set; }
    /// <summary>
    /// UTC timestamp when the access token expires.
    /// </summary>
    public DateTime? TokenExpiresAt { get; set; }
    /// <summary>
    /// The authenticated Bangumi user's numeric ID.
    /// </summary>
    public string? BgmUserId { get; set; }
    /// <summary>
    /// Interval in minutes for auto-syncing Bangumi collections. 0 = disabled.
    /// </summary>
    public int? CollectionSyncIntervalMinutes { get; set; }
    /// <summary>
    /// Subject types to sync (API numbers). null = don't change, empty = all types.
    /// </summary>
    public List<int>? SyncSubjectTypes { get; set; }
}