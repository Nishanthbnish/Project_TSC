"use client";

import { Suspense, useEffect, useState } from "react";
import { useSearchParams, useRouter } from "next/navigation";
import { verifyEmail } from "@/lib/api";

function VerifyEmailContent() {
  const params = useSearchParams();
  const router = useRouter();
  const userId = params.get("userId") ?? "";
  const token = params.get("token") ?? "";
  const [status, setStatus] = useState(userId && token ? "Verifying email…" : "Invalid or missing verification link.");

  useEffect(() => {
    if (!userId || !token) return;
    verifyEmail(userId, token).then(() => setStatus("Email verified. You can now sign in.")).catch(error => setStatus(error instanceof Error ? error.message : "Verification failed."));
  }, [userId, token]);

  return <main className="auth-shell"><section className="auth-main" style={{ gridColumn:"1 / -1" }}><div className="auth-card"><h1>Email verification</h1><p style={{ color:"#64748b", lineHeight:1.7 }}>{status}</p><button className="btn btn-primary" style={{ width:"100%", marginTop:18 }} onClick={() => router.push("/login")}>Continue to login</button></div></section></main>;
}

export default function VerifyEmailPage() {
  return <Suspense fallback={<main className="auth-shell"><section className="auth-main" style={{ gridColumn:"1 / -1" }}><div className="auth-card">Loading verification…</div></section></main>}><VerifyEmailContent /></Suspense>;
}
