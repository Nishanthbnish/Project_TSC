"use client";

import { Suspense, useState } from "react";
import { useSearchParams, useRouter } from "next/navigation";
import { confirmPasswordReset } from "@/lib/api";

function ResetPasswordContent() {
  const params = useSearchParams();
  const router = useRouter();
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");

  return <main className="auth-shell"><section className="auth-main" style={{ gridColumn:"1 / -1" }}><form className="auth-card" onSubmit={async event => { event.preventDefault(); setError(""); try { await confirmPasswordReset(params.get("userId") ?? "", params.get("token") ?? "", password); router.push("/login"); } catch (caught) { setError(caught instanceof Error ? caught.message : "Reset failed."); } }}><h1>Reset password</h1>{error && <div className="demo-note" role="alert">{error}</div>}<div className="field"><label htmlFor="password">New password</label><input id="password" type="password" minLength={12} value={password} onChange={event => setPassword(event.target.value)} required /></div><button className="btn btn-primary" style={{ width:"100%", marginTop:18 }} type="submit">Reset password</button></form></section></main>;
}

export default function ResetPasswordPage() {
  return <Suspense fallback={<main className="auth-shell"><section className="auth-main" style={{ gridColumn:"1 / -1" }}><div className="auth-card">Loading reset…</div></section></main>}><ResetPasswordContent /></Suspense>;
}
