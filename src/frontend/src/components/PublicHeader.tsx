"use client";

import Link from "next/link";
import { Menu, X } from "lucide-react";
import { useState } from "react";
import { Brand } from "./Brand";
import { ThemeToggle } from "./ThemeToggle";

const links = [
	["Marketplace", "/marketplace"],
	["For Buyers", "/for-buyers"],
	["For Suppliers", "/for-suppliers"],
	["Trade Services", "/trade-services"],
	["Compliance", "/compliance"],
	["About", "/about"],
];

export function PublicHeader() {
	const [open, setOpen] = useState(false);

	return (
		<header className="header">
			<div className="container-wide nav-inner">
				<Link href="/" aria-label="AgriTrade Nexus home">
					<Brand />
				</Link>
				<nav className="desktop-nav" aria-label="Primary navigation">
					{links.map(([label, href]) => (
						<Link key={href} href={href}>
							{label}
						</Link>
					))}
				</nav>
				<div className="nav-actions">
					<ThemeToggle />
					<Link className="btn btn-secondary header-login" href="/login">
						Login
					</Link>
					<Link className="btn btn-primary" href="/register">
						Register
					</Link>
					<button
						className="icon-btn mobile-menu"
						type="button"
						aria-label="Toggle menu"
						aria-expanded={open}
						onClick={() => setOpen(!open)}
					>
						{open ? <X size={20} /> : <Menu size={20} />}
					</button>
				</div>
			</div>
			{open && (
				<nav
					className="container-wide"
					style={{ display: "grid", gap: 4, paddingBottom: 16 }}
					aria-label="Mobile navigation"
				>
					<Link href="/login" onClick={() => setOpen(false)} style={{ padding: "10px 12px" }}>
						Sign in
					</Link>
					{links.map(([label, href]) => (
						<Link
							key={href}
							href={href}
							onClick={() => setOpen(false)}
							style={{
								padding: "10px 12px",
								color: "inherit",
								textDecoration: "none",
							}}
						>
							{label}
						</Link>
					))}
				</nav>
			)}
		</header>
	);
}
