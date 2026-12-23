import type { Metadata } from "next";
import { PublicHeader } from "@/components/PublicHeader";
import { PublicFooter } from "@/components/PublicFooter";
export const metadata: Metadata = { title: "For Buyers" };
export default function Page(){return <><PublicHeader/><main><section className="section"><div className="container-wide"><div className="section-heading"><div className="eyebrow">For buyers</div><h2>Source agricultural supply with clearer context</h2><p>Organize requirements, compare supplier quotations and prepare commercial and compliance evidence.</p></div><div className="card-grid">{["Structured RFQs","Qualification filters","Quotation comparison","Order readiness"].map((item)=><article className="feature-card" key={item}><h3>{item}</h3><p>Planned capability subject to backend implementation and authorization review.</p></article>)}</div></div></section></main><PublicFooter/></>;}
