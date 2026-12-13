import { useEffect, useState } from "react";
import { motion } from "framer-motion";
import { ApiError, paymentsApi } from "../lib/api";
import { asPaginated } from "../lib/paginated";
import { usePortal } from "../context/PortalContext";
import { IcoWallet, IcoRefresh } from "../components/icons";

type PaymentRow = {
  id: string;
  listingCode?: string;
  ownerId?: string;
  ownerName?: string;
  applicationId?: string;
  shortStayBookingId?: string;
  paymentType?: string;
  amount: number;
  currency?: string;
  method?: string;
  status?: string;
  transactionSource?: string;
  billRefNumber?: string;
  accountReferenceSent?: string;
  mpesaReceiptNumber?: string;
  mpesaTransactionId?: string;
  initiatedAt?: string;
  confirmedAt?: string;
  isUnmatched?: boolean;
};

function mapRow(r: unknown): PaymentRow | null {
  if (!r || typeof r !== "object") return null;
  const x = r as Record<string, unknown>;
  if (!x.id) return null;
  return {
    id: String(x.id),
    listingCode: x.listingCode ? String(x.listingCode) : undefined,
    ownerId: x.ownerId ? String(x.ownerId) : undefined,
    ownerName: x.ownerName ? String(x.ownerName) : undefined,
    applicationId: x.applicationId ? String(x.applicationId) : undefined,
    shortStayBookingId: x.shortStayBookingId ? String(x.shortStayBookingId) : undefined,
    paymentType: x.paymentType ? String(x.paymentType) : undefined,
    amount: Number(x.amount) || 0,
    currency: x.currency ? String(x.currency) : undefined,
    method: x.method ? String(x.method) : undefined,
    status: x.status ? String(x.status) : undefined,
    transactionSource: x.transactionSource ? String(x.transactionSource) : undefined,
    billRefNumber: x.billRefNumber ? String(x.billRefNumber) : undefined,
    accountReferenceSent: x.accountReferenceSent ? String(x.accountReferenceSent) : undefined,
    mpesaReceiptNumber: x.mpesaReceiptNumber ? String(x.mpesaReceiptNumber) : undefined,
    mpesaTransactionId: x.mpesaTransactionId ? String(x.mpesaTransactionId) : undefined,
    initiatedAt: x.initiatedAt ? String(x.initiatedAt) : undefined,
    confirmedAt: x.confirmedAt ? String(x.confirmedAt) : undefined,
    isUnmatched: Boolean(x.isUnmatched),
  };
}

function statusBadge(status?: string) {
  if (!status) return <span className="badge badge-neutral">Unknown</span>;
  const s = status.toLowerCase();
  if (s === "confirmed") return <span className="badge badge-success">{status}</span>;
  if (s === "pending" || s === "initiated") return <span className="badge badge-warning">{status}</span>;
  if (s === "failed") return <span className="badge badge-error">{status}</span>;
  return <span className="badge badge-neutral">{status}</span>;
}

function fmtDate(iso?: string) {
  if (!iso) return "—";
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return "—";
  return d.toLocaleString(undefined, { dateStyle: "medium", timeStyle: "short" });
}

