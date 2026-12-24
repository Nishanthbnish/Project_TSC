"use client";

import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { useState } from "react";
import { getCatalogCategories } from "@/lib/api";
import { currencies, saveListing, saveSearch, searchKeys, searchListings, units, type ListingCard } from "@/lib/marketplace";
import { errorMessage, ListingSummary, Notice, useLoad, useSignedIn } from "./shared";

type Category = { id: string; name: string };
const loadCategories = () => getCatalogCategories(true) as Promise<Category[]>;
const loadListings = (query: string) => searchListings(query);

export function MarketplaceSearch() {
  const params = useSearchParams();
  const router = useRouter();
  const criteria = Object.fromEntries(searchKeys.flatMap(key => { const value = params.get(key); return value ? [[key, value]] : []; }));
  const query = new URLSearchParams(criteria).toString();
  const [selected, setSelected] = useState<string[]>([]);

  const toggle = (id: string) => setSelected(current => current.includes(id) ? current.filter(item => item !== id) : current.length < 5 ? [...current, id] : current);

  function apply(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const entries = [...new FormData(event.currentTarget)].flatMap(([key, value]) => String(value).trim() ? [[key, String(value).trim()]] : []);
    router.push(`/marketplace?${new URLSearchParams(entries)}`);
  }

  return (
    <div className="market-layout">
      <Filters key={query} values={criteria} onSubmit={apply} />
      <section aria-label="Search results">
        {selected.length > 0 && (
          <div className="market-compare" role="status">
            {selected.length} selected (2–5 to compare)
            {selected.length >= 2 && <Link className="btn btn-primary" href={`/marketplace/compare?${new URLSearchParams(selected.map(id => ["id", id]))}`}>Compare</Link>}
            <button type="button" className="btn btn-secondary" onClick={() => setSelected([])}>Clear selection</button>
          </div>
        )}
        <Results key={query} query={query} criteria={criteria} selected={selected} onToggle={toggle} />
      </section>
    </div>
  );
}

function Filters({ values, onSubmit }: { values: Record<string, string>; onSubmit: (event: React.FormEvent<HTMLFormElement>) => void }) {
  const categories = useLoad("categories", loadCategories);
  const field = (name: string, label: string, props: React.InputHTMLAttributes<HTMLInputElement> = {}) => (
    <div className="field"><label htmlFor={`filter-${name}`}>{label}</label><input id={`filter-${name}`} name={name} defaultValue={values[name]} {...props} /></div>
  );
  const select = (name: string, label: string, options: [string, string][]) => (
    <div className="field">
      <label htmlFor={`filter-${name}`}>{label}</label>
      {/* Remount when options arrive so the URL value is selected. */}
      <select key={options.length} id={`filter-${name}`} name={name} defaultValue={values[name] ?? ""}>
        {options.map(([value, text]) => <option key={value} value={value}>{text}</option>)}
      </select>
    </div>
  );

  return (
    <form className="panel market-filters" onSubmit={onSubmit} aria-label="Listing filters">
      {/* Filters set by links (supplier, product) survive a resubmit. */}
      {values.supplierId && <input type="hidden" name="supplierId" value={values.supplierId} />}
      {values.productId && <input type="hidden" name="productId" value={values.productId} />}
      {field("q", "Keyword", { maxLength: 100, placeholder: "Product, alias or listing reference" })}
      {select("categoryId", categories.error ? "Category (unavailable)" : "Category", [["", "All categories"], ...(categories.data ?? []).map(item => [item.id, item.name] as [string, string])])}
      {field("originCountry", "Origin country code", { maxLength: 2, minLength: 2, placeholder: "IN" })}
      {field("originRegion", "Origin region", { maxLength: 100 })}
      {field("grade", "Grade", { maxLength: 64 })}
      {select("listingMode", "Listing mode", [["", "Any"], ["InStock", "In stock"], ["MadeToOrder", "Made to order"]])}
      {select("unitId", "Unit (needed for price and MOQ)", [["", "Any"], ...units.map(unit => [unit.id, unit.code] as [string, string])])}
      {field("maxMoq", "Maximum MOQ", { type: "number", min: 0, step: "any" })}
      {select("currency", "Currency (needed for price)", [["", "Any"], ...currencies.map(code => [code, code] as [string, string])])}
      {field("minPrice", "Minimum unit price", { type: "number", min: 0, step: "any" })}
      {field("maxPrice", "Maximum unit price", { type: "number", min: 0, step: "any" })}
      {field("maxLeadTimeDays", "Maximum dispatch days", { type: "number", min: 0, max: 3650 })}
      {select("sort", "Sort by", [["", "Best match"], ["newest", "Newest"], ["leadTime", "Fastest dispatch"], ["moq", "Lowest MOQ"], ["priceAsc", "Price: low to high"], ["priceDesc", "Price: high to low"]])}
      <div className="market-actions"><button className="btn btn-primary" type="submit">Search</button><Link className="btn btn-secondary" href="/marketplace">Reset</Link></div>
    </form>
  );
}

