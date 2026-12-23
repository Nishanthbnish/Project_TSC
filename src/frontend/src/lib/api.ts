const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5099";

export async function getApiHealth(path: "/health/live" | "/health/ready") {
  const controller = new AbortController();
  const timeout = window.setTimeout(() => controller.abort(), 8000);

  try {
    const response = await fetch(`${API_BASE_URL}${path}`, {
      method: "GET",
      signal: controller.signal,
      cache: "no-store",
    });

    if (!response.ok) throw new Error(`API request failed with status ${response.status}`);
    return await response.json() as { status: string; database?: string; timestampUtc: string };
  } finally {
    window.clearTimeout(timeout);
  }
}

export const apiConfig = { baseUrl: API_BASE_URL };
