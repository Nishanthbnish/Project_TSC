import type { Metadata } from "next";
import Link from "next/link";
import { Brand } from "@/components/Brand";

export const metadata: Metadata = { title: "Login" };

export default function LoginPage() {
  return (
    <main className="auth-shell">
      <aside className="auth-side"><Link href="/" aria-label="AgriTrade Nexus home"><Brand inverse /></Link><div><div className="eyebrow" style={{ color:"#bbf7d0" }}>Secure workspace</div><h1>One place to coordinate agricultural trade.</h1></div><p>Identity provider integration is pending.</p></aside>
      <section className="auth-main"><form className="auth-card"><Link href="/" style={{ textDecoration:"none" }}><Brand /></Link><h1>Sign in</h1><p style={{ color:"#64748b" }}>Authentication is not yet connected.</p><div className="demo-note">Do not use real credentials. Identity provider integration is required.</div><div className="field"><label htmlFor="email">Email address</label><input id="email" name="email" type="email" autoComplete="email" placeholder="name@organization.com" disabled /></div><div className="field"><label htmlFor="password">Password</label><input id="password" name="password" type="password" autoComplete="current-password" disabled /></div><button className="btn btn-primary" style={{ width:"100%", marginTop:18 }} type="button" disabled>Authentication unavailable</button><p style={{ textAlign:"center", marginTop:16, color:"#64748b", fontSize:14 }}>Need an organization? <Link href="/register" style={{ color:"#14532d", fontWeight:750 }}>Register</Link></p></form></section>
    </main>
  );
}
