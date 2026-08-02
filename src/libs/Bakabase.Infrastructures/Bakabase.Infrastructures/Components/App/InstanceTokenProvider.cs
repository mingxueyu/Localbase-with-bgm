using System;
using System.IO;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Bakabase.Infrastructures.Components.App;

/// <summary>
/// Per-instance API authentication token.
///
/// A random token is generated on first use and persisted under AppData (so it
/// survives restarts and stays stable for hand-configured clients such as the
/// Tampermonkey userscript). The <c>BAKABASE_API_TOKEN</c> environment variable
/// overrides the generated token — use it for LAN/Docker deployments where the
/// loopback-only bootstrap endpoint cannot be reached by the SPA.
///
/// The token is not a user secret on the level of a password; anyone with code
/// execution on the host can read it. Its purpose is to stop *remote* websites
/// and LAN peers from driving the unauthenticated local API (see
/// <see cref="InstanceTokenAuthMiddleware"/>).
/// </summary>
public class InstanceTokenProvider
{
    public const string TokenEnvVarName = "BAKABASE_API_TOKEN";
    public const string CookieName = "bakabase_token";
    public const string HeaderName = "X-Bakabase-Token";

    private const string TokenFileName = "instance-token";

    private readonly string _tokenFilePath;
    private readonly ILogger<InstanceTokenProvider>? _logger;
    private readonly object _syncRoot = new();
    private string? _token;
    private bool _loaded;

    public InstanceTokenProvider(string appDataPath, ILogger<InstanceTokenProvider>? logger = null)
    {
        _tokenFilePath = Path.Combine(appDataPath, TokenFileName);
        _logger = logger;
    }

    /// <summary>The instance token used to authenticate API requests.</summary>
    public string Token
    {
        get
        {
            var envToken = Environment.GetEnvironmentVariable(TokenEnvVarName);
            if (!string.IsNullOrWhiteSpace(envToken))
            {
                return envToken;
            }

            lock (_syncRoot)
            {
                if (_loaded)
                {
                    return _token!;
                }

                _token = ReadOrCreateToken();
                _loaded = true;
                return _token;
            }
        }
    }

    /// <summary>
    /// Stamp the instance token as a SameSite=Strict HttpOnly cookie. The SPA relies on the
    /// cookie for media elements (&lt;img&gt;, &lt;video&gt;) which cannot set request headers;
    /// SameSite=Strict keeps the cookie from being sent on cross-site requests, which is what
    /// blocks the drive-by no-cors GET vector this auth is designed against.
    /// </summary>
    public static void WriteCookie(HttpContext context, string token)
    {
        context.Response.Cookies.Append(CookieName, token, new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Strict,
            Path = "/"
        });
    }

    private string ReadOrCreateToken()
    {
        try
        {
            if (File.Exists(_tokenFilePath))
            {
                var existing = File.ReadAllText(_tokenFilePath).Trim();
                if (existing.Length > 0)
                {
                    return existing;
                }
            }
        }
        catch (Exception e)
        {
            _logger?.LogWarning(e, "Failed to read instance auth token file; a new one will be generated");
        }

        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        try
        {
            var dir = Path.GetDirectoryName(_tokenFilePath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var tmp = _tokenFilePath + ".tmp";
            File.WriteAllText(tmp, token);
            File.Move(tmp, _tokenFilePath, overwrite: true);
        }
        catch (Exception e)
        {
            _logger?.LogError(e, "Failed to persist instance auth token; a new one will be generated on next start");
        }

        return token;
    }
}
