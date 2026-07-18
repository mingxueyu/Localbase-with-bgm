"use client";

import { useEffect, useMemo, useState, type FC } from "react";
import { useTranslation } from "react-i18next";
import { Button, Input, Chip, Divider } from "@heroui/react";

import AccountsPanel, { type AccountField } from "../base/AccountsPanel";
import ConfigurableThirdPartyPanel, {
  type ConfigFieldTab,
} from "../base/ConfigurableThirdPartyPanel";
import MetadataMappingPanel from "../base/MetadataMappingPanel";
import AutoSyncPanel from "../base/AutoSyncPanel";
import ThirdPartyConfigModal from "../base/ThirdPartyConfigModal";

import { toast } from "@/components/bakaui";
import { toAbsoluteBackendUrl } from "@/config/env";
import { CookieValidatorTarget, ResourceSource } from "@/sdk/constants";
import { useBangumiOptionsStore } from "@/stores/options";

export enum BangumiConfigField {
  Accounts = "accounts",
  DataFetch = "dataFetch",
  OAuth = "oauth",
  MetadataSync = "metadataSync",
  AutoSync = "autoSync",
}

export interface BangumiConfigPanelProps {
  fields?: BangumiConfigField[] | "all";
}

interface OAuthStatus {
  isAuthenticated: boolean;
  hasRefreshToken: boolean;
  bgmUserId?: string;
  tokenExpiresAt?: string;
  isExpired: boolean;
}

interface UserProfile {
  id: number;
  username: string;
  nickname: string;
  avatar?: {
    small: string;
    medium: string;
    large: string;
  };
}