export function ReconciliationPage() {
  const { toast, reloadKey } = usePortal();
  const [rows, setRows] = useState<PaymentRow[]>([]);
  const [loading, setLoading] = useState(true);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [pageSize] = useState(20);
  const [filters, setFilters] = useState({ status: "", source: "", listingCode: "" });

  useEffect(() => {
    let c = false;
    (async () => {
      setLoading(true);
      try {
        const data = await paymentsApi.admin({
          status: filters.status || undefined,
          source: filters.source || undefined,
          listingCode: filters.listingCode || undefined,
          page,
          pageSize,
        });
        const p = asPaginated<unknown>(data);
        if (!c) {
          setRows((p?.items ?? []).map(mapRow).filter(Boolean) as PaymentRow[]);
          setTotalCount(p?.totalCount ?? 0);
        }
      } catch (e) {
        if (!c) toast(e instanceof ApiError ? e.message : "Failed to load payments", "error");
      } finally {
        if (!c) setLoading(false);
      }
    })();
    return () => { c = true; };
  }, [reloadKey, toast, filters, page, pageSize]);

  const unmatchedCount = rows.filter(r => r.isUnmatched).length;
  const totalPages = Math.max(1, Math.ceil(totalCount / pageSize));

  return (
    <div className="space-y-5 animate-slide-up">
      {/* Header */}
      <div className="flex items-center justify-between flex-wrap gap-3">
        <div>
          <div className="flex items-center gap-2 mb-1">
            <div className="w-8 h-8 rounded-xl flex items-center justify-center" style={{ background: "#0ea5e918" }}>
              <IcoWallet size={17} style={{ color: "#0ea5e9" }} />
            </div>
            <h2 className="font-display text-3xl text-brand-900">Payment Reconciliation</h2>
          </div>
          <p className="text-sm text-brand-500">
            Read-only · <strong>{totalCount}</strong> payments
            {unmatchedCount > 0 && (
              <span className="ml-2 text-amber-600 font-semibold">
                · {unmatchedCount} unmatched on this page need review
              </span>
            )}
          </p>
        </div>
        <button
          type="button"
          onClick={() => setPage(1)}
          className="btn-ghost text-xs text-brand-700 gap-1"
        >
          <IcoRefresh size={13} /> Refresh
        </button>
      </div>

      {/* Filters */}
      <div className="portal-card p-4 grid sm:grid-cols-2 lg:grid-cols-4 gap-2">
        <select
          className="portal-input"
          value={filters.status}
          onChange={e => { setFilters(f => ({ ...f, status: e.target.value })); setPage(1); }}
        >
          <option value="">All statuses</option>
          <option value="Confirmed">Confirmed</option>
          <option value="Pending">Pending</option>
          <option value="Failed">Failed</option>
          <option value="Initiated">Initiated</option>
        </select>
        <select
          className="portal-input"
          value={filters.source}
          onChange={e => { setFilters(f => ({ ...f, source: e.target.value })); setPage(1); }}
        >
          <option value="">All sources</option>
          <option value="STK_PUSH">STK Push</option>
          <option value="C2B_PAYBILL">C2B Paybill</option>
          <option value="C2B_TILL">C2B Till</option>
          <option value="MANUAL">Manual</option>
        </select>
        <input
          className="portal-input"
          placeholder="Listing code (e.g. KasFla_001)"
          value={filters.listingCode}
          onChange={e => { setFilters(f => ({ ...f, listingCode: e.target.value })); setPage(1); }}
        />
      </div>

      {/* Table */}
      <div className="portal-card overflow-hidden">
        <div className="p-5 border-b border-black/[0.06] flex items-center justify-between">
          <h3 className="font-semibold text-brand-900">Payments</h3>
          <span className="badge badge-neutral">{totalCount} total</span>
        </div>
        <div className="overflow-x-auto">
          <table className="portal-table">
            <thead>
              <tr>
                <th>Status</th>
                <th>Source</th>
                <th>Listing</th>
                <th>Owner</th>
                <th>Amount</th>
                <th>Method</th>
                <th>References</th>
                <th>Initiated</th>
                <th>Confirmed</th>
              </tr>
            </thead>
            <tbody>
              {loading ? (
                Array.from({ length: 6 }).map((_, i) => (
                  <tr key={i}>
                    {Array.from({ length: 9 }).map((_, j) => (
                      <td key={j}><div className="skeleton h-4 w-full" /></td>
                    ))}
                  </tr>
                ))
              ) : rows.length === 0 ? (
                <tr>
                  <td colSpan={9} className="text-center py-16">
                    <IcoWallet size={32} className="mx-auto mb-2 text-brand-200" />
                    <div className="text-brand-400">No payments match these filters</div>
                  </td>
                </tr>
              ) : rows.map((r, i) => (
                <motion.tr
                  key={r.id}
                  initial={{ opacity: 0, y: 10 }}
                  animate={{ opacity: 1, y: 0 }}
                  transition={{ duration: 0.4, delay: Math.min(i, 8) * 0.04, ease: [0.16, 1, 0.3, 1] }}
                  className={r.isUnmatched ? "bg-amber-50" : undefined}
                  style={r.isUnmatched ? { boxShadow: "inset 3px 0 0 0 #f59e0b" } : undefined}
                >
                  <td>
                    <div className="flex flex-col gap-1">
                      {statusBadge(r.status)}
                      {r.isUnmatched && (
                        <span className="badge badge-warning text-[10px]" title="No application/booking matched — needs manual reconciliation">
                          Unmatched
                        </span>
                      )}
                    </div>
                  </td>
                  <td className="text-xs text-brand-600">{r.transactionSource ?? "—"}</td>
                  <td className="font-mono text-xs">{r.listingCode ?? "—"}</td>
                  <td className="text-brand-700">{r.ownerName ?? (r.ownerId ? r.ownerId.slice(0, 8) + "…" : "—")}</td>
                  <td className="font-semibold text-brand-900">
                    {r.amount.toLocaleString()} {r.currency ?? ""}
                  </td>
                  <td className="text-brand-700">{r.method ?? "—"}</td>
                  <td className="text-[11px] text-brand-500 font-mono space-y-0.5">
                    {r.billRefNumber && <div>bill: {r.billRefNumber}</div>}
                    {r.accountReferenceSent && <div>ref: {r.accountReferenceSent}</div>}
                    {r.mpesaReceiptNumber && <div>rcpt: {r.mpesaReceiptNumber}</div>}
                    {!r.billRefNumber && !r.accountReferenceSent && !r.mpesaReceiptNumber && "—"}
                  </td>
                  <td className="text-xs text-brand-500">{fmtDate(r.initiatedAt)}</td>
                  <td className="text-xs text-brand-500">{fmtDate(r.confirmedAt)}</td>
                </motion.tr>
              ))}
            </tbody>
          </table>
        </div>
        {/* Pagination */}
        <div className="flex items-center justify-between px-5 py-3 border-t border-black/[0.06] text-xs text-brand-500">
          <span>Page {page} of {totalPages}</span>
          <div className="flex gap-2">
            <button
              type="button"
              disabled={page <= 1}
              onClick={() => setPage(p => Math.max(1, p - 1))}
              className="btn-ghost text-xs disabled:opacity-40"
            >
              Previous
            </button>
            <button
              type="button"
              disabled={page >= totalPages}
              onClick={() => setPage(p => p + 1)}
              className="btn-ghost text-xs disabled:opacity-40"
            >
              Next
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}
