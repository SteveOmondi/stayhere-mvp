import { loadConfig, loadOwnerProfile } from "./config";

export class ApiError extends Error {
  status: number; body: string;
  constructor(status: number, body: string) {
    super(`HTTP ${status}: ${body.slice(0, 300)}`);
    this.status = status; this.body = body;
  }

  /** A short, user-facing message safe to render directly — prefers a clear explanation for
   * common statuses over the raw backend response, which can be empty, plain-text "Forbidden",
   * or a stringified JSON blob never meant for display. */
  get userMessage(): string {
    if (this.status === 403) return "You don't have permission to access this functionality.";
    if (this.status === 401) return "You need to sign in to do that.";
    if (!this.body) return "Something went wrong. Please try again.";
    return this.body;
  }
}

/* ── Console logging ────────────────────────────────────── */
function logReq(method: string, url: string, body?: unknown, hdrs?: Record<string, string>) {
  const s = "color:#0d9488;font-weight:bold;font-size:11px";
  console.group(`%c▶ ${method} ${url}`, s);
  if (hdrs) { const safe = { ...hdrs }; if (safe.Authorization) safe.Authorization = safe.Authorization.slice(0,35)+"…"; console.log("Headers:", safe); }
  if (body !== undefined) console.log("Body:", body);
  console.groupEnd();
}
function logRes(method: string, url: string, status: number, body: unknown, ms: number) {
  const ok = status >= 200 && status < 300;
  console.group(`%c◀ ${status} ${method} ${url}  (+${ms}ms)`, ok ? "color:#10b981;font-weight:bold;font-size:11px" : "color:#ef4444;font-weight:bold;font-size:11px");
  console.log("Response:", body);
  console.groupEnd();
}

async function parseBody(res: Response): Promise<unknown> {
  const t = await res.text();
  if (!t) return undefined;
  try { return JSON.parse(t); } catch { return t; }
}

type Opts = { method?: string; body?: unknown; bearer?: string };

async function req<T>(base: string, path: string, opts: Opts = {}): Promise<T> {
  const url = `${base.replace(/\/$/, "")}/${path.replace(/^\//, "")}`;
  const cfg = loadConfig();
  const method = opts.method ?? "GET";
  const headers: Record<string, string> = { Accept: "application/json" };
  if (opts.body !== undefined) headers["Content-Type"] = "application/json";
  if (opts.bearer) headers["Authorization"] = `Bearer ${opts.bearer}`;
  else if (cfg.authToken) headers["Authorization"] = `Bearer ${cfg.authToken}`;
  // Required by SKIP_AUTH=true local dev mode: backend reads this as the caller's PropertyOwner ID.
  const ownerId = loadOwnerProfile()?.id;
  if (ownerId) headers["X-User-Id"] = String(ownerId);

  logReq(method, url, opts.body, headers);
  const t0 = Date.now();
  let res: Response;
  try { res = await fetch(url, { method, headers, body: opts.body !== undefined ? JSON.stringify(opts.body) : undefined }); }
  catch (err) { console.error(`✖ NETWORK ERROR ${method} ${url}`, err); throw err; }

  const parsed = await parseBody(res);
  logRes(method, url, res.status, parsed, Date.now() - t0);
  if (res.status === 204) return undefined as T;
  if (res.status === 401) window.dispatchEvent(new CustomEvent("sh:unauthorized"));
  if (!res.ok) {
    // Every backend error body is JSON `{ error: "..." }` (see AuthenticationMiddleware /
    // CreateErrorResponse helpers) - surface that plain message instead of a raw JSON blob.
    const errorField = parsed && typeof parsed === "object" && typeof (parsed as Record<string, unknown>).error === "string"
      ? (parsed as Record<string, unknown>).error as string
      : undefined;
    throw new ApiError(res.status, errorField ?? (typeof parsed === "string" ? parsed : JSON.stringify(parsed)));
  }
  return parsed as T;
}

/* ══ Auth ══════════════════════════════════════════════════ */
export const authApi = {
  login: (body: { email?: string; phoneNumber?: string }) =>
    req<Record<string, unknown>>(loadConfig().authApiBase, "login", { method: "POST", body }),
  verifyOtp: (body: { otp: string; PhoneNumber?: string; Email?: string }) =>
    req<{ succeeded: boolean; message?: string; token?: string; user?: Record<string, unknown> }>(
      loadConfig().authApiBase, "verifyotp", { method: "POST", body }),
  /** POST /auth/signup — register a new user (no role). Onboarding is admin-only. */
  signup: (body: { email: string; phoneNumber?: string; fullName: string; userType?: string }) =>
    req<Record<string, unknown>>(loadConfig().authApiBase, "signup", { method: "POST", body }),
};

