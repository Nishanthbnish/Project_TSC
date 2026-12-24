"use client";

import Link from "next/link";
import { useParams } from "next/navigation";
import { Suspense, useState } from "react";
import { DemoBadge, errorMessage, MarketplaceShell, Notice, priceLines, quantity, useLoad, useSignedIn } from "@/components/marketplace/shared";
import { addToShortlist, getListing, getShortlists, saveListing } from "@/lib/marketplace";

export default function ListingPage() {
  return <Suspense fallback={<MarketplaceShell title="Listing">Loading listing…</MarketplaceShell>}><ListingDetail /></Suspense>;
}

function ListingDetail() {
  const { listingId } = useParams<{ listingId: string }>();
  const listing = useLoad(listingId, getListing);
  const signedIn = useSignedIn();
  const [message, setMessage] = useState("");
  const [error, setError] = useState("");
  const item = listing.data;

  async function run(action: () => Promise<unknown>, success: string) {
    setError("");
    setMessage("");
    try {
      await action();
      setMessage(success);
    } catch (caught) {
      setError(errorMessage(caught));
    }
  }

  return (
    <MarketplaceShell title={item?.title ?? "Listing"}>
      <Notice error={listing.error ?? error} message={message} />
      {listing.loading && <p role="status">Loading listing…</p>}
      {item && (
        <div className="panel market-card">
          <div className="market-muted">{item.reference} · {item.categoryName}</div>
          {item.isDemonstration && <DemoBadge />}
          {item.description && <p>{item.description}</p>}
          <dl>
            <div><dt>Product</dt><dd><Link href={`/catalog/${item.productId}`}>{item.productName}</Link> – {item.variantName}</dd></div>
            <div><dt>Supplier</dt><dd><Link href={`/marketplace/suppliers/${item.supplierId}`}>{item.supplierName}</Link></dd></div>
            <div><dt>Origin</dt><dd>{[item.originRegion, item.originCountry].filter(Boolean).join(", ")}</dd></div>
            <div><dt>Grade</dt><dd>{item.grade ?? "Not stated"}</dd></div>
            <div><dt>Listing mode</dt><dd>{item.listingMode === "MadeToOrder" ? "Made to order" : "In stock"}</dd></div>
            <div><dt>Minimum order</dt><dd>{quantity(item.minimumOrderQuantity, item.unitCode)}</dd></div>
            <div><dt>Maximum order</dt><dd>{item.maximumOrderQuantity === null ? "Not stated" : quantity(item.maximumOrderQuantity, item.unitCode)}</dd></div>
            <div><dt>Supply capacity</dt><dd>{quantity(item.supplyCapacity, item.unitCode)} ({item.capacityPeriod})</dd></div>
            <div><dt>Dispatch lead time</dt><dd>{item.dispatchLeadTimeDays} days</dd></div>
          </dl>
          <h2>Pricing</h2>
          {priceLines(item).length ? <ul>{priceLines(item).map(line => <li key={line}>{line}</li>)}</ul> : <p>Price on request</p>}
          <p className="market-muted">Listing details are supplied by the seller and are not an offer or a government verification.</p>
          {signedIn === true && <Actions listingId={item.id} run={run} />}
          {signedIn === false && <Link href="/login">Sign in to save this listing</Link>}
        </div>
      )}
    </MarketplaceShell>
  );
}

function Actions({ listingId, run }: { listingId: string; run: (action: () => Promise<unknown>, success: string) => Promise<void> }) {
  const shortlists = useLoad("shortlists", getShortlists);

  return (
    <div className="market-actions">
      <button type="button" className="btn btn-primary" onClick={() => void run(() => saveListing(listingId), "Listing saved.")}>Save listing</button>
      {shortlists.data?.length ? (
        <select aria-label="Add to shortlist" value="" onChange={event => { const id = event.target.value; if (id) void run(() => addToShortlist(id, listingId), "Added to shortlist."); }}>
          <option value="">Add to shortlist…</option>
          {shortlists.data.map(list => <option key={list.id} value={list.id}>{list.name}</option>)}
        </select>
      ) : <Link href="/marketplace/saved">Create a shortlist</Link>}
    </div>
  );
}
