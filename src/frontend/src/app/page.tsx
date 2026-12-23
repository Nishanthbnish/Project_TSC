import Link from "next/link";
import {
  ArrowRight,
  BadgeCheck,
  Boxes,
  Check,
  ClipboardCheck,
  Factory,
  Leaf,
  MapPinned,
  Search,
  ShieldCheck,
  Truck,
  Wheat,
} from "lucide-react";
import { PublicHeader } from "@/components/PublicHeader";
import { PublicFooter } from "@/components/PublicFooter";

const categories = [
  [Wheat, "Spices & coffee", "High-value crops and plantation commodities"],
  [Leaf, "Rice, millets & pulses", "Staples with origin and grade visibility"],
  [Boxes, "Fresh & processed foods", "From harvest to qualified supply"],
  [Factory, "Packaging & inputs", "Materials supporting agricultural operations"],
];

const benefits = [
  [BadgeCheck, "Verified organizations", "Review business information and permitted verification evidence before engagement."],
  [Search, "Qualified discovery", "Search supply and requirements with product, quality and market filters."],
  [ClipboardCheck, "Structured transactions", "Move from RFQ and quotations to orders with recorded commercial history."],
  [Truck, "Connected execution", "Coordinate documents, quality evidence, logistics and delivery milestones."],
];

export default function Home() {
  return (
    <div className="site-shell">
      <PublicHeader />
      <main>
        <section className="hero">
          <div className="container-wide hero-grid">
            <div>
              <div className="eyebrow"><ShieldCheck size={16} /> Agricultural trade infrastructure</div>
              <h1>Trade with confidence across the <span>agri-food supply chain.</span></h1>
              <p className="hero-copy">AgriTrade Nexus connects verified buyers and suppliers, organizes commercial requirements and brings quality, compliance and logistics readiness into one enterprise workspace.</p>
              <div className="hero-actions">
                <Link className="btn btn-primary" href="/register">Register your organization <ArrowRight size={17} /></Link>
                <Link className="btn btn-secondary" href="/marketplace">Explore marketplace</Link>
              </div>
            </div>
            <div className="hero-panel" aria-label="Trade workflow preview">
              <div style={{ display:"flex", justifyContent:"space-between", alignItems:"center", marginBottom:14 }}>
                <strong>Trade readiness</strong><span className="status status-green">In progress</span>
              </div>
              <div className="trade-line">
                <div className="trade-node"><strong>Buyer requirement</strong><small>White pepper · 10 MT</small></div>
                <ArrowRight className="trade-arrow" size={22} />
                <div className="trade-node"><strong>Qualified supplier</strong><small>Verification evidence available</small></div>
              </div>
              <div className="trade-status"><BadgeCheck size={16} style={{ verticalAlign:"middle", marginRight:8 }} /> Commercial and document workflow organized</div>
            </div>
          </div>
        </section>

        <section className="section" id="categories">
          <div className="container-wide">
            <div className="section-heading"><div className="eyebrow">Marketplace</div><h2>Organized for agricultural commerce</h2><p>Discover supply capabilities and trading requirements across diverse product groups with structured specifications.</p></div>
            <div className="card-grid">
              {categories.map(([Icon, title, description]) => {
                const CategoryIcon = Icon as typeof Wheat;
                return <article className="category-card" key={title as string}><div className="card-icon"><CategoryIcon size={21} /></div><h3>{title as string}</h3><p>{description as string}</p></article>;
              })}
            </div>
          </div>
        </section>

        <section className="section section-soft">
          <div className="container-wide">
            <div className="section-heading"><div className="eyebrow">Platform value</div><h2>Built for qualified B2B trade</h2><p>Connect commercial decisions with the evidence and operational context required to execute responsibly.</p></div>
            <div className="card-grid">
              {benefits.map(([Icon, title, description]) => {
                const BenefitIcon = Icon as typeof BadgeCheck;
                return <article className="feature-card" key={title as string}><div className="card-icon"><BenefitIcon size={21} /></div><h3>{title as string}</h3><p>{description as string}</p></article>;
              })}
            </div>
          </div>
        </section>

        <section className="section">
          <div className="container-wide two-column">
            <div>
              <div className="eyebrow">Trade readiness</div>
              <h2 style={{ fontSize:"clamp(30px,4vw,44px)", lineHeight:1.1, letterSpacing:"-.035em", margin:"12px 0" }}>Compliance and quality at the center</h2>
              <p style={{ color:"#64748b", lineHeight:1.75 }}>Prepare domestic and international transactions with visible requirements, document evidence and human review.</p>
              <div className="check-list">
                {["Country and product-specific requirement checklists","Quality specifications and laboratory evidence","Lot, batch and shipment traceability","Document version history and expiry visibility"].map((item) => <div className="check-item" key={item}><Check size={18} /><span>{item}</span></div>)}
              </div>
            </div>
            <div className="hero-panel">
              <div className="eyebrow">Domestic and international</div>
              <h3 style={{ margin:"14px 0 8px" }}>One workflow, market-aware requirements</h3>
              <p style={{ color:"#64748b", lineHeight:1.7 }}>Plan trade for India and future operating markets while preserving the exact regulatory context evaluated for each transaction.</p>
              <div className="check-list"><div className="check-item"><MapPinned size={18}/><span>Origin and destination context</span></div><div className="check-item"><ShieldCheck size={18}/><span>Mandatory, conditional and advisory separation</span></div></div>
            </div>
          </div>
        </section>

        <section className="section section-soft">
          <div className="container-wide">
            <div className="section-heading"><div className="eyebrow">How it works</div><h2>From requirement to delivery</h2></div>
            <div className="process-grid">
              {[["01","Register","Create an organization profile and declare applicable business roles."],["02","Discover","Publish requirements or find relevant supplier capabilities."],["03","Negotiate","Compare quotations and preserve the commercial history."],["04","Execute","Coordinate documents, quality, shipment and delivery milestones."]].map(([number,title,copy]) => <article className="process-card" key={title}><span>{number}</span><h3>{title}</h3><p>{copy}</p></article>)}
            </div>
          </div>
        </section>

        <section className="section">
          <div className="container-wide">
            <div className="cta"><div><div className="eyebrow" style={{ color:"#bbf7d0" }}>Get started</div><h2 style={{ fontSize:34, margin:"10px 0" }}>Build a more trusted trade network</h2><p>Register as a buyer, supplier or an organization operating in multiple roles.</p></div><Link className="btn" style={{ background:"white", color:"#14532d", whiteSpace:"nowrap" }} href="/register">Create organization <ArrowRight size={17}/></Link></div>
          </div>
        </section>
      </main>
      <PublicFooter />
    </div>
  );
}
