import { Sprout } from "lucide-react";

export function Brand({ inverse = false }: { inverse?: boolean }) {
  return (
    <span className="brand" style={inverse ? { color: "#ffffff" } : undefined}>
      <span className="brand-mark" style={inverse ? { background: "#ffffff", color: "#14532d" } : undefined}>
        <Sprout size={20} strokeWidth={2.2} />
      </span>
      <span>AgriTrade Nexus</span>
    </span>
  );
}
