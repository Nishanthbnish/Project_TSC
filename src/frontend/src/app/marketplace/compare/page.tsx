"use client";

import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { Suspense } from "react";
import { DemoBadge, MarketplaceShell, Notice, priceLines, quantity, useLoad } from "@/components/marketplace/shared";
import { compareListings, type ListingCard } from "@/lib/marketplace";

const loadComparison = (ids: string) => compareListings(ids.split(",").filter(Boolean));

const rows: [string, (item: ListingCard) => string][] = [
  ["Reference", item => item.reference],
  ["Supplier", item => item.supplierName],
  ["Product", item => `${item.productName} – ${item.variantName}`],
  ["Grade", item => item.grade ?? "Not stated"],
  ["Origin", item => [item.originRegion, item.originCountry].filter(Boolean).join(", ")],
  ["Mode", item => item.listingMode === "MadeToOrder" ? "Made to order" : "In stock"],
  ["Minimum order", item => quantity(item.minimumOrderQuantity, item.unitCode)],
  ["Supply capacity", item => `${quantity(item.supplyCapacity, item.unitCode)} (${item.capacityPeriod})`],
  ["Dispatch days", item => String(item.dispatchLeadTimeDays)],
  ["Price", item => priceLines(item).join("; ") || "Price on request"],
];

export default function ComparePage() {
  return <Suspense fallback={<MarketplaceShell title="Compare listings">Loading comparison…</MarketplaceShell>}><Comparison /></Suspense>;
}

function Comparison() {
  const ids = useSearchParams().getAll("id").join(",");
  const result = useLoad(ids, loadComparison);

  return (
    <MarketplaceShell title="Compare listings" lead="Values are shown as listed. No unit or currency conversion is applied.">
      <Notice error={result.error} />
      {result.loading && <p role="status">Loading comparison…</p>}
      {result.data && result.data.unavailableCount > 0 && <Notice message={`${result.data.unavailableCount} selected listing(s) are no longer available to you.`} />}
      {result.data && result.data.items.length > 0 && (
        <div className="panel table-wrap">
          <table>
            <thead><tr><th scope="col">Attribute</th>{result.data.items.map(item => <th scope="col" key={item.id}><Link href={`/marketplace/listings/${item.id}`}>{item.title}</Link>{item.isDemonstration && <><br /><DemoBadge /></>}</th>)}</tr></thead>
            <tbody>{rows.map(([label, value]) => <tr key={label}><th scope="row">{label}</th>{result.data!.items.map(item => <td key={item.id}>{value(item)}</td>)}</tr>)}</tbody>
          </table>
        </div>
      )}
      <p><Link href="/marketplace">Back to listings</Link></p>
    </MarketplaceShell>
  );
}
