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
  const controller = new AbortController();
  const timeout = window.setTimeout(() => controller.abort(), 3000);
  try {
    const response = await fetch(`${API_BASE_URL}/api/v1/auth/session`, {
      credentials: "include",
      cache: "no-store",
      signal: controller.signal,
    });
    if (!response.ok) return null;
    return await response.json();
  } catch {
    return null;
  } finally {
    window.clearTimeout(timeout);
  }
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

export async function getCatalogCategories(activeOnly = true) {
  const response = await fetch(`${API_BASE_URL}/api/v1/catalog/categories?activeOnly=${activeOnly}`, { credentials: "include", cache: "no-store" });
  if (!response.ok) throw new Error("Unable to load catalog categories.");
  return await response.json();
}

export async function searchCatalog(input: { q?: string; reference?: string; categoryId?: string; createdFrom?: string; createdTo?: string; pageSize?: number; cursor?: string } = {}) {
  const params = new URLSearchParams();
  if (input.q) params.set("q", input.q);
  if (input.reference) params.set("reference", input.reference);
  if (input.categoryId) params.set("categoryId", input.categoryId);
  if (input.createdFrom) params.set("createdFrom", input.createdFrom);
  if (input.createdTo) params.set("createdTo", input.createdTo);
  params.set("pageSize", String(input.pageSize ?? 20));
  if (input.cursor) params.set("cursor", input.cursor);
  const response = await fetch(`${API_BASE_URL}/api/v1/catalog/products?${params.toString()}`, { credentials: "include", cache: "no-store" });
  if (!response.ok) throw new Error("Unable to search the catalog.");
  return await response.json();
}

export async function getCatalogProduct(productId: string) {
  const response = await fetch(`${API_BASE_URL}/api/v1/catalog/products/${productId}`, { credentials: "include", cache: "no-store" });
  if (!response.ok) throw new Error("Unable to load product details.");
  return await response.json();
}

export async function getCatalogAttributes(categoryId?: string) {
  const params = categoryId ? `?categoryId=${encodeURIComponent(categoryId)}` : "";
  const response = await fetch(`${API_BASE_URL}/api/v1/catalog/attributes${params}`, { credentials: "include", cache: "no-store" });
  if (!response.ok) throw new Error("Unable to load catalog attributes.");
  return await response.json();
}

export async function createCatalogCategory(input: { code: string; name: string; parentCategoryId?: string | null; description?: string; displayOrder: number }) {
  return apiMutate("/api/v1/catalog/categories", input);
}

export async function updateCatalogCategory(categoryId: string, input: { code: string; name: string; parentCategoryId?: string | null; description?: string; displayOrder: number; isActive: boolean }) {
  const csrf = await getCsrfToken();
  const response = await fetch(`${API_BASE_URL}/api/v1/catalog/categories/${categoryId}`, {
    method: "PUT", credentials: "include", headers: { "Content-Type": "application/json", [csrf.headerName]: csrf.requestToken }, body: JSON.stringify(input)
  });
  const data = await response.json().catch(() => null);
  if (!response.ok) throw new Error(data?.detail || data?.status || "Unable to update category.");
  return data;
}

export async function createCatalogProduct(input: { reference: string; canonicalName: string; scientificName?: string; categoryId: string; description?: string; productType: string; aliases: string[] }) {
  return apiMutate("/api/v1/catalog/products", input);
}

export async function updateCatalogProduct(productId: string, input: { canonicalName: string; scientificName?: string; categoryId: string; description?: string; productType: string }) {
  const csrf = await getCsrfToken();
  const response = await fetch(`${API_BASE_URL}/api/v1/catalog/products/${productId}`, {
    method: "PUT", credentials: "include", headers: { "Content-Type": "application/json", [csrf.headerName]: csrf.requestToken }, body: JSON.stringify(input)
  });
  const data = await response.json().catch(() => null);
  if (!response.ok) throw new Error(data?.detail || data?.status || "Unable to update product.");
  return data;
}

export async function reviewCatalogProduct(productId: string, action: string, reason?: string) {
  return apiMutate(`/api/v1/catalog/products/${productId}/review`, { action, reason });
}

export async function createCatalogVariant(productId: string, input: { reference: string; name: string; description?: string }) {
  return apiMutate(`/api/v1/catalog/products/${productId}/variants`, input);
}

export async function createCatalogAttribute(input: { categoryId?: string | null; code: string; displayName: string; dataType: string; unitOfMeasureId?: string | null; isMandatory: boolean; isFilterable: boolean; isSearchable: boolean; minimumValue?: number | null; maximumValue?: number | null; displayOrder: number }) {
  return apiMutate("/api/v1/catalog/attributes", input);
}