/* ══ Property Owner ════════════════════════════════════════ */
export const ownerApi = {
  getByUserId: (userId: string) =>
    req<Record<string, unknown>>(loadConfig().ownerApiBase, `owners/user/${userId}`),
  get: (id: string) =>
    req<Record<string, unknown>>(loadConfig().ownerApiBase, `owners/${id}`),
  update: (id: string, body: Record<string, unknown>) =>
    req<unknown>(loadConfig().ownerApiBase, `owners/${id}`, { method: "PUT", body }),
  wallet: (id: string) =>
    req<Record<string, unknown>>(loadConfig().ownerApiBase, `owners/${id}/wallet`),
  agents: (id: string) =>
    req<unknown[]>(loadConfig().ownerApiBase, `owners/${id}/agents`),
  createAgent: (id: string, body: Record<string, unknown>) =>
    req<unknown>(loadConfig().ownerApiBase, `owners/${id}/agents`, { method: "POST", body }),
  getAgent: (agentId: string) =>
    req<unknown>(loadConfig().ownerApiBase, `agents/${agentId}`),
  caretakers: (id: string) =>
    req<unknown[]>(loadConfig().ownerApiBase, `owners/${id}/caretakers`),
  createCaretaker: (id: string, body: Record<string, unknown>) =>
    req<unknown>(loadConfig().ownerApiBase, `owners/${id}/caretakers`, { method: "POST", body }),
  getCaretaker: (cId: string) =>
    req<unknown>(loadConfig().ownerApiBase, `caretakers/${cId}`),
  listings: (id: string, page = 1, pageSize = 20) =>
    req<unknown>(loadConfig().ownerApiBase, `owners/${id}/listings?page=${page}&pageSize=${pageSize}`),
};

/* ══ Properties ════════════════════════════════════════════ */
export const propertiesApi = {
  byOwner: (ownerId: string, page = 1, pageSize = 50) =>
    req<unknown>(loadConfig().propertyApiBase, `properties/owner/${ownerId}?page=${page}&pageSize=${pageSize}`),
  get: (id: string) =>
    req<unknown>(loadConfig().propertyApiBase, `properties/${id}`),
  create: (body: Record<string, unknown>) =>
    req<unknown>(loadConfig().propertyApiBase, `properties`, { method: "POST", body }),
  update: (id: string, body: Record<string, unknown>) =>
    req<unknown>(loadConfig().propertyApiBase, `properties/${id}`, { method: "PUT", body }),
  delete: (id: string) =>
    req<unknown>(loadConfig().propertyApiBase, `properties/${id}`, { method: "DELETE" }),
};

/* ══ Listings ══════════════════════════════════════════════ */
export const listingsApi = {
  byOwner: (ownerId: string, page = 1, pageSize = 50) =>
    req<unknown>(loadConfig().propertyApiBase, `listings/owner/${ownerId}?page=${page}&pageSize=${pageSize}`),
  byProperty: (propertyId: string, page = 1, pageSize = 50) =>
    req<unknown>(loadConfig().propertyApiBase, `listings/property/${propertyId}?page=${page}&pageSize=${pageSize}`),
  get: (id: string) =>
    req<unknown>(loadConfig().propertyApiBase, `listings/${id}`),
  available: () =>
    req<unknown>(loadConfig().propertyApiBase, `listings/available`),
  search: (body: Record<string, unknown>) =>
    req<unknown>(loadConfig().propertyApiBase, `listings/search`, { method: "POST", body }),
  createFromProperty: (propertyId: string, body: Record<string, unknown>) =>
    req<unknown>(loadConfig().propertyApiBase, `properties/${propertyId}/listings`, { method: "POST", body }),
  update: (id: string, body: Record<string, unknown>) =>
    req<unknown>(loadConfig().propertyApiBase, `listings/${id}`, { method: "PUT", body }),
  updateAvailability: (id: string, body: { availabilityStatus: string }) =>
    req<unknown>(loadConfig().propertyApiBase, `listings/${id}/availability`, { method: "PATCH", body }),
  delete: (id: string) =>
    req<unknown>(loadConfig().propertyApiBase, `listings/${id}`, { method: "DELETE" }),
  assignAgent: (id: string, body: { agentId: string }) =>
    req<unknown>(loadConfig().propertyApiBase, `listings/${id}/agent`, { method: "POST", body }),
  removeAgent: (id: string) =>
    req<unknown>(loadConfig().propertyApiBase, `listings/${id}/agent`, { method: "DELETE" }),
  assignCaretaker: (id: string, body: { caretakerId: string }) =>
    req<unknown>(loadConfig().propertyApiBase, `listings/${id}/caretaker`, { method: "POST", body }),
  removeCaretaker: (id: string) =>
    req<unknown>(loadConfig().propertyApiBase, `listings/${id}/caretaker`, { method: "DELETE" }),
  incrementViews: (id: string) =>
    req<unknown>(loadConfig().propertyApiBase, `listings/${id}/view`, { method: "POST" }),
};

