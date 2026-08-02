import { Api } from "@/sdk/Api";
import envConfig from "@/config/env";
import { getApiToken } from "@/sdk/auth";

// `credentials: "include"` sends the auth cookie on cross-origin dev requests
// (localhost:3000 → localhost:8080); `secure: true` makes the securityWorker run
// for every request so the X-Bakabase-Token header is attached alongside.
const BApi = new Api({
  baseUrl: envConfig.apiEndpoint,
  baseApiParams: {
    credentials: "include",
    secure: true,
  },
  securityWorker: async () => {
    const token = await getApiToken();
    const headers: Record<string, string> = {};
    if (token) headers["X-Bakabase-Token"] = token;
    return { credentials: "include", headers };
  },
});

export default BApi;
