using System.Net.Http.Headers;
using Bakabase.Abstractions.Components.Network;
using Bakabase.InsideWorld.Business.Components.Configurations.Models.Domain;
using Bootstrap.Components.Configuration;

namespace Bakabase.Modules.ThirdParty.ThirdParties.Bangumi;

/// <summary>
/// HTTP handler that injects the Bangumi OAuth Bearer token into requests
/// to the official Bangumi API (api.bgm.tv). Extends HttpClientHandler
/// to work with AddBakabaseHttpClient registration.
/// </summary>
public class BangumiApiHttpMessageHandler : HttpClientHandler
{
    private readonly AspNetCoreOptionsManager<BangumiOptions> _optionsManager;

    public BangumiApiHttpMessageHandler(
        AspNetCoreOptionsManager<BangumiOptions> optionsManager,
        BakabaseWebProxy webProxy)
    {
        _optionsManager = optionsManager;
        Proxy = webProxy;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = _optionsManager.Value.AccessToken;
        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
