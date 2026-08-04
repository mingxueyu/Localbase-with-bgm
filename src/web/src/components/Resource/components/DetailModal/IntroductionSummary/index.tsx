"use client";

import type { Resource } from "@/core/models/Resource";

import React, { useMemo, useState } from "react";
import { useTranslation } from "react-i18next";
import { EditOutlined, FileTextOutlined } from "@ant-design/icons";
import { Drawer, DrawerBody, DrawerContent, DrawerHeader } from "@heroui/react";

import { isNonEmptyValue } from "@/core/models/Resource";
import { PropertyPool, ReservedProperty } from "@/sdk/constants";
import { Button, Card, CardBody, Textarea } from "@/components/bakaui";
import BApi from "@/sdk/BApi";
import { serializeStandardValue } from "@/components/StandardValue";
import { StandardValueType } from "@/sdk/constants";

interface Props {
  resource: Resource;
  onReload?: () => void;
}

const MAX_SUMMARY_LENGTH = 100;

// The Introduction value originates from untrusted third parties (Bangumi/DLsite/ExHentai
// descriptions, local .nfo files, ...) and may contain arbitrary HTML. Render it through a
// strict allow-list so a poisoned description cannot run script in the app's origin — which
// would otherwise reach the unauthenticated local API (arbitrary file read / process launch).
const SAFE_TAGS = new Set([
  "A", "B", "I", "EM", "STRONG", "P", "BR", "UL", "OL", "LI", "IMG", "BLOCKQUOTE",
  "CODE", "PRE", "SPAN", "H1", "H2", "H3", "H4", "H5", "H6", "HR", "DIV", "SUB", "SUP",
]);
const DROP_TAGS = new Set([
  "SCRIPT", "STYLE", "IFRAME", "OBJECT", "EMBED", "LINK", "META", "FORM", "INPUT",
  "BUTTON", "TEXTAREA", "SELECT", "OPTION", "BASE", "AUDIO", "VIDEO", "SOURCE",
]);

function sanitizeHtml(html: string): string {
  if (typeof DOMParser === "undefined") return "";

  const doc = new DOMParser().parseFromString(html, "text/html");
  // A <frameset> document has no <body> (doc.body is null) — treat it as empty
  // instead of crashing on doc.body.innerHTML.
  const body = doc.body;

  if (!body) return "";

  const walk = (node: Node): void => {
    // Deep-first: children first, then the element itself.
    [...node.childNodes].forEach((child) => walk(child));
    if (node.nodeType !== Node.ELEMENT_NODE) return;

    const el = node as HTMLElement;
    const tag = el.tagName;

    if (DROP_TAGS.has(tag)) {
      el.remove();
      return;
    }

    if (!SAFE_TAGS.has(tag)) {
      // Unknown tag: unwrap, keeping the (already sanitized) children.
      const parent = el.parentNode;
      if (parent) {
        while (el.firstChild) parent.insertBefore(el.firstChild, el);
        parent.removeChild(el);
      }
      return;
    }

    [...el.attributes].forEach((attr) => {
      const name = attr.name.toLowerCase();
      const value = attr.value;
      let safe = false;
      if (name === "href" && tag === "A") safe = !/^\s*javascript:/i.test(value);
      else if (name === "src" && tag === "IMG") safe = /^https?:/i.test(value);
      else if (name === "alt" || name === "title") safe = true;
      else if (name === "colspan" || name === "rowspan" || name === "start" || name === "value") safe = true;
      if (!safe) el.removeAttribute(attr.name);
    });
  };

  walk(body);
  return body.innerHTML;
}

