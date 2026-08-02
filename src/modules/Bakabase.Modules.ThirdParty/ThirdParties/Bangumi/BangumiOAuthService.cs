using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Bootstrap.Components.Configuration;
using Microsoft.Extensions.Logging;

namespace Bakabase.Modules.ThirdParty.ThirdParties.Bangumi;

/// <summary>
/// Handles Bangumi OAuth 2.0 authorization code flow for token exchange,
/// refresh, and validation against bgm.tv.
/// </summary>
public class BangumiOAuthService
{
    private readonly AspNetCoreOptionsManager<BangumiOptions> _optionsManager;
    private readonly ILogger<BangumiOAuthService> _logger;

    // bgm.tv OAuth endpoints (separate from api.bgm.tv)
    private const string BgmTvBaseUrl = "https://bgm.tv";
    // The OAuth client id is a public identifier and may stay embedded; the client secret must
    // come exclusively from the environment so no credential ships in source. Bangumi OAuth
    // login/refresh is disabled until BANGUMI_OAUTH_CLIENT_SECRET is set (see the constructor
    // warning and the guards in the flow methods).
    private const string DefaultOAuthClientId = "bgm252963d4985ddef20";
    private const string OAuthClientIdEnvVar = "BANGUMI_OAUTH_CLIENT_ID";
    private const string OAuthClientSecretEnvVar = "BANGUMI_OAUTH_CLIENT_SECRET";
    private const string RedirectUri = "bakabase://bangumi-oauth-callback";
    private const string UserAgent = "Bakabase/1.0 (https://github.com/anobaka/Bakabase)";

    private static string OAuthClientId =>
        Environment.GetEnvironmentVariable(OAuthClientIdEnvVar) ?? DefaultOAuthClientId;

    private static string OAuthClientSecret =>
        Environment.GetEnvironmentVariable(OAuthClientSecretEnvVar) ?? string.Empty;

    private static bool IsOAuthConfigured => !string.IsNullOrWhiteSpace(OAuthClientSecret);

    public BangumiOAuthService(
        AspNetCoreOptionsManager<BangumiOptions> optionsManager,
        ILogger<BangumiOAuthService> logger)
    {
        _optionsManager = optionsManager;
        _logger = logger;
        if (!IsOAuthConfigured)
        {
            _logger.LogWarning(
                "Bangumi OAuth client secret is not set via {EnvVar}. Bangumi OAuth login and " +
                "token refresh are disabled until you set it (regenerate the secret on bgm.tv " +
                "and pass it through the environment).",
                OAuthClientSecretEnvVar);
        }
    }

    /// <summary>
    /// Get the authorization URL for the user to visit in their browser.
    /// </summary>
    public string GetAuthorizationUrl(string? state = null)
    {
        if (!IsOAuthConfigured)
        {
            throw new InvalidOperationException(
                "Bangumi OAuth is not configured: set the BANGUMI_OAUTH_CLIENT_SECRET environment variable.");
        }

        state ??= Guid.NewGuid().ToString("N")[..16];
        return $"{BgmTvBaseUrl}/oauth/authorize" +
               $"?response_type=code" +
               $"&client_id={OAuthClientId}" +
               $"&redirect_uri={Uri.EscapeDataString(RedirectUri)}" +
               $"&state={state}";
    }

    /// <summary>
    /// Exchange an authorization code for an access token.
    /// POST https://bgm.tv/oauth/access_token
    /// </summary>
    public async Task<OAuthTokenResult> ExchangeCodeForTokenAsync(string code, string? state = null,
        CancellationToken ct = default)
    {
        if (!IsOAuthConfigured)
        {
            return OAuthTokenResult.Failed(
                "Bangumi OAuth is not configured: set the BANGUMI_OAUTH_CLIENT_SECRET environment variable.");
        }

        try
        {
            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("User-Agent", UserAgent);
            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "authorization_code",
                ["client_id"] = OAuthClientId,
                ["client_secret"] = OAuthClientSecret,
                ["code"] = code,
                ["redirect_uri"] = RedirectUri,
                ["state"] = state ?? string.Empty
            });

            var rsp = await httpClient.PostAsync($"{BgmTvBaseUrl}/oauth/access_token", content, ct);
            var body = await rsp.Content.ReadAsStringAsync(ct);

            if (!rsp.IsSuccessStatusCode)
            {
                _logger.LogWarning("Bangumi OAuth token exchange failed: {StatusCode} {Body}",
                    rsp.StatusCode, body);
                return OAuthTokenResult.Failed($"Token exchange failed: {rsp.StatusCode}");
            }

            var tokenData = JsonSerializer.Deserialize<OAuthTokenData>(body);
            if (tokenData?.AccessToken == null)
            {
                return OAuthTokenResult.Failed("Invalid token response from Bangumi");
            }

            // Store the token
            await _optionsManager.SaveAsync(options =>
            {
                options.AccessToken = tokenData.AccessToken;
                options.RefreshToken = tokenData.RefreshToken;
                options.TokenExpiresAt = DateTime.UtcNow.AddSeconds(tokenData.ExpiresIn);
                options.BgmUserId = tokenData.UserId?.ToString();
            });