/* ══ Customers / Tenants ═══════════════════════════════════ */
export const customersApi = {
  list: () =>
    req<unknown[]>(loadConfig().customerApiBase, "list"),
  /** Get all tenants across all of this owner's listings (scoped by auth user ID). */
  byOwner: (ownerId: string) =>
    req<unknown[]>(loadConfig().customerApiBase, `by-owner/${ownerId}`),
  /** Get tenants in a specific property (by property GUID). */
  byProperty: (propertyId: string) =>
    req<unknown[]>(loadConfig().customerApiBase, `by-property/${propertyId}`),
  /** Get tenants for a specific listing (existing route). */
  byListing: (listingId: string) =>
    req<unknown[]>(loadConfig().customerApiBase, `../listings/${listingId}/customers`),
  get: (id: string) =>
    req<unknown>(loadConfig().customerApiBase, `${id}`),
  documents: (id: string) =>
    req<unknown[]>(loadConfig().customerApiBase, `${id}/documents`),
  addDocument: (id: string, body: Record<string, unknown>) =>
    req<unknown>(loadConfig().customerApiBase, `${id}/documents`, { method: "POST", body }),
  update: (id: string, body: Record<string, unknown>) =>
    req<unknown>(loadConfig().customerApiBase, `${id}`, { method: "PUT", body }),
  deactivate: (id: string) =>
    req<unknown>(loadConfig().customerApiBase, `${id}/deactivate`, { method: "POST" }),
  properties: (id: string) =>
    req<unknown[]>(loadConfig().customerApiBase, `${id}/properties`),
  attachProperty: (id: string, body: Record<string, unknown>) =>
    req<unknown>(loadConfig().customerApiBase, `${id}/properties`, { method: "POST", body }),
};

/* ══ Viewing Bookings ══════════════════════════════════════ */
export type ViewingBooking = {
  id: string; listingId: string; customerId: string; viewingBookingId?: string;
  preferredDate: string; preferredTime: string; viewingType: string;
  status: string; notes?: string; ownerNotes?: string; meetingLink?: string;
  contactPhone?: string; createdAt: string; updatedAt: string;
  listingTitle?: string; listingCode?: string; customerName?: string; customerEmail?: string;
};

export const bookingApi = {
  byListing: (listingId: string) =>
    req<ViewingBooking[]>(loadConfig().propertyApiBase, `bookings/listing/${listingId}`),
  byOwner: (ownerId: string) =>
    req<ViewingBooking[]>(loadConfig().propertyApiBase, `bookings/owner/${ownerId}`),
  getById: (id: string) =>
    req<ViewingBooking>(loadConfig().propertyApiBase, `bookings/${id}`),
  confirm: (id: string, body?: { ownerNotes?: string; meetingLink?: string }) =>
    req<ViewingBooking>(loadConfig().propertyApiBase, `bookings/${id}/confirm`, { method: "PATCH", body }),
  complete: (id: string) =>
    req<ViewingBooking>(loadConfig().propertyApiBase, `bookings/${id}/complete`, { method: "PATCH" }),
  cancel: (id: string, body?: { ownerNotes?: string }) =>
    req<ViewingBooking>(loadConfig().propertyApiBase, `bookings/${id}/cancel`, { method: "PATCH", body }),
};

/* ══ Short-Stay Bookings — a lighter sibling of applicationApi/TenantApplication, for
   ListingType.ShortStay nightly stays. Read-only here: the owner portal just needs visibility
   (who's arriving, when, verification status) - no manual date-blocking UI in this pass. ══ */
export type ShortStayBookingDoc = { id: string; documentType: string; fileUrl: string; fileName?: string; uploadedAt: string };

