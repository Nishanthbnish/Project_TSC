"use client";

import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { useState } from "react";
import {
  Bell,
  Boxes,
  ChevronLeft,
  FileText,
  LayoutDashboard,
  Menu,
  PackageSearch,
  ReceiptIndianRupee,
  Search,
  Settings,
  ShieldCheck,
  ShoppingCart,
  Truck,
  UserRound,
  Users,
  Warehouse,
  ClipboardList,
  BarChart3,
  Factory,
} from "lucide-react";
import { Brand } from "./Brand";
import { ThemeToggle } from "./ThemeToggle";
import { logoutUser } from "@/lib/api";
import { GlobalSearch } from "./marketplace/GlobalSearch";

const navItems = [
  ["Dashboard", "/dashboard", LayoutDashboard],
  ["Marketplace", "/marketplace", PackageSearch],
  ["Products", "/dashboard/products", Boxes],
  ["Suppliers", "/dashboard/suppliers", Factory],
  ["Buyers", "/dashboard/buyers", Users],
  ["RFQs", "/dashboard/rfqs", ClipboardList],
  ["Quotations", "/dashboard/quotations", ReceiptIndianRupee],
  ["Orders", "/dashboard/orders", ShoppingCart],
  ["Inventory", "/dashboard/inventory", Warehouse],
  ["Compliance", "/dashboard/compliance", ShieldCheck],
  ["Quality & Traceability", "/dashboard/quality", Search],
  ["Documents", "/dashboard/documents", FileText],
  ["Shipments", "/dashboard/shipments", Truck],
  ["Payments", "/dashboard/payments", ReceiptIndianRupee],
  ["Reports", "/dashboard/reports", BarChart3],
  ["Settings", "/dashboard/settings", Settings],
  ["Verification", "/dashboard/verification", ShieldCheck],
  ["Verification review", "/dashboard/verification-admin", ShieldCheck],
  ["Catalog administration", "/dashboard/catalog-admin", Boxes],
] as const;

export function AppShell({ children }: { children: React.ReactNode }) {
  const pathname = usePathname();
  const router = useRouter();
  const [collapsed, setCollapsed] = useState(false);
  const [mobileOpen, setMobileOpen] = useState(false);

  const handleLogout = async () => {
    await logoutUser();
    router.push("/login");
  };

  return (
    <div className="app-shell">
      <aside className={`app-sidebar ${collapsed ? "collapsed" : ""} ${mobileOpen ? "open" : ""}`}>
        <div className="app-sidebar-inner">
          <div className="app-brand"><Brand inverse /><button type="button" aria-label="Collapse sidebar" onClick={() => setCollapsed(!collapsed)} style={{ marginLeft:"auto", border:0, background:"transparent", color:"white", cursor:"pointer" }}><ChevronLeft size={18} /></button></div>
          <nav className="app-nav" aria-label="Workspace navigation">
            {navItems.map(([label, href, Icon]) => {
              const active = pathname === href;
              const planned = ["/dashboard/products", "/dashboard/suppliers", "/dashboard/buyers", "/dashboard/rfqs", "/dashboard/quotations", "/dashboard/orders", "/dashboard/inventory", "/dashboard/compliance", "/dashboard/quality", "/dashboard/documents", "/dashboard/shipments", "/dashboard/payments", "/dashboard/reports"].includes(href);
              return <Link key={href} href={planned ? "/dashboard/unavailable" : href} className={`${active ? "active" : ""} ${planned ? "planned" : ""}`} onClick={() => setMobileOpen(false)}><Icon size={18}/>{!collapsed && <span>{label}</span>}</Link>;
            })}
          </nav>
        </div>
      </aside>
      <button className={`mobile-overlay ${mobileOpen ? "open" : ""}`} aria-label="Close navigation" onClick={() => setMobileOpen(false)} />
      <main className={`app-main ${collapsed ? "expanded" : ""}`}>
        <header className="app-topbar">
          <button className="icon-btn mobile-menu" type="button" aria-label="Open navigation" onClick={() => setMobileOpen(true)}><Menu size={19}/></button>
          <GlobalSearch />
          <div className="app-top-actions"><button className="icon-btn" aria-label="Notifications"><Bell size={18}/></button><button className="icon-btn" aria-label="User account" onClick={handleLogout}><UserRound size={18}/></button><ThemeToggle /></div>
        </header>
        <div className="app-content">{children}</div>
      </main>
    </div>
  );
}
