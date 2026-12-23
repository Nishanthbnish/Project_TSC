"use client";

import { useEffect, useState } from "react";
import { listVerificationApplications } from "@/lib/api";

type VerificationQueueItem = { id: string; reference: string; status: string; submittedAtUtc?: string };
type VerificationQueue = { items?: VerificationQueueItem[] };

export default function VerificationAdminPage() {
  const [queue, setQueue] = useState<VerificationQueue | null>(null);
  const [error, setError] = useState("");

  useEffect(() => {
    listVerificationApplications().then(setQueue).catch(caught => setError(caught instanceof Error ? caught.message : "Unable to load review queue."));
  }, []);

  return <><div className="page-header"><div><div className="breadcrumb">Workspace / Verification administration</div><h1>Verification review queue</h1></div></div>{error && <div className="demo-note" role="alert">{error}</div>}<section className="panel"><div className="panel-header"><h2>Applications</h2></div><div className="table-wrap"><table><thead><tr><th>Reference</th><th>Status</th><th>Submitted</th></tr></thead><tbody>{queue?.items?.length ? queue.items.map(item => <tr key={item.id}><td>{item.reference}</td><td>{item.status}</td><td>{item.submittedAtUtc ? new Date(item.submittedAtUtc).toLocaleString() : "—"}</td></tr>) : <tr><td colSpan={3} style={{ color:"#64748b" }}>No records available or administrator access is required.</td></tr>}</tbody></table></div></section></>;
}
