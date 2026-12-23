import Link from "next/link";
import { Brand } from "./Brand";

export function PublicFooter() {
  return (
    <footer className="footer">
      <div className="container-wide">
        <div className="footer-grid">
          <div>
            <Brand inverse />
            <p style={{ maxWidth:280, lineHeight:1.7, marginTop:16 }}>Trusted infrastructure for agricultural trade, supply chain operations and regulatory readiness.</p>
          </div>
          <div><h3>Platform</h3><Link href="/marketplace">Marketplace</Link><Link href="/for-buyers">For buyers</Link><Link href="/for-suppliers">For suppliers</Link></div>
          <div><h3>Services</h3><Link href="/trade-services">Trade services</Link><Link href="/compliance">Compliance</Link><Link href="/dashboard">Workspace</Link></div>
          <div><h3>Company</h3><Link href="/about">About us</Link><Link href="/login">Login</Link><Link href="/register">Register</Link></div>
        </div>
        <div className="footer-bottom">© 2026 AgriTrade Nexus. Platform assistance only; not government certification or legal advice.</div>
</div>
    </footer>
  );
}
