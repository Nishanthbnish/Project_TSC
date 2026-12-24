"use client";

import Link from "next/link";
import { Suspense, useEffect, useState } from "react";
import { useParams } from "next/navigation";
import { getCatalogProduct } from "@/lib/api";

type Variant = { id: string; reference: string; name: string; description?: string; status: string };
type Product = { id: string; reference: string; canonicalName: string; scientificName?: string; categoryName: string; description?: string; lifecycleStatus: string; productType: string; aliases: string[]; variants: Variant[] };

export default function CatalogProductPage() {
  return <Suspense fallback={<main className="public-shell"><section className="container"><div className="panel">Loading catalog product…</div></section></main>}><CatalogProductContent /></Suspense>;
}

function CatalogProductContent() {
  const params = useParams<{ productId: string }>();
  const [product, setProduct] = useState<Product | null>(null);
  const [error, setError] = useState("");

  useEffect(() => {
    getCatalogProduct(params.productId).then(value => setProduct(value)).catch(caught => setError(caught instanceof Error ? caught.message : "Unable to load product."));
  }, [params.productId]);

  return (
    <main className="public-shell">
      <header className="public-header"><div className="container desktop-nav"><Link href="/" className="brand"><span className="brand-mark">AT</span><span>AgriTrade Nexus</span></Link><nav><Link href="/catalog">Catalog</Link></nav></div></header>
      <section className="container" style={{ paddingTop: 32, paddingBottom: 48 }}>
        <div className="page-header"><div><div className="breadcrumb">Catalog / Product detail</div><h1>{product?.canonicalName ?? "Product"}</h1></div><Link className="btn btn-outline" href="/catalog">Back to catalog</Link></div>
        {error && <div className="demo-note" role="alert">{error}</div>}
        {product && <>
          <section className="panel" style={{ marginBottom: 14 }}><div className="panel-header"><h2>{product.reference}</h2><span>{product.lifecycleStatus}</span></div><div style={{ padding: 18, display: "grid", gap: 12 }}>
            <div><strong>Category:</strong> {product.categoryName}</div>
            <div><strong>Product type:</strong> {product.productType}</div>
            {product.scientificName && <div><strong>Scientific name:</strong> {product.scientificName}</div>}
            {product.description && <div><strong>Description:</strong> {product.description}</div>}
            <div><strong>Alternative names:</strong> {product.aliases?.join(", ") || "None defined"}</div>
          </div></section>
          <section className="panel"><div className="panel-header"><h2>Standard variants</h2></div><div className="table-wrap"><table><thead><tr><th>Reference</th><th>Variant</th><th>Status</th></tr></thead><tbody>{product.variants?.length ? product.variants.map(variant => <tr key={variant.id}><td>{variant.reference}</td><td>{variant.name}</td><td>{variant.status}</td></tr>) : <tr><td colSpan={3}>No variants defined.</td></tr>}</tbody></table></div></section>
        </>}
      </section>
    </main>
  );
}
