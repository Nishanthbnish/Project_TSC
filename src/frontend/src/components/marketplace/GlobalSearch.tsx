"use client";

import Link from "next/link";
import { useState } from "react";
import { globalSearch, type SearchHit } from "@/lib/marketplace";

function target(hit: SearchHit) {
  switch (hit.type) {
    case "Listing": return `/marketplace/listings/${hit.id}`;
    case "Supplier": return `/marketplace/suppliers/${hit.id}`;
    case "Product": return `/catalog/${hit.id}`;
    case "Category": return `/marketplace?categoryId=${hit.id}`;
    case "VerificationApplication": return "/dashboard/verification";
    default: return "/dashboard/supplier";
  }
}

export function GlobalSearch() {
  const [term, setTerm] = useState("");
  const [hits, setHits] = useState<SearchHit[]>();
  const [error, setError] = useState("");

  async function submit(event: React.FormEvent) {
    event.preventDefault();
    setError("");
    try {
      setHits((await globalSearch(term.trim())).items);
    } catch (caught) {
      setHits(undefined);
      setError(caught instanceof Error ? caught.message : "Search failed.");
    }
  }

  const close = () => { setHits(undefined); setError(""); };

  return (
    <form className="global-search" role="search" onSubmit={submit} onKeyDown={event => { if (event.key === "Escape") close(); }}>
      <input type="search" aria-label="Global search" placeholder="Search listings, suppliers, products or a reference" minLength={2} maxLength={100} required
        value={term} onChange={event => { setTerm(event.target.value); close(); }} />
      {(hits || error) && (
        <div className="panel global-search-results">
          {error && <div role="alert">{error}</div>}
          {hits?.length === 0 && <div role="status">No matches.</div>}
          {hits?.map(hit => (
            <Link key={`${hit.type}-${hit.id}`} href={target(hit)} onClick={close}>
              <span>{hit.label}</span>
              <small>{hit.type}{hit.reference ? ` · ${hit.reference}` : ""}</small>
            </Link>
          ))}
        </div>
      )}
    </form>
  );
}
