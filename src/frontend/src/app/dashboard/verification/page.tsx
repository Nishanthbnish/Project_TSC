"use client";

import { useEffect, useState } from "react";
import { createVerificationApplication, getSession, getVerificationRequirements, submitVerificationApplication, uploadVerificationDocument } from "@/lib/api";

type VerificationRequirement = { id: string; code: string; name: string; classification: string };
type VerificationApplication = { id: string; reference: string; status: string; requirements?: Array<{ id: string }> };

export default function VerificationWorkspacePage() {
  const [organizationId, setOrganizationId] = useState("");
  const [application, setApplication] = useState<VerificationApplication | null>(null);
  const [requirements, setRequirements] = useState<VerificationRequirement[]>([]);
  const [file, setFile] = useState<File | null>(null);
  const [busy, setBusy] = useState(false);
  const [message, setMessage] = useState("");

  useEffect(() => {
    getSession().then(async session => {
      if (!session?.organizationId) { setMessage("Select an organization to open verification."); return; }
      setOrganizationId(session.organizationId);
      try { setRequirements(await getVerificationRequirements(session.organizationId)); } catch (caught) { setMessage(caught instanceof Error ? caught.message : "Unable to load requirements."); }
    });
  }, []);

  async function createApplication() {
    setBusy(true); setMessage("");
    try { setApplication(await createVerificationApplication(organizationId)); setMessage("Demonstration verification draft created."); }
    catch (caught) { setMessage(caught instanceof Error ? caught.message : "Unable to create verification application."); }
    finally { setBusy(false); }
  }

  async function upload() {
    if (!application || !file) { setMessage("Create a draft and select a document first."); return; }
    const requirement = application.requirements?.[0];
    if (!requirement) { setMessage("No applicable requirement is available."); return; }
    setBusy(true); setMessage("");
    try { await uploadVerificationDocument(application.id, requirement.id, "BusinessRegistration", file); setMessage("Document uploaded and development scan processing completed."); }
    catch (caught) { setMessage(caught instanceof Error ? caught.message : "Upload failed."); }
    finally { setBusy(false); }
  }

  async function submit() {
    if (!application) return;
    setBusy(true); setMessage("");
    try { setApplication(await submitVerificationApplication(application.id)); setMessage("Verification application submitted."); }
    catch (caught) { setMessage(caught instanceof Error ? caught.message : "Submission failed."); }
    finally { setBusy(false); }
  }

  return <><div className="page-header"><div><div className="breadcrumb">Workspace / Verification</div><h1>Organization verification</h1></div></div><div className="demo-note">Requirements marked as demonstration are local test rules, not government or regulatory approval.</div>{message && <div className="panel" style={{ padding:14, marginBottom:14 }}>{message}</div>}<section className="panel" style={{ padding:20 }}><div className="panel-header"><h2>Applicable requirements</h2></div><div style={{ padding:18 }}>{requirements.length === 0 ? <p style={{ color:"#64748b" }}>No requirements loaded.</p> : requirements.map(requirement => <article key={requirement.id} style={{ borderBottom:"1px solid #e2e8f0", padding:"12px 0" }}><strong>{requirement.name}</strong><div style={{ color:"#64748b", marginTop:4 }}>{requirement.code} · {requirement.classification} · Demonstration</div></article>)}</div></section><section className="panel" style={{ padding:20, marginTop:14 }}><h2>Verification application</h2>{application ? <div><p>Status: <strong>{application.status}</strong></p><p>Reference: <strong>{application.reference}</strong></p><div className="field"><label htmlFor="document">Supporting document</label><input id="document" type="file" accept="application/pdf,image/jpeg,image/png" onChange={event => setFile(event.target.files?.[0] ?? null)} /></div><div style={{ display:"flex", gap:10, marginTop:16 }}><button className="btn btn-secondary" type="button" disabled={busy} onClick={upload}>Upload evidence</button><button className="btn btn-primary" type="button" disabled={busy} onClick={submit}>Submit application</button></div></div> : <button className="btn btn-primary" type="button" disabled={busy || !organizationId} onClick={createApplication}>Create verification draft</button>}</section></>;
}
