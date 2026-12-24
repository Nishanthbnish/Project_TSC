"use client";

import Link from "next/link";
import { useState } from "react";
import { DemoBadge, errorMessage, MarketplaceShell, Notice, useLoad } from "@/components/marketplace/shared";
import { searchSuppliers, type SupplierCard } from "@/lib/marketplace";

const loadSuppliers = (query: string) => searchSuppliers(query);

export default function SuppliersPage() {
  const [query, setQuery] = useState("");

  function apply(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const entries = [...new FormData(event.currentTarget)].flatMap(([key, value]) => String(value).trim() ? [[key, String(value).trim()]] : []);
    setQuery(new URLSearchParams(entries).toString());
  }

  return (
    <MarketplaceShell title="Supplier directory" lead="Suppliers currently eligible to publish on this platform. This is not a government certification.">
      <form className="market-save-search" onSubmit={apply}>
        <input name="q" aria-label="Supplier name" placeholder="Supplier name" maxLength={100} />
        <input name="country" aria-label="Country code" placeholder="Country (IN)" maxLength={2} />
        <button className="btn btn-primary" type="submit">Search</button>
      </form>
      <Results key={query} query={query} />
    </MarketplaceShell>
  );
}

function Results({ query }: { query: string }) {
  const first = useLoad(query, loadSuppliers);
  const [more, setMore] = useState<{ items: SupplierCard[]; cursor: string | null }>();
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  if (first.loading) return <p role="status">Loading suppliers…</p>;
  if (!first.data) return <><Notice error={first.error} /><button type="button" className="btn btn-secondary" onClick={first.reload}>Try again</button></>;

  const items = [...first.data.items, ...(more?.items ?? [])];
  const cursor = more ? more.cursor : first.data.nextCursor;

  async function loadMore(next: string) {
    setBusy(true);
    setError("");
    try {
      const page = await searchSuppliers(query, next);
      setMore(current => ({ items: [...(current?.items ?? []), ...page.items], cursor: page.nextCursor }));
    } catch (caught) {
      setError(errorMessage(caught));
    } finally {
      setBusy(false);
    }
  }

  return (
    <>
      <Notice error={error} />
      {items.length === 0 && <p role="status">No eligible suppliers match.</p>}
      <div className="market-results">
        {items.map(supplier => (
          <article className="panel market-card" key={supplier.id}>
            <div className="market-muted">{supplier.reference}</div>
            {supplier.isDemonstration && <DemoBadge />}
            <h2><Link href={`/marketplace/suppliers/${supplier.id}`}>{supplier.name}</Link></h2>
            <div>{[supplier.stateOrProvince, supplier.country].filter(Boolean).join(", ")}</div>
            <div>{supplier.businessRoles.join(", ")}</div>
            <div>{supplier.visibleListingCount} listings visible to you</div>
          </article>
        ))}
      </div>
      {cursor && <button type="button" className="btn btn-secondary market-more" disabled={busy} onClick={() => void loadMore(cursor)}>Load more</button>}
    </>
  );
}
