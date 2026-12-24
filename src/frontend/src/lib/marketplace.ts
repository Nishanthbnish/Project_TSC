import { apiRequest } from "./api";

export type PriceTier = { unitPrice: number | null; currencyCode: string; minimumQuantity: number; maximumQuantity: number | null; pricingModel: string; taxIncluded: boolean };
export type ListingCard = {
  id: string; reference: string; title: string; description: string | null; productId: string; productName: string; variantName: string; categoryName: string;
  supplierId: string; supplierName: string; originCountry: string; originRegion: string | null; grade: string | null; listingMode: string;
  minimumOrderQuantity: number; maximumOrderQuantity: number | null; unitId: string; unitCode: string; supplyCapacity: number; capacityPeriod: string;
  dispatchLeadTimeDays: number; publishedAtUtc: string | null; prices: PriceTier[]; isDemonstration: boolean;
};
export type Facet = { value: string; label: string; count: number };
export type ListingPage = { items: ListingCard[]; nextCursor: string | null; sort: string; facets: { categories: Facet[]; origins: Facet[]; listingModes: Facet[] } | null };
export type SupplierCard = { id: string; reference: string; name: string; country: string; stateOrProvince: string | null; description: string | null; website: string | null; businessRoles: string[]; visibleListingCount: number; isDemonstration: boolean };
export type SupplierPage = { items: SupplierCard[]; nextCursor: string | null };
export type SearchHit = { type: string; id: string; label: string; reference: string | null };
export type SavedListing = { listingId: string; available: boolean; listing: ListingCard | null };
export type SavedSupplier = { supplierId: string; available: boolean; supplier: SupplierCard | null };
export type Shortlist = { id: string; name: string; items: SavedListing[] };
export type SavedSearch = { id: string; name: string; criteria: Record<string, string | string[] | number | null>; createdAtUtc: string };

export type AttributeFilterOption = { code: string; name: string; dataType: string; options: string[] };
export type FilterOptions = { attributes: AttributeFilterOption[]; markets: string[] };

export const units = ["KG", "G", "MT", "L", "ML", "PIECE"].map((code, index) => ({ code, id: `20000000-0000-4000-8000-00000000000${index + 1}` }));
export const currencies = ["INR", "USD", "EUR", "AED", "GBP"];
export const searchKeys = ["q", "categoryId", "productId", "supplierId", "originCountry", "originRegion", "grade", "listingMode", "unitId", "maxMoq", "currency", "minPrice", "maxPrice", "maxLeadTimeDays", "processingMethod", "market", "quantity", "publishedFrom", "publishedTo", "updatedFrom", "updatedTo", "sort"];

const base = "/api/v1/marketplace";
const withQuery = (path: string, params: URLSearchParams) => (params.size ? `${path}?${params}` : path);

export function searchListings(query: string, cursor?: string) {
  const params = new URLSearchParams(query);
  if (cursor) params.set("cursor", cursor);
  else params.set("includeFacets", "true");
  return apiRequest<ListingPage>("GET", withQuery(`${base}/listings`, params));
}
export const getFilterOptions = () => apiRequest<FilterOptions>("GET", `${base}/filters`);
export const getListing = (id: string) => apiRequest<ListingCard>("GET", `${base}/listings/${encodeURIComponent(id)}`);
export const compareListings = (ids: string[]) =>
  apiRequest<{ items: ListingCard[]; unavailableCount: number }>("GET", withQuery(`${base}/compare`, new URLSearchParams(ids.map(id => ["id", id]))));
export function searchSuppliers(query: string, cursor?: string) {
  const params = new URLSearchParams(query);
  if (cursor) params.set("cursor", cursor);
  return apiRequest<SupplierPage>("GET", withQuery(`${base}/suppliers`, params));
}
export const getSupplier = (id: string) => apiRequest<SupplierCard>("GET", `${base}/suppliers/${encodeURIComponent(id)}`);
export const globalSearch = (q: string) => apiRequest<{ items: SearchHit[] }>("GET", withQuery(`${base}/search`, new URLSearchParams({ q })));

export const getSavedListings = () => apiRequest<SavedListing[]>("GET", `${base}/saved/listings`);
export const getSavedSuppliers = () => apiRequest<SavedSupplier[]>("GET", `${base}/saved/suppliers`);
export const getShortlists = () => apiRequest<Shortlist[]>("GET", `${base}/saved/shortlists`);
export const getSavedSearches = () => apiRequest<SavedSearch[]>("GET", `${base}/saved/searches`);
export const saveListing = (id: string) => apiRequest<void>("PUT", `${base}/saved/listings/${id}`);
export const removeSavedListing = (id: string) => apiRequest<void>("DELETE", `${base}/saved/listings/${id}`);
export const saveSupplier = (id: string) => apiRequest<void>("PUT", `${base}/saved/suppliers/${id}`);
export const removeSavedSupplier = (id: string) => apiRequest<void>("DELETE", `${base}/saved/suppliers/${id}`);
export const createShortlist = (name: string) => apiRequest<Shortlist>("POST", `${base}/saved/shortlists`, { name });
export const deleteShortlist = (id: string) => apiRequest<void>("DELETE", `${base}/saved/shortlists/${id}`);
export const addToShortlist = (shortlistId: string, listingId: string) => apiRequest<void>("PUT", `${base}/saved/shortlists/${shortlistId}/listings/${listingId}`);
export const removeFromShortlist = (shortlistId: string, listingId: string) => apiRequest<void>("DELETE", `${base}/saved/shortlists/${shortlistId}/listings/${listingId}`);
export const saveSearch = (name: string, criteria: Record<string, string | string[]>) => apiRequest<SavedSearch>("POST", `${base}/saved/searches`, { name, criteria });
export const deleteSavedSearch = (id: string) => apiRequest<void>("DELETE", `${base}/saved/searches/${id}`);