export type ShortStayBooking = {
  id: string; listingId: string; customerId: string;
  checkInDate: string; checkOutDate: string; nights: number;
  guestName: string; guestPhone: string; guestEmail: string;
  numberOfGuests: number; specialRequests?: string;
  bookingFeeAmount: number; currency: string;
  status: "PendingPayment" | "Confirmed" | "Cancelled" | "Completed";
  cancellationReason?: string; documentsSubmittedAt?: string;
  createdAt: string; updatedAt: string; confirmedAt?: string;
  listingTitle?: string; listingCode?: string; listingPrice?: number;
  documents?: ShortStayBookingDoc[];
  payments?: RentalPayment[];
};

export const shortStayApi = {
  byOwner: (ownerId: string) =>
    req<ShortStayBooking[]>(loadConfig().propertyApiBase, `short-stay-bookings/owner/${ownerId}`),
  getById: (id: string) =>
    req<ShortStayBooking>(loadConfig().propertyApiBase, `short-stay-bookings/${id}`),
};

/* ══ Enquiries ════════════════════════════════════════════════
   The only channel an owner and a customer ever talk through. Never returns the customer's
   phone/email - just their display name and the message thread. ══ */
export type EnquirySummary = {
  id: string; listingId: string; status: string;
  createdAt: string; lastMessageAt: string; lastMessagePreview?: string;
  unreadCount: number; customerName?: string;
  listingTitle?: string; listingCode?: string; listingImageUrl?: string;
  listingPrice?: number; listingCurrency?: string; listingLocation?: string;
};

export type EnquiryMessage = {
  id: string; enquiryId: string; senderRole: "Customer" | "Owner"; body: string; createdAt: string;
};

export const enquiryApi = {
  ownerMine: () => req<EnquirySummary[]>(loadConfig().propertyApiBase, "enquiries/owner/mine"),
  getMessages: (id: string, after?: string) =>
    req<EnquiryMessage[]>(loadConfig().propertyApiBase, `enquiries/${id}/messages${after ? `?after=${encodeURIComponent(after)}` : ""}`),
  sendMessage: (id: string, body: string) =>
    req<EnquiryMessage>(loadConfig().propertyApiBase, `enquiries/${id}/messages`, { method: "POST", body: { body } }),
  markRead: (id: string) =>
    req<{ success: boolean }>(loadConfig().propertyApiBase, `enquiries/${id}/read`, { method: "PATCH" }),
};

/* ══ Tenant Applications ════════════════════════════════════ */
export type ApplicationDocument = {
  id: string; applicationId: string; documentType: string;
  fileUrl: string; fileName?: string; uploadedAt: string;
};

export type TenantApplication = {
  id: string; listingId: string; customerId: string; viewingBookingId?: string;
  status: string; statusLabel?: string; rejectionReason?: string; reviewedAt?: string; reviewedBy?: string;
  termsAcceptedAt?: string; digitalSignatureUrl?: string;
  createdAt: string; updatedAt: string;
  documents?: ApplicationDocument[];
  payments?: RentalPayment[];
  listingTitle?: string; listingCode?: string;
  customerName?: string; customerEmail?: string; customerPhone?: string;
};

export const applicationApi = {
  byListing: (listingId: string) =>
    req<TenantApplication[]>(loadConfig().propertyApiBase, `applications/listing/${listingId}`),
  byOwner: (ownerId: string) =>
    req<TenantApplication[]>(loadConfig().propertyApiBase, `applications/owner/${ownerId}`),
  getById: (id: string) =>
    req<TenantApplication>(loadConfig().propertyApiBase, `applications/${id}`),
  /** Pre-screen gate: approve or reject the applicant before any documents are requested. */
  prescreen: (id: string, body: { decision: "Approved" | "Rejected"; reason?: string; reviewerEmail?: string }) =>
    req<TenantApplication>(loadConfig().propertyApiBase, `applications/${id}/prescreen`, { method: "PATCH", body }),
  /** Document-review gate: approve or reject after documents have been submitted. */
  review: (id: string, body: { decision: "Approved" | "Rejected"; reason?: string; reviewerEmail?: string }) =>
    req<TenantApplication>(loadConfig().propertyApiBase, `applications/${id}/review`, { method: "PATCH", body }),
  cancel: (id: string) =>
    req<TenantApplication>(loadConfig().propertyApiBase, `applications/${id}/cancel`, { method: "PATCH" }),
};

