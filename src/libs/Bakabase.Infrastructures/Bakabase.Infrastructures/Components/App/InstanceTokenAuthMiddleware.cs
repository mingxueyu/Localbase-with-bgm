using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Bakabase.Infrastructures.Components.App;

/// <summary>
/// Requires the per-instance token on every API request, closing the residual
/// drive-by vector that the origin guard (<see cref="CrossSiteOriginProtectionMiddleware"/>)
/// cannot: a malicious website can still trigger <c>&lt;img src="http://localhost:&lt;port&gt;/..."&gt;</c>
/// GETs with no Origin header, and those can hit state-changing endpoints (e.g.
/// <c>/tool/open</c>). The token is a secret the remote page cannot obtain: it is
/// delivered to the SPA via a SameSite=Strict HttpOnly cookie (set on loopback only),
/// and to non-browser clients (Tampermonkey userscript, curl) via an explicit
/// <c>X-Bakabase-Token</c> header / query parameter the user configures.
///
/// Exempted are the static SPA assets, Swagger, the bootstrap session endpoint and the
/// public userscript mirror. Everything else — controllers, SignalR negotiate/upgrade —
/// must present the token.
/// </summary>
public class InstanceTokenAuthMiddleware
{
    // Static SPA assets are public (they are the app itself; serving them leaks nothing).
    // /internal-doc + /swagger keep the debug workflow open (restrict to Development later).
    // /tampermonkey/script serves the userscript mirror / CDN redirect — public and needed
    // for the install flow, which opens the URL in a browser that has no cookie yet.
    private static readonly string[] ExemptPrefixes =
    {
        "/assets/",
        "/internal-doc/",
        "/swagger/",
        "/api/auth/session",
        "/tampermonkey/script/"
    };

    private readonly RequestDelegate _next;
    private readonly InstanceTokenProvider _tokenProvider;

    public InstanceTokenAuthMiddleware(RequestDelegate next, InstanceTokenProvider tokenProvider)
    {
        _next = next;
        _tokenProvider = tokenProvider;
    }

    public async Task Invoke(HttpContext context)
    {
        if (IsExempt(context.Request.Path) || IsAuthenticated(context))
        {
            await _next(context);
            return;
        }

        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync("{\"code\":401,\"message\":\"Unauthorized\"}");
    }

    private bool IsAuthenticated(HttpContext context)
    {
        var presented = ResolveToken(context);
        if (string.IsNullOrEmpty(presented))
        {
            return false;
        }

        var expected = _tokenProvider.Token;
        if (!FixedTimeEquals(presented, expected))
        {
            return false;
        }

        // When the token arrived via header/query and no cookie is present yet (first
        // request from the SPA using an env-configured token, or a non-browser client),
        // stamp the cookie so media elements — which cannot set headers — authenticate too.
        if (!context.Request.Cookies.ContainsKey(InstanceTokenProvider.CookieName))
        {
            InstanceTokenProvider.WriteCookie(context, expected);
        }

        return true;
    }

    private static string? ResolveToken(HttpContext context)
    {
        if (context.Request.Cookies.TryGetValue(InstanceTokenProvider.CookieName, out var fromCookie) &&
            !string.IsNullOrEmpty(fromCookie))
        {
            return fromCookie;
        }

        var fromHeader = context.Request.Headers[InstanceTokenProvider.HeaderName].ToString();
        if (!string.IsNullOrEmpty(fromHeader))
        {
            return fromHeader;
        }

        var authHeader = context.Request.Headers.Authorization.ToString();
        if (!string.IsNullOrEmpty(authHeader) &&
            authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return authHeader["Bearer ".Length..].Trim();
        }

        // SignalR's accessTokenFactory appends the token as `access_token`; some legacy
        // clients / media URLs use a plain `token` query parameter.
        var query = context.Request.Query;
        if (query.TryGetValue("access_token", out var accessToken) && !string.IsNullOrWhiteSpace(accessToken))
        {
            return accessToken.ToString();
        }
        if (query.TryGetValue("token", out var token) && !string.IsNullOrWhiteSpace(token))
        {
            return token.ToString();
        }

        return null;
    }

    private static bool FixedTimeEquals(string a, string b)
    {
        var aBytes = Encoding.UTF8.GetBytes(a);
        var bBytes = Encoding.UTF8.GetBytes(b);
        return aBytes.Length == bBytes.Length && CryptographicOperations.FixedTimeEquals(aBytes, bBytes);
    }

    private static bool IsExempt(PathString path)
    {
        if (!path.HasValue)
        {
            return false;
        }

        var value = path.Value;
        if (value == "/" || value == "/favicon.ico")
        {
            return true;
        }

        foreach (var prefix in ExemptPrefixes)
        {
            if (value.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
