"use client";

import { ArrowRight, PackageCheck, ShieldAlert, Truck } from "lucide-react";
import Link from "next/link";
import { StatusBadge } from "@/components/StatusBadge";
import { useEffect } from "react";
import { useRouter } from "next/navigation";
import { getSession } from "@/lib/api";

const kpis = [
	["Active RFQs", "—", "Backend not connected"],
	["Quotations", "—", "Backend not connected"],
	["Open orders", "—", "Backend not connected"],
	["Upcoming deliveries", "—", "Backend not connected"],
];

export default function DashboardPage() {
	const router = useRouter();

	useEffect(() => {
		getSession().then((session) => {
			if (!session) router.replace("/login");
		});
	}, [router]);

	return (
		<>
			<div className="page-header">
				<div>
					<div className="breadcrumb">Workspace / Dashboard</div>
					<h1>Buyer workspace</h1>
				</div>
				<Link className="btn btn-primary" href="/dashboard/unavailable">
					Create RFQ <ArrowRight size={16} />
				</Link>
			</div>
			<div className="demo-note">
				Live dashboard metrics are unavailable because organization, RFQ and order
				APIs have not been implemented. These cards show no simulated business
				values.
			</div>
			<div className="kpi-grid">
				{kpis.map(([label, value, note]) => (
					<article className="kpi-card" key={label}>
						<span>{label}</span>
						<strong>{value}</strong>
						<small style={{ color: "#94a3b8" }}>{note}</small>
					</article>
				))}
			</div>
			<div
				style={{
					display: "grid",
					gridTemplateColumns: "1.5fr 1fr",
					gap: 14,
					marginTop: 14,
				}}
			>
				<section className="panel">
					<div className="panel-header">
						<h2>Recent activity</h2>
						<StatusBadge tone="neutral">Unavailable</StatusBadge>
					</div>
					<div
						style={{
							padding: 22,
							color: "#64748b",
						}}
					>
						No live activity. This module requires authenticated organization and
						trading APIs.
					</div>
				</section>
				<section className="panel">
					<div className="panel-header">
						<h2>Readiness</h2>
					</div>
					<div
						style={{
							padding: 16,
							display: "grid",
							gap: 10,
						}}
					>
						<div className="check-item">
							<ShieldAlert size={18} />
							<span>Compliance API unavailable</span>
						</div>
						<div className="check-item">
							<Truck size={18} />
							<span>Shipment API unavailable</span>
						</div>
						<div className="check-item">
							<PackageCheck size={18} />
							<span>Order API unavailable</span>
						</div>
					</div>
				</section>
			</div>
		</>
	);
}
