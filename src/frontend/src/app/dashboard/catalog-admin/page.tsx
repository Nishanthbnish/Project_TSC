"use client";

import { useEffect, useState } from "react";
import { createCatalogCategory, createCatalogProduct, createCatalogVariant, getCatalogCategories, getCatalogAttributes, reviewCatalogProduct } from "@/lib/api";

type Category = { id: string; code: string; name: string; isActive: boolean };
type Attribute = { id: string; code: string; displayName: string; dataType: string };

export default function CatalogAdminPage() {
  const [categories, setCategories] = useState<Category[]>([]);
  const [attributes, setAttributes] = useState<Attribute[]>([]);
  const [message, setMessage] = useState("");
  const [error, setError] = useState("");
  const [categoryCode, setCategoryCode] = useState("");
  const [categoryName, setCategoryName] = useState("");
  const [categoryId, setCategoryId] = useState("");
  const [productName, setProductName] = useState("");
  const [reference, setReference] = useState("");
  const [createdProductId, setCreatedProductId] = useState("");
  const [variantReference, setVariantReference] = useState("");
  const [variantName, setVariantName] = useState("");

  useEffect(() => {
    getCatalogCategories(false).then(setCategories).catch(caught => setError(caught instanceof Error ? caught.message : "Unable to load categories."));
    getCatalogAttributes().then(setAttributes).catch(caught => setError(caught instanceof Error ? caught.message : "Unable to load attributes."));
  }, []);

  async function addCategory() {
    setError(""); setMessage("");
    try {
      const created = await createCatalogCategory({ code: categoryCode, name: categoryName, displayOrder: categories.length * 10 + 10 });
      setMessage(`Category created: ${created.code}`);
      setCategoryCode(""); setCategoryName("");
      setCategories(await getCatalogCategories(false));
    } catch (caught) { setError(caught instanceof Error ? caught.message : "Unable to create category."); }
  }

  async function addProduct() {
    setError(""); setMessage("");
    try {
      const created = await createCatalogProduct({ reference, canonicalName: productName, categoryId, productType: "Commodity", aliases: [] });
      setCreatedProductId(created.id);
      setMessage(`Draft product created: ${created.reference}`);
    } catch (caught) { setError(caught instanceof Error ? caught.message : "Unable to create product."); }
  }

  async function addVariant() {
    setError(""); setMessage("");
    if (!createdProductId) { setError("Create a draft product first."); return; }
    try {
      const created = await createCatalogVariant(createdProductId, { reference: variantReference, name: variantName });
      setMessage(`Variant created: ${created.reference}`);
    } catch (caught) { setError(caught instanceof Error ? caught.message : "Unable to create variant."); }
  }

  async function publishProduct() {
    if (!createdProductId) { setError("Create a draft product first."); return; }
    setError(""); setMessage("");
    try {
      await reviewCatalogProduct(createdProductId, "Activate", "Approved for the initial catalog reference workspace");
      setMessage("Product activated and published.");
    } catch (caught) { setError(caught instanceof Error ? caught.message : "Unable to publish product."); }
  }

  return (
    <><div className="page-header"><div><div className="breadcrumb">Workspace / Catalog administration</div><h1>Master catalog administration</h1></div></div>
      {message && <div className="demo-note" role="status">{message}</div>}
      {error && <div className="demo-note" role="alert">{error}</div>}
      <div style={{ display: "grid", gridTemplateColumns: "1fr 1fr", gap: 14 }}>
        <section className="panel"><div className="panel-header"><h2>Create category</h2></div><div style={{ padding: 16, display: "grid", gap: 10 }}>
          <input className="field-input" placeholder="Category code" value={categoryCode} onChange={event => setCategoryCode(event.target.value)} />
          <input className="field-input" placeholder="Category name" value={categoryName} onChange={event => setCategoryName(event.target.value)} />
          <button className="btn btn-primary" type="button" onClick={addCategory}>Create category</button>
          <small style={{ color: "#64748b" }}>{categories.length} category record(s) loaded.</small>
        </div></section>
        <section className="panel"><div className="panel-header"><h2>Create draft product</h2></div><div style={{ padding: 16, display: "grid", gap: 10 }}>
          <input className="field-input" placeholder="Technical reference (optional)" value={reference} onChange={event => setReference(event.target.value)} />
          <input className="field-input" placeholder="Canonical product name" value={productName} onChange={event => setProductName(event.target.value)} />
          <select className="field-input" value={categoryId} onChange={event => setCategoryId(event.target.value)}><option value="">Select category</option>{categories.filter(category => category.isActive).map(category => <option key={category.id} value={category.id}>{category.name}</option>)}</select>
          <button className="btn btn-primary" type="button" onClick={addProduct}>Create draft product</button>
        </div></section>
        <section className="panel"><div className="panel-header"><h2>Create variant</h2></div><div style={{ padding: 16, display: "grid", gap: 10 }}>
          <input className="field-input" placeholder="Variant reference" value={variantReference} onChange={event => setVariantReference(event.target.value)} />
          <input className="field-input" placeholder="Variant name" value={variantName} onChange={event => setVariantName(event.target.value)} />
          <button className="btn btn-outline" type="button" onClick={addVariant}>Create variant</button>
        </div></section>
        <section className="panel"><div className="panel-header"><h2>Publication</h2></div><div style={{ padding: 16, display: "grid", gap: 10 }}>
          <div style={{ color: "#64748b" }}>{createdProductId ? `Draft ID: ${createdProductId}` : "No product selected."}</div>
          <button className="btn btn-primary" type="button" onClick={publishProduct}>Activate product</button>
          <small style={{ color: "#64748b" }}>{attributes.length} dynamic attribute definition(s) available.</small>
        </div></section>
      </div>
    </>
  );
}
