export function StatusBadge({ children, tone = "neutral" }: { children: React.ReactNode; tone?: "green" | "amber" | "blue" | "neutral" }) {
  return <span className={`status status-${tone}`}>{children}</span>;
}