/* ══ Property Terms ════════════════════════════════════════ */
export type PropertyTerms = {
  id: string; listingId: string; title: string; isActive: boolean;
  termsContent?: string; houseRules?: string; paymentTerms?: string;
  noticePeriod?: string; petPolicy?: string; maintenancePolicy?: string;
  minimumLeasePeriod?: string;
  securityDepositTerms?: string; securityDeposit?: number; adminFee?: number;
  waterDeposit?: number; electricityDeposit?: number; tokenDeposit?: number; garbageDeposit?: number;
  currency?: string;
  /** @deprecated Legacy, read-only — no longer editable. Payment routing uses platformPaybill + listingAccountReference. */
  mpesaPaybill?: string; mpesaTill?: string; mpesaAccountNumber?: string;
  /** Read-only, computed: the one shared platform M-Pesa paybill (from Mpesa:ShortCode config). */
  readonly platformPaybill?: string;
  /** Read-only, computed: this listing's own ListingCode, used as the M-Pesa account reference. */
  readonly listingAccountReference?: string;
  bankName?: string; bankAccountName?: string; bankAccountNumber?: string;
  bankBranch?: string; paymentInstructions?: string;
  onboardingInstructions?: string; accessInstructions?: string; itemsToCarry?: string;
  createdAt: string; updatedAt: string;
};

export type UpsertTermsBody = Partial<Omit<PropertyTerms, "id" | "listingId" | "isActive" | "createdAt" | "updatedAt" | "platformPaybill" | "listingAccountReference">>;

export const termsApi = {
  getByListing: (listingId: string) =>
    req<PropertyTerms>(loadConfig().propertyApiBase, `listings/${listingId}/terms`),
  create: (listingId: string, body: UpsertTermsBody) =>
    req<PropertyTerms>(loadConfig().propertyApiBase, `listings/${listingId}/terms`, { method: "POST", body }),
  update: (listingId: string, id: string, body: UpsertTermsBody) =>
    req<PropertyTerms>(loadConfig().propertyApiBase, `listings/${listingId}/terms/${id}`, { method: "PUT", body }),
  delete: (id: string) =>
    req<void>(loadConfig().propertyApiBase, `terms/${id}`, { method: "DELETE" }),
};

/* ══ Payments ══════════════════════════════════════════════ */
export type RentalPayment = {
  id: string; applicationId: string; paymentType: string;
  method: string; amount: number; currency: string;
  status: string; reference?: string;
  mpesaCheckoutRequestId?: string; mpesaReceiptNumber?: string;
  createdAt: string; confirmedAt?: string;
};

export const paymentApi = {
  getStatus: (applicationId: string) =>
    req<RentalPayment[]>(loadConfig().propertyApiBase, `applications/${applicationId}/payment/status`),
  confirm: (paymentId: string) =>
    req<RentalPayment>(loadConfig().propertyApiBase, `payments/${paymentId}/confirm`, { method: "PATCH" }),
};

/** GET payments/owner/{ownerId} — PaymentsService's read-only reconciliation list, scoped to
 * this owner's own payments (routed via RentalPayment.OwnerId, resolved at confirmation/match
 * time). Separate from paymentApi above, which targets propertyApiBase/applications/{id} for an
 * individual application's payment status rather than the owner's full payment history. */
export const ownerPaymentsApi = {
  list: (ownerId: string, params: { status?: string; page?: number; pageSize?: number } = {}) => {
    const qs = new URLSearchParams();
    if (params.status) qs.set("status", params.status);
    qs.set("page", String(params.page ?? 1));
    qs.set("pageSize", String(params.pageSize ?? 10));
    return req<unknown>(loadConfig().paymentsApiBase, `payments/owner/${ownerId}?${qs.toString()}`);
  },
};

/* ══ Static / Categories ═══════════════════════════════════ */
export type FurnitureCatalogItemDto = {
  id: string;
  name: string;
  category: string;
  footprint: [number, number];
  height: number;
  color: string;
  icon: string;
};

export type TaxonomyUnitType = { id: string; name: string; slug?: string | null; sortOrder: number };
export type TaxonomySubcategory = { id: string; name: string; slug?: string | null; sortOrder: number; unitTypes: TaxonomyUnitType[] };
export type TaxonomyCategory = { id: string; name: string; slug?: string | null; description?: string | null; sortOrder: number; subcategories: TaxonomySubcategory[] };

