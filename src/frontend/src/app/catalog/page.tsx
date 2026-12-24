"use client";

import Link from "next/link";
import { useEffect, useState } from "react";
import { getCatalogCategories, searchCatalog } from "@/lib/api";

type Category = { id: string; code: string; name: string; displayOrder: number; isActive: boolean };
type Variant = { id: string; reference: string; name: string; status: string };
type Product = { id: string; reference: string; canonicalName: string; categoryName: string; lifecycleStatus: string; variants: Variant[] };
type SearchResult = { items: Product[]; nextCursor?: string };

export default function CatalogPage() {
  const [categories, setCategories] = useState<Category[]>([]);
  const [products, setProducts] = useState<Product[]>([]);
  const [query, setQuery] = useState("");
  const [reference, setReference] = useState("");
  const [categoryId, setCategoryId] = useState("");
  const [createdFrom, setCreatedFrom] = useState("");
  const [createdTo, setCreatedTo] = useState("");
  const [error, setError] = useState("");

  async function runSearch() {
    setError("");
    try {
      const result = await searchCatalog({ q: query, reference, categoryId: categoryId || undefined, createdFrom: createdFrom || undefined, createdTo: createdTo || undefined, pageSize: 20 }) as SearchResult;
      setProducts(result.items ?? []);
    } catch (caught) {
      setError(caught instanceof Error ? caught.message : "Unable to search the catalog.");
    }
  }

  useEffect(() => {
    let cancelled = false;
    void (async () => {
      try {
        const [loadedCategories, result] = await Promise.all([
          getCatalogCategories(true),
          searchCatalog({ pageSize: 20 })
        ]);
        if (!cancelled) {
          setCategories(loadedCategories);
          setProducts((result as SearchResult).items ?? []);
        }
      } catch (caught) {
        if (!cancelled) setError(caught instanceof Error ? caught.message : "Unable to load the catalog.");
      }
    })();
    return () => { cancelled = true; };
  }, []);

  return (
    <main className="public-shell">
      <header className="public-header">
        <div className="container desktop-nav">
          <Link href="/" className="brand"><span className="brand-mark">AT</span><span>AgriTrade Nexus</span></Link>
          <nav><Link href="/catalog">Catalog</Link><Link href="/login">Sign in</Link></nav>
        </div>
      </header>
      <section className="container" style={{ paddingTop: 32, paddingBottom: 48 }}>
        <div className="page-header">
          <div><div className="breadcrumb">Marketplace / Product catalog</div><h1>Approved master product catalog</h1></div>
          <span className="status-badge">Reference data</span>
        </div>
        {error && <div className="demo-note" role="alert">{error}</div>}
        <section className="panel" style={{ marginBottom: 14 }}>
          <div className="panel-header"><h2>Search products</h2></div>
          <div style={{ padding: 16, display: "grid", gridTemplateColumns: "repeat(5, minmax(0, 1fr))", gap: 10 }}>
            <input className="field-input" placeholder="Product name or alias" value={query} onChange={event => setQuery(event.target.value)} />
            <input className="field-input" placeholder="Exact reference" value={reference} onChange={event => setReference(event.target.value)} />
            <select className="field-input" value={categoryId} onChange={event => setCategoryId(event.target.value)}>
              <option value="">All categories</option>
              {categories.map(category => <option value={category.id} key={category.id}>{category.name}</option>)}
            </select>
            <input className="field-input" type="date" value={createdFrom} onChange={event => setCreatedFrom(event.target.value)} />
            <input className="field-input" type="date" value={createdTo} onChange={event => setCreatedTo(event.target.value)} />
          </div>
          <div style={{ padding: "0 16px 16px" }}><button className="btn btn-primary" type="button" onClick={runSearch}>Search catalog</button></div>
        </section>
        <section className="panel">
          <div className="panel-header"><h2>Products</h2><span>{products.length} record(s)</span></div>
          {products.length === 0 ? (
            <div style={{ padding: 22, color: "#64748b" }}>No approved catalog records match the current filters.</div>
          ) : (
            <div className="table-wrap"><table><thead><tr><th>Reference</th><th>Product</th><th>Category</th><th>Status</th><th>Variants</th></tr></thead><tbody>
              {products.map(product => <tr key={product.id}><td><Link href={`/catalog/${product.id}`}>{product.reference}</Link></td><td>{product.canonicalName}</td><td>{product.categoryName}</td><td>{product.lifecycleStatus}</td><td>{product.variants?.length ?? 0}</td></tr>)}
            </tbody></table></div>
          )}
        </section>
      </section>
    </main>
  );
}
