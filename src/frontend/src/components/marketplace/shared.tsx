"use client";

import Link from "next/link";
import { useEffect, useState } from "react";
import { PublicFooter } from "@/components/PublicFooter";
import { PublicHeader } from "@/components/PublicHeader";
import { getSession } from "@/lib/api";
import type { ListingCard } from "@/lib/marketplace";
import { GlobalSearch } from "./GlobalSearch";

export const errorMessage = (error: unknown) => (error instanceof Error ? error.message : "Something went wrong.");

/** `load` must be a stable (module-level) function; a new `key` or `reload()` fetches again. */
export function useLoad<T>(key: string, load: (key: string) => Promise<T>) {
  const [state, setState] = useState<{ key?: string; data?: T; error?: string }>({});
  const [version, setVersion] = useState(0);

  useEffect(() => {
    let cancelled = false;
    load(key).then(
      data => { if (!cancelled) setState({ key, data }); },
      error => { if (!cancelled) setState({ key, error: errorMessage(error) }); },
    );
    return () => { cancelled = true; };
  }, [key, load, version]);

  const current = state.key === key;
  return { data: current ? state.data : undefined, error: current ? state.error : undefined, loading: !current, reload: () => setVersion(value => value + 1) };
}

/** undefined while the session is being checked. */
export function useSignedIn() {
  const [signedIn, setSignedIn] = useState<boolean>();
  useEffect(() => { void getSession().then(session => setSignedIn(Boolean(session))); }, []);
  return signedIn;
}

export function MarketplaceShell({ title, lead, children }: { title: string; lead?: string; children: React.ReactNode }) {
  return (
    <div className="site-shell">
      <PublicHeader />
      <main className="container-wide market">
        <div className="market-bar">
          <nav aria-label="Marketplace">
            <Link href="/marketplace">Listings</Link>
            <Link href="/marketplace/suppliers">Suppliers</Link>
            <Link href="/marketplace/saved">Saved</Link>
          </nav>
          <GlobalSearch />
        </div>
        <h1>{title}</h1>
        {lead && <p className="market-muted">{lead}</p>}
        {children}
      </main>
      <PublicFooter />
    </div>
  );
}

export function Notice({ error, message }: { error?: string; message?: string }) {
  return (
    <>
      {error && <div className="demo-note" role="alert">{error}</div>}
      {message && <div className="market-success" role="status">{message}</div>}
    </>
  );
}

const number = new Intl.NumberFormat("en-IN", { maximumFractionDigits: 6 });
export const quantity = (value: number, unit: string) => `${number.format(value)} ${unit}`;

export function priceLines(listing: ListingCard) {
  return listing.prices
    .filter(price => price.unitPrice !== null)
    .map(price => `${price.currencyCode} ${number.format(price.unitPrice!)} / ${listing.unitCode} from ${quantity(price.minimumQuantity, listing.unitCode)}${price.taxIncluded ? " (tax included)" : ""}`);
}

export const DemoBadge = () => <span className="market-demo">Demonstration data – fictional</span>;

export function ListingSummary({ listing, children }: { listing: ListingCard; children?: React.ReactNode }) {
  const prices = priceLines(listing);
  return (
    <article className="panel market-card">
      <div className="market-muted">{listing.reference} · {listing.categoryName}</div>
      {listing.isDemonstration && <DemoBadge />}
      <h2><Link href={`/marketplace/listings/${listing.id}`}>{listing.title}</Link></h2>
      <div>{listing.productName} – {listing.variantName}{listing.grade ? ` · Grade ${listing.grade}` : ""}</div>
      <div><Link href={`/marketplace/suppliers/${listing.supplierId}`}>{listing.supplierName}</Link></div>
      <dl>
        <div><dt>Origin</dt><dd>{[listing.originRegion, listing.originCountry].filter(Boolean).join(", ")}</dd></div>
        <div><dt>Minimum order</dt><dd>{quantity(listing.minimumOrderQuantity, listing.unitCode)}</dd></div>
        <div><dt>Dispatch</dt><dd>{listing.dispatchLeadTimeDays} days</dd></div>
        <div><dt>Mode</dt><dd>{listing.listingMode === "MadeToOrder" ? "Made to order" : "In stock"}</dd></div>
      </dl>
      <strong>{prices.join("; ") || "Price on request"}</strong>
      {children && <div className="market-actions">{children}</div>}
    </article>
  );
}