function Results({ query, criteria, selected, onToggle }: { query: string; criteria: Record<string, string>; selected: string[]; onToggle: (id: string) => void }) {
  const signedIn = useSignedIn();
  const first = useLoad(query, loadListings);
  const [more, setMore] = useState<{ items: ListingCard[]; cursor: string | null }>();
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [searchName, setSearchName] = useState("");

  async function run(action: () => Promise<unknown>, success = "") {
    setError("");
    setMessage("");
    setBusy(true);
    try {
      await action();
      setMessage(success);
    } catch (caught) {
      setError(errorMessage(caught));
    } finally {
      setBusy(false);
    }
  }

  if (first.loading) return <div className="panel market-card" role="status">Loading listings…</div>;
  if (!first.data) return <div className="panel market-card"><Notice error={first.error} /><button type="button" className="btn btn-secondary" onClick={first.reload}>Try again</button></div>;

  const items = [...first.data.items, ...(more?.items ?? [])];
  const cursor = more ? more.cursor : first.data.nextCursor;
  const facets = first.data.facets;
  const facetLink = (key: string, value: string) => `/marketplace?${new URLSearchParams({ ...criteria, [key]: value })}`;

  return (
    <>
      <Notice error={error} message={message} />
      {facets && items.length > 0 && (
        <div className="market-facets" aria-label="Refine results">
          {([["categoryId", facets.categories], ["originCountry", facets.origins], ["listingMode", facets.listingModes]] as const).flatMap(([key, values]) =>
            values.map(facet => <Link key={`${key}-${facet.value}`} href={facetLink(key, facet.value)}>{facet.label === "MadeToOrder" ? "Made to order" : facet.label === "InStock" ? "In stock" : facet.label} ({facet.count})</Link>))}
        </div>
      )}
      {signedIn && (
        <form className="market-save-search" onSubmit={event => { event.preventDefault(); void run(async () => { await saveSearch(searchName.trim(), criteria); setSearchName(""); }, "Search saved."); }}>
          <input aria-label="Saved search name" placeholder="Name this search" maxLength={100} required value={searchName} onChange={event => setSearchName(event.target.value)} />
          <button className="btn btn-secondary" type="submit" disabled={busy}>Save search</button>
        </form>
      )}
      {items.length === 0 && <div className="panel market-card" role="status">No listings match these filters. Listings appear only when an eligible supplier publishes them.</div>}
      <div className="market-results">
        {items.map(listing => (
          <ListingSummary key={listing.id} listing={listing}>
            <label><input type="checkbox" checked={selected.includes(listing.id)} disabled={!selected.includes(listing.id) && selected.length >= 5} onChange={() => onToggle(listing.id)} /> Compare</label>
            {signedIn === true && <button type="button" className="btn btn-secondary" disabled={busy} onClick={() => void run(() => saveListing(listing.id), `Saved ${listing.title}.`)}>Save</button>}
            {signedIn === false && <Link href="/login">Sign in to save</Link>}
          </ListingSummary>
        ))}
      </div>
      {cursor && (
        <button type="button" className="btn btn-secondary market-more" disabled={busy} onClick={() => void run(async () => {
          const page = await searchListings(query, cursor);
          setMore(current => ({ items: [...(current?.items ?? []), ...page.items], cursor: page.nextCursor }));
        })}>Load more</button>
      )}
    </>
  );
}
