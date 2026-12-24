"use client";

import { useEffect, useState } from "react";
import { getOrganizations, getSession, listSupplierListings, listInventoryWarehouses, listInventoryLots, createInventoryWarehouse } from "@/lib/api";

type Organization = { id: string; tradingName: string };
type Listing = { id: string; reference: string; title: string; status: string };
type Warehouse = { id: string; reference: string; name: string; operationalStatus: string };
type Lot = { id: string; reference: string; supplierBatchNumber?: string; physicalQuantity: number; availableQuantity: number; reservedQuantity: number; quarantinedQuantity: number; inventoryStatus: string };

export default function SupplierDashboard() {
  const [organizations, setOrganizations] = useState<Organization[]>([]);
  const [organizationId, setOrganizationId] = useState("");
  const [listings, setListings] = useState<Listing[]>([]);
  const [warehouses, setWarehouses] = useState<Warehouse[]>([]);
  const [lots, setLots] = useState<Lot[]>([]);
  const [warehouseName, setWarehouseName] = useState("");
  const [message, setMessage] = useState("");
  const [error, setError] = useState("");

  useEffect(() => {
    getSession().then(session => {
      if (!session) return;
      getOrganizations().then(items => {
        setOrganizations(items);
        if (items.length > 0) setOrganizationId(items[0].id);
      }).catch(caught => setError(caught instanceof Error ? caught.message : "Unable to load organizations."));
    });
  }, []);

  useEffect(() => {
    if (!organizationId) return;
    Promise.all([listSupplierListings(organizationId), listInventoryWarehouses(organizationId), listInventoryLots(organizationId)])
      .then(([listingResult, warehouseResult, lotResult]) => {
        setListings(listingResult.items ?? []);
        setWarehouses(warehouseResult);
        setLots(lotResult.items ?? []);
      })
      .catch(caught => setError(caught instanceof Error ? caught.message : "Unable to load supplier data."));
  }, [organizationId]);

  async function createWarehouse() {
    if (!organizationId) return;
    setError(""); setMessage("");
    try {
      const created = await createInventoryWarehouse(organizationId, { name: warehouseName, warehouseType: "General", country: "IN" });
      setMessage(`Warehouse created: ${created.reference}`);
      setWarehouseName("");
      setWarehouses(await listInventoryWarehouses(organizationId));
    } catch (caught) { setError(caught instanceof Error ? caught.message : "Unable to create warehouse."); }
  }

  return (
    <>
      <div className="page-header"><div><div className="breadcrumb">Workspace / Supplier</div><h1>Supplier listings and inventory</h1></div></div>
      {message && <div className="demo-note" role="status">{message}</div>}
      {error && <div className="demo-note" role="alert">{error}</div>}
      <section className="panel" style={{ marginBottom: 14 }}><div className="panel-header"><h2>Organization</h2></div><div style={{ padding: 16 }}><select className="field-input" value={organizationId} onChange={event => setOrganizationId(event.target.value)}><option value="">Select organization</option>{organizations.map(org => <option key={org.id} value={org.id}>{org.tradingName}</option>)}</select></div></section>
      <div className="kpi-grid"><article className="kpi-card"><span>Draft listings</span><strong>{listings.filter(item => item.status === "Draft").length}</strong></article><article className="kpi-card"><span>Active listings</span><strong>{listings.filter(item => item.status === "Active").length}</strong></article><article className="kpi-card"><span>Warehouses</span><strong>{warehouses.length}</strong></article><article className="kpi-card"><span>Inventory lots</span><strong>{lots.length}</strong></article></div>
      <div style={{ display: "grid", gridTemplateColumns: "1fr 1fr", gap: 14, marginTop: 14 }}>
        <section className="panel"><div className="panel-header"><h2>Listings</h2></div><div className="table-wrap"><table><thead><tr><th>Reference</th><th>Title</th><th>Status</th></tr></thead><tbody>{listings.length ? listings.map(item => <tr key={item.id}><td>{item.reference}</td><td>{item.title}</td><td>{item.status}</td></tr>) : <tr><td colSpan={3}>No supplier listings.</td></tr>}</tbody></table></div></section>
        <section className="panel"><div className="panel-header"><h2>Create warehouse</h2></div><div style={{ padding: 16, display: "grid", gap: 10 }}><input className="field-input" placeholder="Warehouse name" value={warehouseName} onChange={event => setWarehouseName(event.target.value)} /><button className="btn btn-primary" type="button" onClick={createWarehouse}>Create warehouse</button></div></section>
      </div>
      <section className="panel" style={{ marginTop: 14 }}><div className="panel-header"><h2>Inventory lots</h2></div><div className="table-wrap"><table><thead><tr><th>Lot</th><th>Batch</th><th>Physical</th><th>Available</th><th>Reserved</th><th>Quarantined</th><th>Status</th></tr></thead><tbody>{lots.length ? lots.map(lot => <tr key={lot.id}><td>{lot.reference}</td><td>{lot.supplierBatchNumber ?? "—"}</td><td>{lot.physicalQuantity}</td><td>{lot.availableQuantity}</td><td>{lot.reservedQuantity}</td><td>{lot.quarantinedQuantity}</td><td>{lot.inventoryStatus}</td></tr>) : <tr><td colSpan={7}>No inventory lots.</td></tr>}</tbody></table></div></section>
    </>
  );
}
