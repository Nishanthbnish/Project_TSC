import type { Metadata } from "next";
import { PublicHeader } from "@/components/PublicHeader";
import { PublicFooter } from "@/components/PublicFooter";
export const metadata: Metadata = { title: "Compliance" };
export default function Page(){return <><PublicHeader/><main><section className="section"><div className="container-wide"><div className="section-heading"><div className="eyebrow">Compliance assistance</div><h2>Requirements with source and review context</h2><p>Future compliance workflows will distinguish mandatory laws, conditional requirements, buyer specifications and voluntary certifications.</p></div><div className="panel" style={{ padding:28 }}><strong>Important</strong><p style={{ color:"#64748b", lineHeight:1.7 }}>The platform is not a government authority and no compliance engine or official approval workflow is implemented in this milestone.</p></div></div></section></main><PublicFooter/></>;}
