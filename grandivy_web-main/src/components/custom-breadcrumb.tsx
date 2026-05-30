"use client";

import React from "react";
import { usePathname } from "next/navigation";
import {
  Breadcrumb,
  BreadcrumbItem,
  BreadcrumbLink,
  BreadcrumbList,
  BreadcrumbSeparator,
} from "@/components/ui/breadcrumb";
import { cn } from "@/lib/utils";

export interface BreadcrumbItem {
  label: string;
  href: string;
}

interface CustomBreadcrumbProps
  extends React.ComponentPropsWithoutRef<typeof Breadcrumb> {
  isShow?: boolean;
  items?: BreadcrumbItem[];
  homeLabel?: string;
  homeHref?: string;
  separator?: React.ReactNode;
  capitalizeLabels?: boolean;
  maxItems?: number;
}

export function CustomBreadcrumb({
  isShow = false,
  items,
  homeLabel = "Home",
  homeHref = "/",
  separator,
  capitalizeLabels = false,
  maxItems,
  className,
  ...props
}: CustomBreadcrumbProps) {
  const pathname = usePathname();
  const pathSegments = pathname.split("/").filter(Boolean);

  const breadcrumbItems =
    items ||
    pathSegments.map((segment, index) => ({
      label: segment,
      href: `/${pathSegments.slice(0, index + 1).join("/")}`,
    }));

  const visibleItems = maxItems
    ? breadcrumbItems.slice(-maxItems)
    : breadcrumbItems;

  const formatLabel = (label: string) => {
    const formatted = label.replace(/-/g, " ");
    return capitalizeLabels
      ? formatted.charAt(0).toUpperCase() + formatted.slice(1)
      : formatted;
  };

  return (
    <Breadcrumb
      className={cn(
        "mb-4  px-4 py-2 bg-[#fff] rounded-xl max-w-[380px]",
        !isShow && "hidden",
        className
      )}
      {...props}
    >
      <BreadcrumbList>
        <BreadcrumbItem>
          <BreadcrumbLink href={homeHref}>{homeLabel}</BreadcrumbLink>
        </BreadcrumbItem>
        {visibleItems.map((item, index) => (
          <React.Fragment key={item.href}>
            <BreadcrumbSeparator>{separator}</BreadcrumbSeparator>
            <BreadcrumbItem>
              {index === visibleItems.length - 1 ? (
                <span className="font-medium capitalize">
                  {formatLabel(item.label)}
                </span>
              ) : (
                <BreadcrumbLink href={item.href} className="capitalize">
                  {formatLabel(item.label)}
                </BreadcrumbLink>
              )}
            </BreadcrumbItem>
          </React.Fragment>
        ))}
      </BreadcrumbList>
    </Breadcrumb>
  );
}
