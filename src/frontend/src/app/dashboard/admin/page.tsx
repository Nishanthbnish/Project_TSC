export default function AdminDashboard() {
  return <><div className="page-header"><div><div className="breadcrumb">Workspace / Administrator dashboard</div><h1>Platform operations</h1></div></div><div className="demo-note">Administrative metrics are unavailable until authorized platform APIs exist.</div><div className="kpi-grid">{["Verification backlog","Document reviews","Compliance exceptions","System health"].map((label)=><article className="kpi-card" key={label}><span>{label}</span><strong>—</strong><small style={{color:"#94a3b8"}}>API unavailable</small></article>)}</div></>;
}
