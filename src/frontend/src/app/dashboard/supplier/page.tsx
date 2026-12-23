export default function SupplierDashboard() {
  return <><div className="page-header"><div><div className="breadcrumb">Workspace / Supplier dashboard</div><h1>Supplier workspace</h1></div></div><div className="demo-note">Supplier metrics are unavailable. This view contains no simulated business values.</div><div className="kpi-grid">{["Active listings","Incoming RFQs","Submitted quotations","Confirmed orders"].map((label)=><article className="kpi-card" key={label}><span>{label}</span><strong>—</strong><small style={{color:"#94a3b8"}}>API unavailable</small></article>)}</div></>;
}
