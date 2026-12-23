import type { Metadata } from "next";
import { PublicHeader } from "@/components/PublicHeader";
import { PublicFooter } from "@/components/PublicFooter";
export const metadata: Metadata = { title: "Trade Services" };
export default function Page(){return <><PublicHeader/><main><section className="section"><div className="container-wide"><div className="section-heading"><div className="eyebrow">Trade services</div><h2>Coordinate the execution of agricultural trade</h2><p>Commercial documents, inspections, logistics, shipment milestones and finance interfaces will be introduced incrementally.</p></div><div className="card-grid">{["Document coordination","Quality and laboratories","Freight and logistics","Payment tracking"].map((item)=><article className="feature-card" key={item}><h3>{item}</h3><p>Planned module. No third-party integration is currently active.</p></article>)}</div></div></section></main><PublicFooter/></>;}
