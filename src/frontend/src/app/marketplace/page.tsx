import type { Metadata } from "next";
import { PublicHeader } from "@/components/PublicHeader";
import { PublicFooter } from "@/components/PublicFooter";

export const metadata: Metadata = { title: "Marketplace" };

export default function MarketplacePage() {
  return <><PublicHeader/><main><section className="section"><div className="container-wide"><div className="section-heading"><div className="eyebrow">Marketplace</div><h2>Discover agricultural trading opportunities</h2><p>The public marketplace interface is reserved for the approved verified-supplier milestone. No fabricated listings are displayed.</p></div><div className="panel" style={{ padding:28 }}><h3>Search marketplace</h3><div style={{ display:"grid", gridTemplateColumns:"1fr auto", gap:10, marginTop:14 }}><input aria-label="Search marketplace" placeholder="Product, organization or reference" style={{ height:44, border:"1px solid #cbd5e1", borderRadius:8, padding:"0 12px" }}/><button className="btn btn-primary">Search</button></div><p style={{ color:"#64748b", marginTop:14 }}>Backend listing and supplier APIs are not yet implemented.</p></div></div></section></main><PublicFooter/></>;
}
