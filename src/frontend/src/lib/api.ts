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

export async function resendEmailVerification(email: string) {
  return apiMutate("/api/v1/auth/email-verification/resend", { email });
}

export async function verifyEmail(userId: string, token: string) {
  return apiMutate("/api/v1/auth/email-verification/verify", { userId, token });
}

export async function requestPasswordReset(email: string) {
  return apiMutate("/api/v1/auth/password-reset/request", { email });
}

export async function confirmPasswordReset(userId: string, token: string, newPassword: string) {
  return apiMutate("/api/v1/auth/password-reset/confirm", { userId, token, newPassword });
}

export async function getMfaStatus() {
  const response = await fetch(`${API_BASE_URL}/api/v1/auth/mfa/status`, { credentials: "include", cache: "no-store" });
  if (!response.ok) throw new Error("Unable to load MFA status.");
  return await response.json() as { enabled: boolean; hasRecoveryCodes: boolean };
}

export async function setupMfa() {
  const csrf = await getCsrfToken();
  const response = await fetch(`${API_BASE_URL}/api/v1/auth/mfa/setup`, {
    method: "POST", credentials: "include", headers: { "Content-Type": "application/json", [csrf.headerName]: csrf.requestToken }, body: "{}"
  });
  if (!response.ok) throw new Error("Unable to prepare MFA setup.");
  return await response.json() as { sharedKey: string; authenticatorUri: string };
}

export async function verifyMfa(code: string) {
  return apiMutate("/api/v1/auth/mfa/verify", { code });
}

export async function acceptOrganizationInvitation(organizationId: string, invitationId: string, token: string) {
  return apiMutate(`/api/v1/organizations/${organizationId}/invitations/${invitationId}/accept`, { token });
}

export async function loginUserMfa(code: string, rememberMe: boolean) {
  return apiMutate("/api/v1/auth/login/mfa", { code, rememberMe });
}

export async function getVerificationRequirements(organizationId: string) {
  const response = await fetch(`${API_BASE_URL}/api/v1/verification/requirements?organizationId=${encodeURIComponent(organizationId)}`, { credentials: "include", cache: "no-store" });
  if (!response.ok) throw new Error("Unable to load verification requirements.");
  return await response.json();
}

export async function createVerificationApplication(organizationId: string) {
  return apiMutate("/api/v1/verification/applications", { organizationId });
}

export async function getVerificationApplication(applicationId: string) {
  const response = await fetch(`${API_BASE_URL}/api/v1/verification/applications/${applicationId}`, { credentials: "include", cache: "no-store" });
  if (!response.ok) throw new Error("Unable to load verification application.");
  return await response.json();
}

export async function submitVerificationApplication(applicationId: string) {
  return apiMutate(`/api/v1/verification/applications/${applicationId}/submit`, {});
}

export async function uploadVerificationDocument(applicationId: string, applicationRequirementId: string, category: string, file: File) {
  const csrf = await getCsrfToken();
  const form = new FormData();
  form.append("applicationRequirementId", applicationRequirementId);
  form.append("category", category);
  form.append("file", file);

  const response = await fetch(`${API_BASE_URL}/api/v1/verification/applications/${applicationId}/documents`, {
    method: "POST",
    credentials: "include",
    headers: { [csrf.headerName]: csrf.requestToken },
    body: form,
  });
  const data = await response.json().catch(() => null);
  if (!response.ok) throw new Error(data?.detail || data?.title || data?.status || "Document upload failed.");
  return data;
}

export async function getTradingEligibility(organizationId: string) {
  const response = await fetch(`${API_BASE_URL}/api/v1/verification/organizations/${organizationId}/eligibility`, { credentials: "include", cache: "no-store" });
  if (!response.ok) throw new Error("Unable to load trading eligibility.");
  return await response.json();
}

export async function listVerificationApplications(status?: string) {
  const query = status ? `?status=${encodeURIComponent(status)}&pageSize=20` : "?pageSize=20";
  const response = await fetch(`${API_BASE_URL}/api/v1/verification/applications${query}`, { credentials: "include", cache: "no-store" });
  if (!response.ok) throw new Error("Unable to load verification review queue.");
  return await response.json();
}

export const apiConfig = { baseUrl: API_BASE_URL };
