using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Bakabase.Infrastructures.Components.App;

/// <summary>
/// Blocks cross-site requests to the local API. The Bakabase API is unauthenticated and is
/// designed to be reached only from the machine's own UI (WebView / dev server on loopback).
/// Without this guard a malicious website visited in a browser could issue cross-origin
/// fetch/XHR/WebSocket requests to http://localhost:&lt;port&gt; and drive state-changing or
/// file-system endpoints (the browser only blocks *reading* the response — it does not block
/// the request). Loopback origins are always trusted.
///
/// The cookie-capture integration intentionally lets the two upstream hosts (north-plus.net /
/// exhentai.org) reach the API, but only on the endpoints their scripts call. Requests without
/// an Origin header (curl, same-origin navigation, GM_xmlhttpRequest userscripts) pass through;
/// closing the LAN/network vector for those is handled by loopback binding (see AppHost).
/// </summary>
public class CrossSiteOriginProtectionMiddleware
{
    private static readonly string[] AllowedExternalOrigins =
    {
        "https://www.north-plus.net",
        "https://exhentai.org"
    };

    // Endpoints the cookie-capture / userscript integration legitimately calls from the two
    // upstream hosts. Keep this list minimal — anything on it is reachable by any script that
    // manages to run on those hosts.
    private static readonly string[] ExternalOriginAllowedPaths =
    {
        "/tool/cookie-capture",
        "/tool/cookie-validation",
        "/third-party-content-tracker/query",
        "/third-party-content-tracker/mark-viewed",
        "/download-task/exhentai",
        "/post-parser/task"
    };

    private readonly RequestDelegate _next;

    public CrossSiteOriginProtectionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        var origin = context.Request.Headers.Origin.ToString();
        if (!string.IsNullOrEmpty(origin) && !IsAllowed(origin, context.Request.Path))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        await _next(context);
    }

    private static bool IsAllowed(string origin, PathString path)
    {
        if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri))
        {
            // e.g. literal "null" from sandboxed/data: origins — no legitimate flow uses it.
            return false;
        }

        if (uri.IsLoopback)
        {
            return true;
        }

        return AllowedExternalOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase) &&
               ExternalOriginAllowedPaths.Any(p => path.StartsWithSegments(p));
    }
}
