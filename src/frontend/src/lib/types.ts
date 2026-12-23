export type ApiStatus = "connected" | "disconnected" | "unknown";

export type DemoRecord = {
  id: string;
  title: string;
  status: "Active" | "Under review" | "Pending" | "Closed" | "Planned";
  meta: string;
};
