import type { Metadata } from "next";
import { PublicHeader } from "@/components/PublicHeader";
import { PublicFooter } from "@/components/PublicFooter";
export const metadata: Metadata = { title: "For Suppliers" };
export default function Page(){return <><PublicHeader/><main><section className="section"><div className="container-wide"><div className="section-heading"><div className="eyebrow">For suppliers</div><h2>Present verified supply capabilities</h2><p>Prepare listings, evidence, quotations and repeat commercial relationships through a structured workspace.</p></div><div className="card-grid">{["Supplier listings","Inventory visibility","RFQ response","Traceable evidence"].map((item)=><article className="feature-card" key={item}><h3>{item}</h3><p>Planned capability subject to backend implementation and authorization review.</p></article>)}</div></div></section></main><PublicFooter/></>;}