export const staticApi = {
  /** GET /taxonomy — active Category → Subcategory → UnitType tree. */
  taxonomy: () => req<TaxonomyCategory[]>(loadConfig().staticApiBase, "taxonomy"),
  categories: () => req<unknown[]>(loadConfig().staticApiBase, "categories"),
  subcategoriesByCategory: (categoryId: string) =>
    req<unknown[]>(loadConfig().staticApiBase, `subcategories/category/${categoryId}`),
  /** GET /furniture-catalog — furniture used to render 3D/3D-Live floor plans. */
  furnitureCatalog: () => req<FurnitureCatalogItemDto[]>(loadConfig().staticApiBase, "furniture-catalog"),
};

/* ══ Image / File Upload ═══════════════════════════════════ */
export type UploadUrlResponse = {
  uploadUrl: string;
  fileKey: string;
  publicUrl: string;
  expiresAt: string;
  contentType: string;
};

export const uploadApi = {
  /**
   * POST /upload/presigned-url — returns a short-lived R2 presigned PUT URL.
   * folder must be one of the server-allowed folders, e.g. "properties/images".
   * contentType must exactly match what the client will send in the PUT Content-Type header.
   */
  getPresignedUrl: (folder: string, fileName: string, contentType: string) =>
    req<UploadUrlResponse>(loadConfig().propertyApiBase, "upload/presigned-url", {
      method: "POST",
      body: { folder, fileName, contentType },
    }),
};

/**
 * Upload a File directly to Cloudflare R2 via a presigned PUT URL.
 * contentType MUST match the value used to generate the URL — R2 includes
 * it in the SigV4 signature and will return 403 if the header differs.
 */
export async function uploadToR2(uploadUrl: string, file: File, contentType: string): Promise<void> {
  const res = await fetch(uploadUrl, {
    method: "PUT",
    body: file,
    headers: { "Content-Type": contentType },
  });
  if (!res.ok) {
    const text = await res.text();
    throw new Error(`R2 upload failed ${res.status}: ${text.slice(0, 200)}`);
  }
}

/* ══ AI Agent ══════════════════════════════════════════════ */

export type FloorPlanAnalysisRoom = { label: string; points: [number, number][]; dimensionText?: string };
export type FloorPlanAnalysisOpening = { point: [number, number]; type: "door" | "window" };
export type FloorPlanAnalysisResult = {
  rooms: FloorPlanAnalysisRoom[];
  openings: FloorPlanAnalysisOpening[];
  overallStatedSize?: string;
  estimatedTotalWidthMeters?: number;
};

export const aiApi = {
  chat: (body: { message: string; sessionId?: string }) =>
    req<Record<string, unknown>>(loadConfig().aiApiBase, "chat", { method: "POST", body }),
  searchListings: (query?: string) => {
    const qs = query ? `?query=${encodeURIComponent(query)}` : "";
    return req<unknown[]>(loadConfig().aiApiBase, `listings${qs}`);
  },
  recommend: (body: Record<string, unknown>) =>
    req<unknown>(loadConfig().aiApiBase, "respondandrecommend", { method: "POST", body }),
  health: () => req<unknown>(loadConfig().aiApiBase, "health"),
  /**
   * POST /floor-plan/analyze — multipart image upload (raw fetch, not the JSON `req` helper,
   * since forced JSON.stringify there can't carry a Blob). Returns a raw AI draft in fraction
   * coordinates; the caller resolves real-world scale and snaps openings to walls itself.
   */
  analyzeFloorPlan: async (imageBlob: Blob): Promise<FloorPlanAnalysisResult> => {
    const cfg = loadConfig();
    const form = new FormData();
    form.append("image", imageBlob, "floorplan.png");

    const headers: Record<string, string> = {};
    const bearer = cfg.authToken;
    if (bearer) headers["Authorization"] = `Bearer ${bearer}`;
    const ownerId = loadOwnerProfile()?.id;
    if (ownerId) headers["X-User-Id"] = String(ownerId);

    const url = `${cfg.aiApiBase.replace(/\/$/, "")}/floor-plan/analyze`;
    const res = await fetch(url, { method: "POST", headers, body: form });
    const text = await res.text();
    const parsed = text ? JSON.parse(text) : undefined;
    if (!res.ok) {
      const message = parsed && typeof parsed === "object" && "error" in parsed ? String((parsed as { error: unknown }).error) : text;
      throw new ApiError(res.status, message);
    }
    return parsed as FloorPlanAnalysisResult;
  },
};
