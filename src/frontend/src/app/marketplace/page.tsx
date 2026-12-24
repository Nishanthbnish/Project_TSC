import type { Metadata } from "next";
import { Suspense } from "react";
import { MarketplaceSearch } from "@/components/marketplace/MarketplaceSearch";
import { MarketplaceShell } from "@/components/marketplace/shared";

export const metadata: Metadata = { title: "Marketplace" };

export default function MarketplacePage() {
  return (
    <MarketplaceShell title="Marketplace" lead="Search supplier listings. Nothing here places an order or a quotation request.">
      <Suspense fallback={<p role="status">Loading marketplace…</p>}>
        <MarketplaceSearch />
      </Suspense>
    </MarketplaceShell>
  );
}
