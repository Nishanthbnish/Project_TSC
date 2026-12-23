"use client";

import { Suspense, useState } from "react";
import { useSearchParams, useRouter } from "next/navigation";
import { acceptOrganizationInvitation } from "@/lib/api";

function AcceptInvitationContent() {
  const params = useSearchParams();
  const router = useRouter();
  const [error, setError] = useState("");

  return <main className="auth-shell"><section className="auth-main" style={{ gridColumn:"1 / -1" }}><div className="auth-card"><h1>Accept organization invitation</h1>{error && <div className="demo-note" role="alert">{error}</div>}<button className="btn btn-primary" style={{ width:"100%", marginTop:18 }} onClick={async () => { try { await acceptOrganizationInvitation(params.get("organizationId") ?? "", params.get("invitationId") ?? "", params.get("token") ?? ""); router.push("/dashboard"); } catch(caught) { setError(caught instanceof Error ? caught.message : "Unable to accept invitation."); } }}>Accept invitation</button></div></section></main>;
}

export default function AcceptInvitationPage() {
  return <Suspense fallback={<main className="auth-shell"><section className="auth-main" style={{ gridColumn:"1 / -1" }}><div className="auth-card">Loading invitation…</div></section></main>}><AcceptInvitationContent /></Suspense>;
}
