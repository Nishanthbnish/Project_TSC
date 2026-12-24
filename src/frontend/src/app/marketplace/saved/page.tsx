"use client";

import Link from "next/link";
import { useState } from "react";
import { DemoBadge, errorMessage, MarketplaceShell, Notice, useLoad, useSignedIn } from "@/components/marketplace/shared";
import {
  createShortlist, deleteSavedSearch, deleteShortlist, getSavedListings, getSavedSearches, getSavedSuppliers, getShortlists,
  removeFromShortlist, removeSavedListing, removeSavedSupplier, type SavedListing,
} from "@/lib/marketplace";

const loadSaved = async () => {
  const [listings, suppliers, shortlists, searches] = await Promise.all([getSavedListings(), getSavedSuppliers(), getShortlists(), getSavedSearches()]);
  return { listings, suppliers, shortlists, searches };
};

export default function SavedPage() {
  const signedIn = useSignedIn();

  return (
    <MarketplaceShell title="Saved items" lead="Private to your account. Availability is checked every time you open this page.">
      {signedIn === undefined && <p role="status">Checking your session…</p>}
      {signedIn === false && <p>You need to <Link href="/login">sign in</Link> to see saved items.</p>}
      {signedIn && <SavedContent />}
    </MarketplaceShell>
  );
}

function SavedContent() {
  const saved = useLoad("saved", loadSaved);
  const [name, setName] = useState("");
  const [error, setError] = useState("");

  async function run(action: () => Promise<unknown>) {
    setError("");
    try {
      await action();
      saved.reload();
    } catch (caught) {
      setError(errorMessage(caught));
    }
  }

  const data = saved.data;
  if (!data) return saved.error ? <Notice error={saved.error} /> : <p role="status">Loading saved items…</p>;

  const listingRow = (item: SavedListing, remove: () => Promise<unknown>) => (
    <li key={item.listingId}>
      {item.listing ? <Link href={`/marketplace/listings/${item.listingId}`}>{item.listing.title} · {item.listing.supplierName}</Link> : <span className="market-muted">Listing no longer available</span>}
      {item.listing?.isDemonstration && <DemoBadge />}
      <button type="button" className="btn btn-secondary" onClick={() => void run(remove)}>Remove</button>
    </li>
  );

  return (
    <>
      <Notice error={error} />
      <section className="panel market-card">
        <h2>Listings</h2>
        {data.listings.length === 0 && <p>No saved listings.</p>}
        <ul className="market-list">{data.listings.map(item => listingRow(item, () => removeSavedListing(item.listingId)))}</ul>
      </section>

      <section className="panel market-card">
        <h2>Suppliers</h2>
        {data.suppliers.length === 0 && <p>No saved suppliers.</p>}
        <ul className="market-list">
          {data.suppliers.map(item => (
            <li key={item.supplierId}>
              {item.supplier ? <Link href={`/marketplace/suppliers/${item.supplierId}`}>{item.supplier.name}</Link> : <span className="market-muted">Supplier no longer available</span>}
              {item.supplier?.isDemonstration && <DemoBadge />}
              <button type="button" className="btn btn-secondary" onClick={() => void run(() => removeSavedSupplier(item.supplierId))}>Remove</button>
            </li>
          ))}
        </ul>
      </section>

      <section className="panel market-card">
        <h2>Shortlists</h2>
        <form className="market-save-search" onSubmit={event => { event.preventDefault(); void run(async () => { await createShortlist(name.trim()); setName(""); }); }}>
          <input aria-label="Shortlist name" placeholder="New shortlist name" maxLength={100} required value={name} onChange={event => setName(event.target.value)} />
          <button type="submit" className="btn btn-primary">Create shortlist</button>
        </form>
        {data.shortlists.map(list => (
          <div key={list.id}>
            <div className="market-actions">
              <h3>{list.name}</h3>
              <button type="button" className="btn btn-secondary" onClick={() => { if (window.confirm(`Delete shortlist "${list.name}"?`)) void run(() => deleteShortlist(list.id)); }}>Delete shortlist</button>
            </div>
            {list.items.length === 0 && <p className="market-muted">Empty. Add listings from a listing page.</p>}
            <ul className="market-list">{list.items.map(item => listingRow(item, () => removeFromShortlist(list.id, item.listingId)))}</ul>
          </div>
        ))}
      </section>

      <section className="panel market-card">
        <h2>Searches</h2>
        {data.searches.length === 0 && <p>No saved searches.</p>}
        <ul className="market-list">
          {data.searches.map(search => {
            const query = new URLSearchParams(Object.entries(search.criteria).flatMap(([key, value]) => [value].flat().flatMap(item => item === null || item === "" ? [] : [[key, String(item)]])));
            return (
              <li key={search.id}>
                <Link href={`/marketplace?${query}`}>{search.name}</Link>
                <button type="button" className="btn btn-secondary" onClick={() => void run(() => deleteSavedSearch(search.id))}>Remove</button>
              </li>
            );
          })}
        </ul>
      </section>
    </>
  );
}
