using System.Net;
using Bakabase.Infrastructures.Components.App;
using Microsoft.AspNetCore.Mvc;

namespace Bakabase.Service.Controllers;

[ApiController]
[Route("~/api/auth")]
public class AuthController(InstanceTokenProvider tokenProvider) : ControllerBase
{
    /// <summary>
    /// Bootstrap endpoint: hands the SPA its per-instance token and stamps the auth cookie.
    /// It is deliberately NOT exposed to non-loopback clients — on a LAN/Docker bind that
    /// would hand the token to anyone who can reach the port. LAN deployments must instead
    /// set <c>BAKABASE_API_TOKEN</c> (and build the SPA with a matching <c>VITE_API_TOKEN</c>);
    /// the middleware then accepts the header and stamps the cookie on the first request.
    /// </summary>
    [HttpGet("session")]
    public IActionResult GetSession()
    {
        var remoteIp = Request.HttpContext.Connection.RemoteIpAddress;
        var isLoopback = remoteIp is not null && IPAddress.IsLoopback(remoteIp);
        if (!isLoopback)
        {
            return Ok(new { authenticated = false });
        }

        var token = tokenProvider.Token;
        InstanceTokenProvider.WriteCookie(Request.HttpContext, token);
        return Ok(new { authenticated = true, token });
    }
}
