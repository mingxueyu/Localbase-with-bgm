using System.Collections.Generic;
using System.Linq;
using Bakabase.Modules.ThirdParty.Abstractions.Http;
using Bootstrap.Components.Configuration.Abstractions;

namespace Bakabase.Modules.ThirdParty.ThirdParties.Bangumi
{
    [Options(fileKey: "third-party-bangumi")]
    public class BangumiOptions : IThirdPartyHttpClientOptions
    {
        public List<ThirdPartyAccount>? Accounts { get; set; }

        public string? Cookie
        {
            get => Accounts?.FirstOrDefault()?.Cookie;
            set
            {
                if (Accounts is { Count: > 0 })
                {
                    Accounts[0].Cookie = value;
                }
                else if (!string.IsNullOrEmpty(value))
                {
                    Accounts = [new ThirdPartyAccount { Cookie = value }];
                }
            }
        }

        public int MaxConcurrency { get; set; } = 1;
        public int RequestInterval { get; set; } = 1000;
        public string? UserAgent { get; set; }
        public string? Referer { get; set; }
        public Dictionary<string, string>? Headers { get; set; }

        /// <summary>
        /// Bangumi OAuth access token for the official API (api.bgm.tv/v0).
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
        /// Interval in minutes for auto-syncing Bangumi collections. 0 or null = disabled.
        /// </summary>
        public int? CollectionSyncIntervalMinutes { get; set; }

        /// <summary>
        /// Subject types to sync (API numbers: 1=Book, 2=Anime, 3=Music, 4=Game, 6=Real).
        /// null or empty = sync all types.
        /// </summary>
        public List<int>? SyncSubjectTypes { get; set; }
    }
}
