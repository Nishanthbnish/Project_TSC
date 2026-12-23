"use client";

import { useEffect, useState } from "react";
import { setupMfa, verifyMfa } from "@/lib/api";

export default function MfaPage() {
  const [setup, setSetup] = useState<{ sharedKey:string; authenticatorUri:string } | null>(null);
  const [code, setCode] = useState("");
  const [result, setResult] = useState<unknown>(null);
  const [error, setError] = useState("");

  useEffect(() => { setupMfa().then(setSetup).catch(caught => setError(caught instanceof Error ? caught.message : "Unable to prepare MFA.")); }, []);

  return <main className="auth-shell"><section className="auth-main" style={{ gridColumn:"1 / -1" }}><div className="auth-card" style={{ maxWidth:560 }}><h1>Set up authenticator MFA</h1>{error && <div className="demo-note" role="alert">{error}</div>}<p style={{ color:"#64748b" }}>Add the shared key to a compatible authenticator application.</p>{setup && <div className="field"><label>Shared key</label><input readOnly value={setup.sharedKey} /></div>}<div className="field"><label htmlFor="code">Verification code</label><input id="code" inputMode="numeric" value={code} onChange={event => setCode(event.target.value)} minLength={6} maxLength={12} /></div><button className="btn btn-primary" style={{ width:"100%", marginTop:18 }} onClick={async () => { try { setResult(await verifyMfa(code)); setError(""); } catch(caught) { setError(caught instanceof Error ? caught.message : "Verification failed."); } }}>Verify and enable MFA</button>{result ? <pre style={{ whiteSpace:"pre-wrap", marginTop:16 }}>{JSON.stringify(result, null, 2)}</pre> : null}</div></section></main>;
}
