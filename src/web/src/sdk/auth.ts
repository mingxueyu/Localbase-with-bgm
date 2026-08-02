import envConfig from "@/config/env";

/**
 * Per-instance API auth token.
 *
 * The backend authenticates every API request against a random per-instance token
 * (see InstanceTokenAuthMiddleware). Two ways to obtain it:
 *
 *  1. Default (desktop/dev, loopback bind): `GET /api/auth/session` — a loopback-only
 *     bootstrap endpoint that returns the token and stamps a SameSite=Strict HttpOnly
 *     cookie. The cookie covers media elements (`<img>`, `<video>`) which cannot set
 *     headers; the returned value is additionally sent as `X-Bakabase-Token` on API
 *     calls so a fresh session works even before the cookie round-trips.
 *
 *  2. LAN/Docker: `VITE_API_TOKEN` (baked at build time, must match the backend's
 *     `BAKABASE_API_TOKEN` env). The bootstrap endpoint is unreachable off-loopback.
 *
 * The result is memoized; on failure the memo is cleared so a retry is possible
 * (e.g. the backend was still starting when the first call was made).
 */

export interface SessionInfo {
  authenticated: boolean;
  token: string | null;
}

let sessionPromise: Promise<SessionInfo> | null = null;

function fetchSession(): Promise<SessionInfo> {
  return fetch(`${envConfig.apiEndpoint}/api/auth/session`, { credentials: "include" })
    .then((r) => (r.ok ? (r.json() as Promise<SessionInfo>) : { authenticated: false, token: null }))
    .catch(() => ({ authenticated: false, token: null }));
}

/** Resolve the instance token, or null when unavailable. Memoized across callers. */
export function getApiToken(): Promise<string | null> {
  return getSessionInfo().then((s) => s.token);
}

/** Resolve the full session info. Memoized; retries after a failed bootstrap. */
export function getSessionInfo(): Promise<SessionInfo> {
  const envToken = import.meta.env.VITE_API_TOKEN as string | undefined;
  if (envToken) {
    return Promise.resolve({ authenticated: true, token: envToken });
  }

  if (!sessionPromise) {
    sessionPromise = fetchSession().then((info) => {
      if (!info.authenticated) {
        sessionPromise = null; // allow retry on failure
      }
      return info;
    });
  }
  return sessionPromise;
}