            _logger.LogInformation("Bangumi OAuth token stored successfully. UserId={UserId}, ExpiresIn={ExpiresIn}s",
                tokenData.UserId, tokenData.ExpiresIn);

            return OAuthTokenResult.Success(tokenData.AccessToken, tokenData.RefreshToken, tokenData.UserId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error exchanging Bangumi OAuth code for token");
            return OAuthTokenResult.Failed($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Refresh the access token using the stored refresh token.
    /// </summary>
    public async Task<OAuthTokenResult> RefreshTokenAsync(CancellationToken ct = default)
    {
        if (!IsOAuthConfigured)
        {
            return OAuthTokenResult.Failed(
                "Bangumi OAuth is not configured: set the BANGUMI_OAUTH_CLIENT_SECRET environment variable.");
        }

        var options = _optionsManager.Value;
        if (string.IsNullOrEmpty(options.RefreshToken))
        {
            return OAuthTokenResult.Failed("No refresh token available");
        }

        try
        {
            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("User-Agent", UserAgent);
            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["client_id"] = OAuthClientId,
                ["client_secret"] = OAuthClientSecret,
                ["refresh_token"] = options.RefreshToken,
                ["redirect_uri"] = RedirectUri
            });

            var rsp = await httpClient.PostAsync($"{BgmTvBaseUrl}/oauth/access_token", content, ct);
            var body = await rsp.Content.ReadAsStringAsync(ct);

            if (!rsp.IsSuccessStatusCode)
            {
                _logger.LogWarning("Bangumi token refresh failed: {StatusCode}", rsp.StatusCode);
                return OAuthTokenResult.Failed($"Token refresh failed: {rsp.StatusCode}");
            }

            var tokenData = JsonSerializer.Deserialize<OAuthTokenData>(body);
            if (tokenData?.AccessToken == null)
            {
                return OAuthTokenResult.Failed("Invalid token refresh response");
            }

            await _optionsManager.SaveAsync(o =>
            {
                o.AccessToken = tokenData.AccessToken;
                o.RefreshToken = tokenData.RefreshToken ?? o.RefreshToken;
                o.TokenExpiresAt = DateTime.UtcNow.AddSeconds(tokenData.ExpiresIn);
            });

            return OAuthTokenResult.Success(tokenData.AccessToken, tokenData.RefreshToken, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error refreshing Bangumi token");
            return OAuthTokenResult.Failed($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Clear stored OAuth tokens (logout).
    /// </summary>
    public async Task ClearTokensAsync()
    {
        await _optionsManager.SaveAsync(options =>
        {
            options.AccessToken = null;
            options.RefreshToken = null;
            options.TokenExpiresAt = null;
            options.BgmUserId = null;
        });
        _logger.LogInformation("Bangumi OAuth tokens cleared");
    }

    /// <summary>
    /// Get current authentication status.
    /// </summary>
    public OAuthStatus GetStatus()
    {
        var options = _optionsManager.Value;
        var hasToken = !string.IsNullOrEmpty(options.AccessToken);
        var isExpired = options.TokenExpiresAt.HasValue &&
                        options.TokenExpiresAt.Value < DateTime.UtcNow;

        return new OAuthStatus
        {
            IsAuthenticated = hasToken && !isExpired,
            HasRefreshToken = !string.IsNullOrEmpty(options.RefreshToken),
            BgmUserId = options.BgmUserId,
            TokenExpiresAt = options.TokenExpiresAt,
            IsExpired = isExpired
        };
    }

    /// <summary>
    /// Set an access token directly (for manual token input from users who obtained it from
    /// https://next.bgm.tv/demo/access-token).
    /// </summary>
    public async Task SetAccessTokenAsync(string accessToken, CancellationToken ct = default)
    {
        await _optionsManager.SaveAsync(options =>
        {
            options.AccessToken = accessToken;
            options.RefreshToken = null;
            options.TokenExpiresAt = null;
            options.BgmUserId = null;
        });
    }

    private class OAuthTokenData
    {
        [System.Text.Json.Serialization.JsonPropertyName("access_token")]
        public string? AccessToken { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("refresh_token")]
        public string? RefreshToken { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("token_type")]
        public string? TokenType { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("scope")]
        public string? Scope { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public int? UserId { get; set; }
    }
}

public class OAuthTokenResult
{
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public int? UserId { get; set; }

    public static OAuthTokenResult Success(string accessToken, string? refreshToken, int? userId) => new()
    {
        IsSuccess = true, AccessToken = accessToken, RefreshToken = refreshToken, UserId = userId
    };

    public static OAuthTokenResult Failed(string error) => new()
    {
        IsSuccess = false, ErrorMessage = error
    };
}

public class OAuthStatus
{
    public bool IsAuthenticated { get; set; }
    public bool HasRefreshToken { get; set; }
    public string? BgmUserId { get; set; }
    public DateTime? TokenExpiresAt { get; set; }
    public bool IsExpired { get; set; }
}