const IntroductionSummary = ({ resource, onReload }: Props) => {
  const { t } = useTranslation();
  const [isDrawerOpen, setIsDrawerOpen] = useState(false);
  const [isEditing, setIsEditing] = useState(false);
  const [editValue, setEditValue] = useState("");
  const [isSaving, setIsSaving] = useState(false);

  const introduction = useMemo(() => {
    const reservedProps = resource.properties?.[PropertyPool.Reserved];

    if (!reservedProps) return null;

    const introProperty = reservedProps[ReservedProperty.Introduction];

    if (!introProperty?.values?.length) return null;

    // `values` has one entry per scope, including empty ones; the highest-priority scope can be
    // empty (e.g. a Manual-scope row from editing Rating/Cover) and would hide an enhancer value.
    const value = introProperty.values.find((v) =>
      isNonEmptyValue(v?.aliasAppliedBizValue ?? v?.bizValue),
    );

    return (value?.bizValue as string) ?? null;
  }, [resource]);

  const handleOpenDrawer = () => {
    setEditValue(introduction || "");
    setIsDrawerOpen(true);
  };

  const handleSave = async () => {
    setIsSaving(true);
    try {
      const serializedValue = editValue.trim()
        ? serializeStandardValue(editValue, StandardValueType.String)
        : undefined;

      await BApi.resource.putResourcePropertyValue(resource.id, {
        value: serializedValue,
        isCustomProperty: false,
        propertyId: ReservedProperty.Introduction,
      });
      setIsEditing(false);
      onReload?.();
    } finally {
      setIsSaving(false);
    }
  };

  const hasIntroduction = !!introduction;
  // Sanitize once for all render paths — never inject the raw third-party value.
  const safeIntroduction = introduction ? sanitizeHtml(introduction) : null;
  // Strip HTML tags to get plain text length for truncation check
  const plainTextIntroduction = safeIntroduction?.replace(/<[^>]*>/g, "") ?? null;
  const isTruncated = !!plainTextIntroduction && plainTextIntroduction.length > MAX_SUMMARY_LENGTH;

  return (
    <>
      <Card
        isPressable
        className="w-full cursor-pointer hover:bg-default-100 transition-colors"
        onPress={handleOpenDrawer}
      >
        <CardBody className="py-2 px-3">
          <div className="flex items-start gap-2">
            {/* <FileTextOutlined className="text-default-500 mt-0.5 flex-shrink-0" /> */}
            <div className="flex-1 min-w-0">
              {hasIntroduction ? (
                <>
                  <div
                    dangerouslySetInnerHTML={{ __html: safeIntroduction ?? "" }}
                    className="text-sm text-default-600 line-clamp-2"
                  />
                  {isTruncated && (
                    <p className="text-xs text-primary mt-1">
                      {t("resource.tip.clickToViewFullIntroduction")}
                    </p>
                  )}
                </>
              ) : (
                <p className="text-sm text-default-400 italic">
                  {t("resource.tip.clickToAddIntroduction")}
                </p>
              )}
            </div>
          </div>
        </CardBody>
      </Card>

      <Drawer
        isOpen={isDrawerOpen}
        placement="right"
        size="lg"
        onClose={() => {
          setIsDrawerOpen(false);
          setIsEditing(false);
        }}
      >
        <DrawerContent>
          <DrawerHeader>
            <div className="flex items-center gap-2">
              <FileTextOutlined />
              {t("common.label.introduction")}
            </div>
          </DrawerHeader>
          <DrawerBody>
            {isEditing ? (
              <div className="flex flex-col gap-4 h-full">
                <Textarea
                  className="flex-1"
                  minRows={10}
                  placeholder={t<string>("resource.placeholder.enterIntroduction")}
                  value={editValue}
                  onValueChange={setEditValue}
                />
                <div className="flex gap-2 justify-end">
                  <Button
                    variant="light"
                    onPress={() => {
                      setIsEditing(false);
                      setEditValue(introduction || "");
                    }}
                  >
                    {t("common.action.cancel")}
                  </Button>
                  <Button color="primary" isLoading={isSaving} onPress={handleSave}>
                    {t("common.action.save")}
                  </Button>
                </div>
              </div>
            ) : (
              <div className="flex flex-col h-full">
                <div
                  dangerouslySetInnerHTML={{ __html: safeIntroduction ?? "" }}
                  className="flex-1 text-default-700"
                />
                <div className="flex justify-end pt-4">
                  <Button
                    color="primary"
                    startContent={<EditOutlined />}
                    variant="flat"
                    onPress={() => {
                      setEditValue(introduction || "");
                      setIsEditing(true);
                    }}
                  >
                    {t("common.action.edit")}
                  </Button>
                </div>
              </div>
            )}
          </DrawerBody>
        </DrawerContent>
      </Drawer>
    </>
  );
};

IntroductionSummary.displayName = "IntroductionSummary";

export default IntroductionSummary;
