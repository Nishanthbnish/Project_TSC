export default function UnavailablePage() {
  return (
    <>
      <div className="page-header"><div><div className="breadcrumb">Workspace / Planned module</div><h1>Module unavailable</h1></div></div>
      <section className="panel" style={{ padding:28 }}>
        <h2 style={{ margin:"0 0 8px" }}>Backend dependency not implemented</h2>
        <p style={{ color:"#64748b", lineHeight:1.7 }}>This workspace feature is reserved for the next approved milestone. It is not a simulated operational page and no business data is represented.</p>
        <div className="status status-neutral" style={{ marginTop:12 }}>Planned</div>
      </section>
    </>
  );
}
