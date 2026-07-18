using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Bakabase.Abstractions.Components.Localization;
using Bakabase.Abstractions.Components.Tasks;
using Bakabase.Abstractions.Extensions;
using Bakabase.Abstractions.Models.Db;
using Bakabase.Abstractions.Services;
using Bakabase.Modules.ThirdParty.ThirdParties.Bangumi;
using Bakabase.Modules.ThirdParty.ThirdParties.Bangumi.Models.Api;
using Bootstrap.Models.ResponseModels;
using Bootstrap.Components.Miscellaneous.ResponseBuilders;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Bakabase.Service.Controllers;

/// <summary>
/// Bangumi OAuth authentication, API integration, and collection management endpoints.
/// </summary>
[Route("~/bangumi")]
public class BangumiController : Controller
{
    private readonly BangumiOAuthService _oauthService;
    private readonly BangumiApiClient _apiClient;
    private readonly IBangumiCollectionService _collectionService;
    private readonly BTaskManager _taskManager;
    private readonly IBakabaseLocalizer _localizer;

    public BangumiController(
        BangumiOAuthService oauthService,
        BangumiApiClient apiClient,
        IBangumiCollectionService collectionService,
        BTaskManager taskManager,
        IBakabaseLocalizer localizer)
    {
        _oauthService = oauthService;
        _apiClient = apiClient;
        _collectionService = collectionService;
        _taskManager = taskManager;
        _localizer = localizer;
    }

    #region OAuth

    /// <summary>
    /// Get the Bangumi OAuth authorization URL.
    /// GET /bangumi/oauth/authorize-url
    /// </summary>
    [HttpGet("oauth/authorize-url")]
    public async Task<SingletonResponse<string>> GetAuthorizationUrl()
    {
        var url = _oauthService.GetAuthorizationUrl();
        return await Task.FromResult(new SingletonResponse<string>(url));
    }

    /// <summary>
    /// Exchange an OAuth authorization code for an access token.
    /// POST /bangumi/oauth/exchange
    /// </summary>
    [HttpPost("oauth/exchange")]
    public async Task<BaseResponse> ExchangeCode([FromBody] OAuthExchangeInput model)
    {
        if (string.IsNullOrWhiteSpace(model.Code))
        {
            return BaseResponseBuilder.BuildBadRequest("Authorization code is required");
        }

        var result = await _oauthService.ExchangeCodeForTokenAsync(model.Code, model.State);
        if (result.IsSuccess)
        {
            return new BaseResponse();
        }

        return BaseResponseBuilder.BuildBadRequest(result.ErrorMessage ?? "Token exchange failed");
    }

    /// <summary>
    /// Get the current authentication status.
    /// GET /bangumi/oauth/status
    /// </summary>
    [HttpGet("oauth/status")]
    public async Task<SingletonResponse<OAuthStatus>> GetAuthStatus()
    {
        var status = _oauthService.GetStatus();
        return await Task.FromResult(new SingletonResponse<OAuthStatus>(status));
    }

    /// <summary>
    /// Clear stored OAuth tokens (logout).
    /// POST /bangumi/oauth/logout
    /// </summary>
    [HttpPost("oauth/logout")]
    public async Task<BaseResponse> Logout()
    {
        await _oauthService.ClearTokensAsync();
        return new BaseResponse();
    }

    /// <summary>
    /// Set a manually-obtained access token.
    /// POST /bangumi/oauth/token
    /// </summary>
    [HttpPost("oauth/token")]
    public async Task<BaseResponse> SetAccessToken([FromBody] OAuthTokenInput model)
    {
        if (string.IsNullOrWhiteSpace(model.AccessToken))
        {
            return BaseResponseBuilder.BuildBadRequest("Access token is required");
        }

        await _oauthService.SetAccessTokenAsync(model.AccessToken);
        return new BaseResponse();
    }

    /// <summary>
    /// Refresh the access token.
    /// POST /bangumi/oauth/refresh
    /// </summary>
    [HttpPost("oauth/refresh")]
    public async Task<SingletonResponse<OAuthTokenResult>> RefreshToken()
    {
        var result = await _oauthService.RefreshTokenAsync();
        return new SingletonResponse<OAuthTokenResult>(result);
    }

    #endregion

    #region User Profile

