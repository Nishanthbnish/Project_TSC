"use client";

import { useState } from "react";
import { requestPasswordReset } from "@/lib/api";

export default function ForgotPasswordPage() {
  const [email, setEmail] = useState("");
  const [submitted, setSubmitted] = useState(false);
  const [busy, setBusy] = useState(false);

  return <main className="auth-shell"><section className="auth-main" style={{ gridColumn:"1 / -1" }}><form className="auth-card" onSubmit={async event => { event.preventDefault(); setBusy(true); try { await requestPasswordReset(email); setSubmitted(true); } finally { setBusy(false); } }}><h1>Forgot password</h1>{submitted ? <div className="status status-green">If the account exists, a reset message was prepared.</div> : null}<div className="field"><label htmlFor="email">Email address</label><input id="email" type="email" value={email} onChange={event => setEmail(event.target.value)} required /></div><button className="btn btn-primary" style={{ width:"100%", marginTop:18 }} disabled={busy}>{busy ? "Preparing…" : "Request reset"}</button></form></section></main>;
}
