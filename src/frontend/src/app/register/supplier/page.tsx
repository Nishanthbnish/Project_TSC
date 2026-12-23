"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { useState } from "react";
import { Brand } from "@/components/Brand";
import { createOrganization, registerUser } from "@/lib/api";

export default function SupplierRegistration() {
  const router = useRouter();
  const [step, setStep] = useState<1 | 2>(1);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [firstName, setFirstName] = useState("");
  const [lastName, setLastName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [legalName, setLegalName] = useState("");
  const [tradingName, setTradingName] = useState("");
  const [country, setCountry] = useState("IN");
  const [city, setCity] = useState("");

  return (
    <main className="auth-shell">
      <aside className="auth-side"><Link href="/"><Brand inverse /></Link><div><div className="eyebrow" style={{ color:"#bbf7d0" }}>Supplier onboarding</div><h1>Present supply capabilities with clear evidence.</h1></div><p>Step {step} of 2</p></aside>
      <section className="auth-main">
        {step === 1 ? (
          <form className="auth-card" style={{ maxWidth:520, width:"100%" }} onSubmit={async event => {
            event.preventDefault(); setBusy(true); setError("");
            try { await registerUser({ firstName, lastName, email, password }); setStep(2); }
            catch (caught) { setError(caught instanceof Error ? caught.message : "Registration failed."); }
            finally { setBusy(false); }
          }}>
            <Link href="/register" style={{ color:"#14532d", fontSize:14, textDecoration:"none" }}>← Back to role selection</Link>
            <h1>Create supplier account</h1>
            {error && <div className="demo-note" role="alert">{error}</div>}
            <div className="field"><label htmlFor="firstName">First name</label><input id="firstName" value={firstName} onChange={e => setFirstName(e.target.value)} required /></div>
            <div className="field"><label htmlFor="lastName">Last name</label><input id="lastName" value={lastName} onChange={e => setLastName(e.target.value)} required /></div>
            <div className="field"><label htmlFor="email">Email address</label><input id="email" type="email" value={email} onChange={e => setEmail(e.target.value)} required /></div>
            <div className="field"><label htmlFor="password">Password</label><input id="password" type="password" minLength={12} value={password} onChange={e => setPassword(e.target.value)} required /><small style={{ color:"#64748b" }}>12+ characters with uppercase, lowercase, number and symbol.</small></div>
            <button className="btn btn-primary" style={{ width:"100%", marginTop:18 }} disabled={busy}>{busy ? "Creating account…" : "Continue"}</button>
          </form>
        ) : (
          <form className="auth-card" style={{ maxWidth:560, width:"100%" }} onSubmit={async event => {
            event.preventDefault(); setBusy(true); setError("");
            try { await createOrganization({ legalName, tradingName: tradingName || legalName, organizationType:"PrivateLimitedCompany", country, districtOrCity: city, businessEmail:email, businessRoles:["Supplier"] }); router.push("/dashboard"); }
            catch (caught) { setError(caught instanceof Error ? caught.message : "Organization creation failed."); }
            finally { setBusy(false); }
          }}>
            <h1>Create supplier organization</h1>
            {error && <div className="demo-note" role="alert">{error}</div>}
            <div className="field"><label htmlFor="legalName">Legal organization name</label><input id="legalName" value={legalName} onChange={e => setLegalName(e.target.value)} required /></div>
            <div className="field"><label htmlFor="tradingName">Trading name</label><input id="tradingName" value={tradingName} onChange={e => setTradingName(e.target.value)} placeholder="Defaults to legal name" /></div>
            <div className="field"><label htmlFor="country">Country</label><select id="country" value={country} onChange={e => setCountry(e.target.value)}><option value="IN">India</option><option value="US">United States</option><option value="AE">United Arab Emirates</option><option value="GB">United Kingdom</option></select></div>
            <div className="field"><label htmlFor="city">City or district</label><input id="city" value={city} onChange={e => setCity(e.target.value)} /></div>
            <button className="btn btn-primary" style={{ width:"100%", marginTop:18 }} disabled={busy}>{busy ? "Creating organization…" : "Create organization"}</button>
          </form>
        )}
      </section>
    </main>
  );
}