export const BangumiConfigPanel: FC<BangumiConfigPanelProps> = ({ fields = "all" }) => {
  const { t } = useTranslation();
  const bangumiOptions = useBangumiOptionsStore((s) => s.data);
  const patch = useBangumiOptionsStore((s) => s.patch);

  const [tmpHttp, setTmpHttp] = useState<any>(bangumiOptions || {});
  const [oauthStatus, setOauthStatus] = useState<OAuthStatus | null>(null);
  const [userProfile, setUserProfile] = useState<UserProfile | null>(null);
  const [loadingOAuth, setLoadingOAuth] = useState(false);
  const [manualToken, setManualToken] = useState("");

  useEffect(() => {
    setTmpHttp(JSON.parse(JSON.stringify(bangumiOptions || {})));
  }, [bangumiOptions]);

  // Check OAuth status on mount
  useEffect(() => {
    fetchOAuthStatus();
  }, []);

  const fetchOAuthStatus = async () => {
    try {
      const rsp = await fetch(toAbsoluteBackendUrl("/bangumi/oauth/status"));
      if (rsp.ok) {
        const data = await rsp.json();
        setOauthStatus(data.data);
        // If authenticated, fetch user profile
        if (data.data?.isAuthenticated) {
          fetchUserProfile();
        }
      }
    } catch {
      // Not connected
    }
  };

  const fetchUserProfile = async () => {
    try {
      const rsp = await fetch(toAbsoluteBackendUrl("/bangumi/me"));
      if (rsp.ok) {
        const data = await rsp.json();
        setUserProfile(data.data);
      }
    } catch {
      // User profile not available
    }
  };

  const handleConnectBangumi = async () => {
    setLoadingOAuth(true);
    try {
      const rsp = await fetch(toAbsoluteBackendUrl("/bangumi/oauth/authorize-url"));
      if (rsp.ok) {
        const data = await rsp.json();
        // Open OAuth URL in browser
        window.open(data.data, "_blank");
        toast.success(t("thirdPartyConfig.bangumi.oauth.openedBrowser"));
      } else {
        toast.error(t("thirdPartyConfig.bangumi.oauth.failedToGetUrl"));
      }
    } catch {
      toast.error(t("thirdPartyConfig.bangumi.oauth.failedToGetUrl"));
    } finally {
      setLoadingOAuth(false);
    }
  };

  const handleManualToken = async () => {
    if (!manualToken.trim()) return;
    setLoadingOAuth(true);
    try {
      const rsp = await fetch(toAbsoluteBackendUrl("/bangumi/oauth/token"), {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ accessToken: manualToken.trim() }),
      });
      if (rsp.ok) {
        toast.success(t("thirdPartyConfig.bangumi.oauth.tokenSaved"));
        setManualToken("");
        fetchOAuthStatus();
      } else {
        toast.error(t("thirdPartyConfig.bangumi.oauth.tokenSaveFailed"));
      }
    } catch {
      toast.error(t("thirdPartyConfig.bangumi.oauth.tokenSaveFailed"));
    } finally {
      setLoadingOAuth(false);
    }
  };

  const handleDisconnect = async () => {
    setLoadingOAuth(true);
    try {
      const rsp = await fetch(toAbsoluteBackendUrl("/bangumi/oauth/logout"), { method: "POST" });
      if (rsp.ok) {
        setOauthStatus(null);
        setUserProfile(null);
        toast.success(t("thirdPartyConfig.bangumi.oauth.disconnected"));
      }
    } catch {
      toast.error("Failed to disconnect");
    } finally {
      setLoadingOAuth(false);
    }
  };

  const accountFields: AccountField[] = useMemo(
    () => [
      {
        key: "cookie",
        label: t("resourceSource.accounts.cookie"),
        placeholder: t("resourceSource.accounts.cookiePlaceholder"),
        type: "textarea" as const,
        cookieValidatorTarget: CookieValidatorTarget.Bangumi,
        cookieCaptureTarget: CookieValidatorTarget.Bangumi,
      },
    ],
    [t],
  );

  const saveAccounts = async (accounts: any[]) => {
    await patch({ accounts });
    useBangumiOptionsStore.getState().update({ accounts });
    toast.success(t("thirdPartyConfig.success.saved"));
  };

  const saveHttp = async () => {
    await patch({
      maxConcurrency: tmpHttp.maxConcurrency,
      requestInterval: tmpHttp.requestInterval,
      userAgent: tmpHttp.userAgent,
      referer: tmpHttp.referer,
      headers: tmpHttp.headers,
    });
    toast.success(t<string>("thirdPartyConfig.success.saved"));
  };

  const tabs: ConfigFieldTab<BangumiConfigField>[] = useMemo(
    () => [
      {
        field: BangumiConfigField.OAuth,
        key: "oauth",
        title: t("thirdPartyConfig.bangumi.oauth.title") || "OAuth API",
        content: (
          <div className="space-y-4">
            {/* OAuth Status */}
            <div className="flex items-center gap-3">
              <span className="text-sm font-medium">
                {t("thirdPartyConfig.bangumi.oauth.status") || "Status"}:
              </span>
              {oauthStatus?.isAuthenticated ? (
                <Chip color="success" size="sm">
                  {t("thirdPartyConfig.bangumi.oauth.connected") || "Connected"}
                </Chip>
              ) : (
                <Chip color="default" size="sm">
                  {t("thirdPartyConfig.bangumi.oauth.notConnected") || "Not Connected"}
                </Chip>
              )}
              {oauthStatus?.isExpired && (
                <Chip color="warning" size="sm">
                  {t("thirdPartyConfig.bangumi.oauth.expired") || "Expired"}
                </Chip>
              )}
            </div>

            {/* User Profile Card */}
            {userProfile && (
              <div className="flex items-center gap-3 p-3 rounded-lg bg-default-100">
                {userProfile.avatar && (
                  <img
                    src={userProfile.avatar.small}
                    alt="avatar"
                    className="w-10 h-10 rounded-full"
                  />
                )}
                <div>
                  <div className="font-medium">{userProfile.nickname}</div>
                  <div className="text-sm text-default-500">
                    @{userProfile.username}
                  </div>
                </div>
              </div>
            )}

            <Divider />

            {/* Connect via OAuth */}
            <div>
              <p className="text-sm text-default-500 mb-2">
                {t("thirdPartyConfig.bangumi.oauth.connectDescription") ||
                  "Click to open Bangumi in your browser and authorize Bakabase to access your account."}
              </p>
              {!oauthStatus?.isAuthenticated ? (
                <Button
                  color="primary"
                  size="sm"
                  isLoading={loadingOAuth}
                  onPress={handleConnectBangumi}
                >
                  {t("thirdPartyConfig.bangumi.oauth.connectButton") ||
                    "Connect to Bangumi"}
                </Button>
              ) : (
                <Button
                  color="danger"
                  variant="flat"
                  size="sm"
                  isLoading={loadingOAuth}
                  onPress={handleDisconnect}
                >
                  {t("thirdPartyConfig.bangumi.oauth.disconnectButton") ||
                    "Disconnect"}
                </Button>
              )}
            </div>

            <Divider />

            {/* Manual Token Input */}
            <div>
              <p className="text-sm text-default-500 mb-2">
                {t("thirdPartyConfig.bangumi.oauth.manualTokenDescription") ||
                  "Or paste an access token manually. Get one from https://next.bgm.tv/demo/access-token"}
              </p>
              <div className="flex gap-2">
                <Input
                  size="sm"
                  placeholder="Paste access token..."
                  value={manualToken}
                  onValueChange={setManualToken}
                  type="password"
                  className="flex-1"
                />
                <Button
                  size="sm"
                  color="primary"
                  isLoading={loadingOAuth}
                  isDisabled={!manualToken.trim()}
                  onPress={handleManualToken}
                >
                  {t("thirdPartyConfig.action.save") || "Save"}
                </Button>
              </div>
            </div>
          </div>
        ),
      },
      {
        field: BangumiConfigField.Accounts,
        key: "accounts",
        title: t("resourceSource.config.tab.accounts"),
        content: (
          <AccountsPanel
            accounts={bangumiOptions?.accounts || []}
            fields={accountFields}
            onSave={saveAccounts}
          />
        ),
      },
      {
        field: BangumiConfigField.DataFetch,
        key: "http",
        title: t("thirdPartyConfig.group.dataFetch"),
        content: (
          <div className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <Input
                label={t<string>("thirdPartyConfig.label.maxConcurrency")}
                size="sm"
                type="number"
                value={String(tmpHttp.maxConcurrency || 1)}
                onValueChange={(v) =>
                  setTmpHttp({ ...tmpHttp, maxConcurrency: Number(v) || 1 })
                }
              />
              <Input
                label={t<string>("thirdPartyConfig.label.requestInterval")}
                size="sm"
                type="number"
                value={String(tmpHttp.requestInterval || 1000)}
                onValueChange={(v) =>
                  setTmpHttp({
                    ...tmpHttp,
                    requestInterval: Number(v) || 1000,
                  })
                }
              />
            </div>
            <div className="grid grid-cols-2 gap-4">
              <Input
                label={t<string>("thirdPartyConfig.label.userAgent")}
                size="sm"
                value={tmpHttp.userAgent || ""}
                onValueChange={(v) =>
                  setTmpHttp({ ...tmpHttp, userAgent: v })
                }
              />
              <Input
                label={t<string>("thirdPartyConfig.label.referer")}
                size="sm"
                value={tmpHttp.referer || ""}
                onValueChange={(v) =>
                  setTmpHttp({ ...tmpHttp, referer: v })
                }
              />
            </div>
            <Button color="primary" size="sm" onPress={saveHttp}>
              {t<string>("thirdPartyConfig.action.save")}
            </Button>
          </div>
        ),
      },
      {
        field: BangumiConfigField.MetadataSync,
        key: "metadata",
        title: t("resourceSource.config.tab.metadataSync"),
        content: <MetadataMappingPanel source={ResourceSource.Bangumi} />,
      },
      {
        field: BangumiConfigField.AutoSync,
        key: "autoSync",
        title: t("thirdPartyConfig.autoSync.tabTitle"),
        content: (
          <div className="space-y-4">
            <AutoSyncPanel
              autoSyncIntervalMinutes={(bangumiOptions as any)?.collectionSyncIntervalMinutes}
              onSave={(v) => patch({ collectionSyncIntervalMinutes: v ?? 0 } as any)}
            />
            <Button
              color="primary"
              size="sm"
              onPress={async () => {
                try {
                  const rsp = await fetch(toAbsoluteBackendUrl("/bangumi/collection/sync"), { method: "POST" });
                  if (rsp.ok) {
                    toast.success(t("thirdPartyConfig.success.saved"));
                  }
                } catch {
                  // ignore
                }
              }}
            >
              Sync Now
            </Button>
          </div>
        ),
      },
    ],
    [bangumiOptions, tmpHttp, accountFields, oauthStatus, userProfile, loadingOAuth, manualToken, t],
  );

  return <ConfigurableThirdPartyPanel fields={fields} tabs={tabs} />;
};

export interface BangumiConfigModalProps {
  onDestroyed?: () => void;
  onClose?: () => void;
  isOpen?: boolean;
  fields?: BangumiConfigField[] | "all";
}

export const BangumiConfigModal: FC<BangumiConfigModalProps> = ({
  onDestroyed,
  onClose,
  isOpen,
  fields,
}) => {
  const handleClose = onClose ?? onDestroyed;

  return (
    <ThirdPartyConfigModal isOpen={isOpen} title="Bangumi" onClose={handleClose}>
      <BangumiConfigPanel fields={fields} />
    </ThirdPartyConfigModal>
  );
};

const BangumiConfig = BangumiConfigModal;

export default BangumiConfig;
