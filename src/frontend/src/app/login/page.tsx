"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { useState } from "react";
import { Brand } from "@/components/Brand";
import { loginUser, loginUserMfa } from "@/lib/api";

export default function LoginPage() {
  const router = useRouter();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [rememberMe, setRememberMe] = useState(false);
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  const [requiresMfa, setRequiresMfa] = useState(false);
  const [mfaCode, setMfaCode] = useState("");

  async function submit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError("");
    setBusy(true);
    try {
      if (requiresMfa) {
        await loginUserMfa(mfaCode, rememberMe);
        router.push("/dashboard");
        return;
      }
      const response = await loginUser({ email, password, rememberMe }) as { requiresTwoFactor?: boolean };
      if (response.requiresTwoFactor) {
        setRequiresMfa(true);
        return;
      }
      router.push("/dashboard");
    } catch (caught) {
      setError(caught instanceof Error ? caught.message : "Login failed.");
    } finally {
      setBusy(false);
    }
  }

  return (
    <main className="auth-shell">
      <aside className="auth-side">
        <Link href="/" aria-label="AgriTrade Nexus home"><Brand inverse /></Link>
        <div><div className="eyebrow" style={{ color:"#bbf7d0" }}>Secure workspace</div><h1>One place to coordinate agricultural trade.</h1></div>
        <p>Authenticated through secure server-managed cookies.</p>
      </aside>
      <section className="auth-main">
        <form className="auth-card" onSubmit={submit}>
          <Link href="/" style={{ textDecoration:"none" }}><Brand /></Link>
          <h1>Sign in</h1>
          {error && <div className="demo-note" role="alert">{error}</div>}
          {requiresMfa ? (
            <div className="field"><label htmlFor="mfaCode">Authenticator code</label><input id="mfaCode" inputMode="numeric" value={mfaCode} onChange={event => setMfaCode(event.target.value)} required /></div>
          ) : (
            <>
              <div className="field"><label htmlFor="email">Email address</label><input id="email" name="email" type="email" autoComplete="email" value={email} onChange={event => setEmail(event.target.value)} required /></div>
              <div className="field"><label htmlFor="password">Password</label><input id="password" name="password" type="password" autoComplete="current-password" value={password} onChange={event => setPassword(event.target.value)} required /></div>
            </>
          )}
          <label style={{ display:"flex", gap:8, alignItems:"center", marginTop:14, fontSize:13 }}><input type="checkbox" checked={rememberMe} onChange={event => setRememberMe(event.target.checked)} /> Remember this device</label>
          <div style={{ marginTop:10, textAlign:"right", fontSize:13 }}><Link href="/forgot-password" style={{ color:"#14532d", fontWeight:700 }}>Forgot password?</Link></div>
          <button className="btn btn-primary" style={{ width:"100%", marginTop:18 }} type="submit" disabled={busy}>{busy ? "Signing in…" : "Sign in"}</button>
          <p style={{ textAlign:"center", marginTop:16, color:"#64748b", fontSize:14 }}>Need an organization? <Link href="/register" style={{ color:"#14532d", fontWeight:750 }}>Register</Link></p>
        </form>
      </section>
    </main>
  );
}
