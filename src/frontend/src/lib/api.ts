const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5099";

async function getCsrfToken() {
  const response = await fetch(`${API_BASE_URL}/api/v1/auth/csrf`, {
    credentials: "include",
    cache: "no-store",
  });
  if (!response.ok) throw new Error("Unable to initialize secure form protection.");
  return await response.json() as { headerName: string; requestToken: string };
}

async function apiMutate(path: string, body: unknown) {
  const csrf = await getCsrfToken();
  const response = await fetch(`${API_BASE_URL}${path}`, {
    method: "POST",
    credentials: "include",
    headers: {
      "Content-Type": "application/json",
      [csrf.headerName]: csrf.requestToken,
    },
    body: JSON.stringify(body),
  });

  const data = await response.json().catch(() => null);
  if (!response.ok) {
    throw new Error(data?.detail || data?.title || `Request failed with status ${response.status}`);
  }
  return data;
}

export async function registerUser(input: { firstName: string; lastName: string; email: string; password: string }) {
  return apiMutate("/api/v1/auth/register", input);
}

export async function loginUser(input: { email: string; password: string; rememberMe: boolean }) {
  return apiMutate("/api/v1/auth/login", input);
}

export async function logoutUser() {
  return apiMutate("/api/v1/auth/logout", {});
}

export async function getSession() {
  const response = await fetch(`${API_BASE_URL}/api/v1/auth/session`, {
    credentials: "include",
    cache: "no-store",
  });
  if (!response.ok) return null;
  return await response.json();
}

export async function createOrganization(input: {
  legalName: string;
  tradingName: string;
  organizationType: string;
  country: string;
  stateOrProvince?: string;
  districtOrCity?: string;
  registeredAddress?: string;
  postalCode?: string;
  businessEmail?: string;
  website?: string;
  businessRoles: string[];
}) {
  return apiMutate("/api/v1/organizations", input);
}

export async function getOrganizations() {
  const response = await fetch(`${API_BASE_URL}/api/v1/organizations`, {
    credentials: "include",
    cache: "no-store",
  });
  if (!response.ok) throw new Error("Unable to load organizations.");
  return await response.json();
}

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
