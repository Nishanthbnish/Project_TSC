import type { Metadata } from "next";
import Link from "next/link";
import { ArrowRight, Building2, Store } from "lucide-react";
import { Brand } from "@/components/Brand";

export const metadata: Metadata = { title: "Register" };

export default function RegisterPage() {
  return (
    <main className="auth-shell">
      <aside className="auth-side"><Link href="/" aria-label="AgriTrade Nexus home"><Brand inverse /></Link><div><div className="eyebrow" style={{ color:"#bbf7d0" }}>Organization onboarding</div><h1>Choose how your organization participates.</h1></div><p>Registration persistence and verification are pending backend approval.</p></aside>
      <section className="auth-main"><div className="auth-card" style={{ maxWidth:520, width:"100%" }}><Link href="/" style={{ textDecoration:"none" }}><Brand /></Link><h1>Create an organization</h1><p style={{ color:"#64748b", lineHeight:1.7 }}>Select the primary role to prepare the appropriate onboarding workflow.</p><div style={{ display:"grid", gap:12, marginTop:18 }}><Link href="/register/buyer" className="panel" style={{ padding:18, textDecoration:"none", color:"#0f172a", display:"flex", alignItems:"center", gap:14 }}><span className="card-icon"><Building2 size={20}/></span><span style={{ flex:1 }}><strong>Register as a buyer</strong><small style={{ display:"block", color:"#64748b", marginTop:4 }}>Domestic or international procurement organization</small></span><ArrowRight size={18}/></Link><Link href="/register/supplier" className="panel" style={{ padding:18, textDecoration:"none", color:"#0f172a", display:"flex", alignItems:"center", gap:14 }}><span className="card-icon"><Store size={20}/></span><span style={{ flex:1 }}><strong>Register as a supplier</strong><small style={{ display:"block", color:"#64748b", marginTop:4 }}>Producer, processor, trader or exporter organization</small></span><ArrowRight size={18}/></Link></div><p style={{ textAlign:"center", marginTop:16, color:"#64748b", fontSize:14 }}>Already have access? <Link href="/login" style={{ color:"#14532d", fontWeight:750 }}>Sign in</Link></p></div></section>
    </main>
  );
}