    /// <summary>
    /// Get the authenticated user's Bangumi profile.
    /// GET /bangumi/me
    /// </summary>
    [HttpGet("me")]
    public async Task<SingletonResponse<UserDto?>> GetMe(CancellationToken ct)
    {
        var status = _oauthService.GetStatus();
        if (!status.IsAuthenticated)
        {
            HttpContext.Response.StatusCode = 401;
            return null!;
        }

        var user = await _apiClient.GetMe(ct);
        return new SingletonResponse<UserDto?>(user);
    }

    #endregion

    #region Calendar

    /// <summary>
    /// Get the weekly anime broadcast calendar.
    /// GET /bangumi/calendar
    /// </summary>
    [HttpGet("calendar")]
    public async Task<ListResponse<CalendarItemDto>> GetCalendar(CancellationToken ct)
    {
        var items = await _apiClient.GetCalendar(ct);
        return new ListResponse<CalendarItemDto>(items ?? []);
    }

    #endregion

    #region Collection

    /// <summary>
    /// Trigger a sync of Bangumi collections.
    /// POST /bangumi/collection/sync?refetchMetadata=true
    /// </summary>
    [HttpPost("collection/sync")]
    public async Task<BaseResponse> SyncCollections([FromQuery] bool refetchMetadata = false)
    {
        await _taskManager.Enqueue(
            BTaskBuilder.Create("SyncBangumi")
                .Named(() => _localizer.BTask_Name("SyncBangumi"))
                .Describe(() => _localizer.BTask_Description("SyncBangumi"))
                .ConflictsWith("SyncBangumi")
                .Persistent()
                .ReplaceIfExists()
                .Run(async args =>
                {
                    await using var scope = args.RootServiceProvider.CreateAsyncScope();
                    var svc = scope.ServiceProvider.GetRequiredService<IBangumiCollectionService>();
                    await svc.SyncFromApi(
                        async (percentage, count) =>
                        {
                            await args.UpdateTask(t =>
                            {
                                t.Percentage = percentage;
                                t.Process = count.ToString();
                            });
                        },
                        args.CancellationToken);

                    var pathMarkSyncService = scope.ServiceProvider.GetRequiredService<IPathMarkSyncService>();
                    await pathMarkSyncService.EnqueueSync(
                        Bakabase.Abstractions.Models.Domain.Constants.ResourceSource.Bangumi);
                }));
        return BaseResponseBuilder.Ok;
    }

    /// <summary>
    /// Push a local resource's rating/collection status to Bangumi.
    /// POST /bangumi/collection/push/{resourceId}
    /// </summary>
    [HttpPost("collection/push/{resourceId:int}")]
    public async Task<BaseResponse> PushCollection(int resourceId, CancellationToken ct)
    {
        await _collectionService.PushCollection(resourceId, ct);
        return BaseResponseBuilder.Ok;
    }

    /// <summary>
    /// Push episode watch progress to Bangumi.
    /// POST /bangumi/collection/push/{resourceId}/episodes
    /// </summary>
    [HttpPost("collection/push/{resourceId:int}/episodes")]
    public async Task<BaseResponse> PushEpisodeProgress(int resourceId, [FromBody] PushEpisodesInput model, CancellationToken ct)
    {
        await _collectionService.PushEpisodeProgress(resourceId, model.EpisodeIds, model.Type, ct);
        return BaseResponseBuilder.Ok;
    }

    /// <summary>
    /// Get cached Bangumi collection entry for a subject.
    /// GET /bangumi/collection/{subjectId}
    /// </summary>
    [HttpGet("collection/{subjectId:int}")]
    public async Task<SingletonResponse<BangumiCollectionDbModel?>> GetCollection(int subjectId, CancellationToken ct)
    {
        var entry = await _collectionService.GetBySubjectId(subjectId);
        return new SingletonResponse<BangumiCollectionDbModel?>(entry);
    }

    #endregion
}

public class OAuthExchangeInput
{
    public string Code { get; set; } = string.Empty;
    public string? State { get; set; }
}

public class OAuthTokenInput
{
    public string AccessToken { get; set; } = string.Empty;
}

public class PushEpisodesInput
{
    public List<int> EpisodeIds { get; set; } = [];
    public string Type { get; set; } = "watched";
}
