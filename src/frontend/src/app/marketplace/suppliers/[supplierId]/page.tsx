"use client";

import Link from "next/link";
import { useParams } from "next/navigation";
import { Suspense, useState } from "react";
import { DemoBadge, errorMessage, ListingSummary, MarketplaceShell, Notice, useLoad, useSignedIn } from "@/components/marketplace/shared";
import { getSupplier, saveSupplier, searchListings } from "@/lib/marketplace";

const loadListings = (supplierId: string) => searchListings(new URLSearchParams({ supplierId, pageSize: "6" }).toString());

export default function SupplierPage() {
  return <Suspense fallback={<MarketplaceShell title="Supplier">Loading supplier…</MarketplaceShell>}><SupplierProfile /></Suspense>;
}

function SupplierProfile() {
  const { supplierId } = useParams<{ supplierId: string }>();
  const supplier = useLoad(supplierId, getSupplier);
  const listings = useLoad(supplierId, loadListings);
  const signedIn = useSignedIn();
  const [message, setMessage] = useState("");
  const [error, setError] = useState("");
  const item = supplier.data;

  async function save() {
    setError("");
    setMessage("");
    try {
      await saveSupplier(supplierId);
      setMessage("Supplier saved.");
    } catch (caught) {
      setError(errorMessage(caught));
    }
  }

  return (
    <MarketplaceShell title={item?.name ?? "Supplier"}>
      <Notice error={supplier.error ?? error} message={message} />
      {supplier.loading && <p role="status">Loading supplier…</p>}
      {item && (
        <>
          <div className="panel market-card">
            <div className="market-muted">{item.reference}</div>
            {item.isDemonstration && <DemoBadge />}
            <div>{[item.stateOrProvince, item.country].filter(Boolean).join(", ")} · {item.businessRoles.join(", ")}</div>
            {item.description && <p>{item.description}</p>}
            {/* Only web URLs are linked; supplier-provided values may use other schemes. */}
            {item.website && (/^https?:\/\//i.test(item.website) ? <a href={item.website} rel="noopener noreferrer nofollow" target="_blank">{item.website}</a> : <span>{item.website}</span>)}
            <div className="market-actions">
              {signedIn === true && <button type="button" className="btn btn-primary" onClick={() => void save()}>Save supplier</button>}
              {signedIn === false && <Link href="/login">Sign in to save this supplier</Link>}
              <Link className="btn btn-secondary" href={`/marketplace?supplierId=${item.id}`}>All {item.visibleListingCount} listings</Link>
            </div>
          </div>
          <h2>Latest listings</h2>
          <Notice error={listings.error} />
          {listings.loading && <p role="status">Loading listings…</p>}
          {listings.data?.items.length === 0 && <p role="status">No listings are visible to you.</p>}
          <div className="market-results">{listings.data?.items.map(listing => <ListingSummary key={listing.id} listing={listing} />)}</div>
        </>
      )}
    </MarketplaceShell>
  );
}