export async function uploadCatalogMedia(productId: string, file: File, alternativeText: string, isPrimary: boolean, displayOrder: number) {
  const csrf = await getCsrfToken();
  const form = new FormData();
  form.append("file", file);
  form.append("alternativeText", alternativeText);
  form.append("isPrimary", String(isPrimary));
  form.append("displayOrder", String(displayOrder));
  const response = await fetch(`${API_BASE_URL}/api/v1/catalog/products/${productId}/media`, {
    method: "POST", credentials: "include", headers: { [csrf.headerName]: csrf.requestToken }, body: form
  });
  const data = await response.json().catch(() => null);
  if (!response.ok) throw new Error(data?.detail || data?.status || "Unable to upload catalog media.");
  return data;
}

export async function createSupplierListing(organizationId: string, input: unknown) {
  return apiMutate(`/api/v1/listings?organizationId=${encodeURIComponent(organizationId)}`, input);
}

export async function listSupplierListings(organizationId: string, status?: string, cursor?: string) {
  const params = new URLSearchParams({ organizationId, pageSize: "20" });
  if (status) params.set("status", status);
  if (cursor) params.set("cursor", cursor);
  const response = await fetch(`${API_BASE_URL}/api/v1/listings?${params.toString()}`, { credentials: "include", cache: "no-store" });
  if (!response.ok) throw new Error("Unable to load supplier listings.");
  return await response.json();
}

export async function addListingPrice(organizationId: string, listingId: string, input: unknown) {
  return apiMutate(`/api/v1/listings/${listingId}/prices?organizationId=${encodeURIComponent(organizationId)}`, input);
}

export async function publishSupplierListing(organizationId: string, listingId: string, reason?: string) {
  return apiMutate(`/api/v1/listings/${listingId}/publish?organizationId=${encodeURIComponent(organizationId)}`, { action: "Publish", reason });
}

export async function createInventoryWarehouse(organizationId: string, input: unknown) {
  return apiMutate(`/api/v1/inventory/warehouses?organizationId=${encodeURIComponent(organizationId)}`, input);
}

export async function listInventoryWarehouses(organizationId: string) {
  const response = await fetch(`${API_BASE_URL}/api/v1/inventory/warehouses?organizationId=${encodeURIComponent(organizationId)}`, { credentials: "include", cache: "no-store" });
  if (!response.ok) throw new Error("Unable to load warehouses.");
  return await response.json();
}

export async function createInventoryLot(organizationId: string, input: unknown) {
  return apiMutate(`/api/v1/inventory/lots?organizationId=${encodeURIComponent(organizationId)}`, input);
}

export async function listInventoryLots(organizationId: string, warehouseId?: string, productVariantId?: string) {
  const params = new URLSearchParams({ organizationId, pageSize: "20" });
  if (warehouseId) params.set("warehouseId", warehouseId);
  if (productVariantId) params.set("productVariantId", productVariantId);
  const response = await fetch(`${API_BASE_URL}/api/v1/inventory/lots?${params.toString()}`, { credentials: "include", cache: "no-store" });
  if (!response.ok) throw new Error("Unable to load inventory lots.");
  return await response.json();
}

export async function reserveInventoryLot(organizationId: string, lotId: string, input: unknown) {
  return apiMutate(`/api/v1/inventory/lots/${lotId}/reservations?organizationId=${encodeURIComponent(organizationId)}`, input);
}

export async function releaseInventoryReservation(organizationId: string, reservationId: string, reason?: string) {
  return apiMutate(`/api/v1/inventory/reservations/${reservationId}/release?organizationId=${encodeURIComponent(organizationId)}`, { reason });
}

export async function apiRequest<T>(method: "GET" | "POST" | "PUT" | "DELETE", path: string, body?: unknown): Promise<T> {
  const headers: Record<string, string> = {};
  if (method !== "GET") {
    const csrf = await getCsrfToken();
    headers[csrf.headerName] = csrf.requestToken;
  }
  if (body !== undefined) headers["Content-Type"] = "application/json";

  const response = await fetch(`${API_BASE_URL}${path}`, {
    method,
    credentials: "include",
    cache: "no-store",
    headers,
    body: body === undefined ? undefined : JSON.stringify(body),
  });
  const data = response.status === 204 ? undefined : await response.json().catch(() => null);
  if (!response.ok) {
    const validation = data?.errors ? Object.values(data.errors).flat().join(" ") : "";
    if (response.status === 401) throw new Error("Sign in to continue.");
    if (response.status === 429) throw new Error("Too many requests. Wait a moment and try again.");
    throw new Error(data?.detail || validation || data?.title || `Request failed with status ${response.status}`);
  }
  return data as T;
}

export const apiConfig = { baseUrl: API_BASE_URL };
