import { FormEvent, useEffect, useMemo, useState } from "react";
import { staticApi, ApiError, type TaxonomyCategory } from "../lib/api";
import { usePortal } from "../context/PortalContext";
import { IcoCategory, IcoPlus, IcoEdit, IcoTrash, IcoX, IcoCheck, IcoLoader, IcoRefresh } from "../components/icons";

type UnitType = {
  id: string;
  subcategoryId: string;
  name: string;
  slug?: string;
  description?: string;
  isActive: boolean;
  sortOrder?: number;
};

function mapUnit(x: unknown): UnitType | null {
  if (!x || typeof x !== "object") return null;
  const r = x as Record<string, unknown>;
  if (!r.id || !r.subcategoryId) return null;
  return {
    id: String(r.id),
    subcategoryId: String(r.subcategoryId),
    name: String(r.name ?? ""),
    slug: r.slug ? String(r.slug) : undefined,
    description: r.description ? String(r.description) : undefined,
    isActive: typeof r.isActive === "boolean" ? r.isActive : true,
    sortOrder: typeof r.sortOrder === "number" ? r.sortOrder : undefined,
  };
}

const EMPTY_FORM = { subcategoryId: "", name: "", slug: "", description: "", sortOrder: "", isActive: true };

export function UnitTypesPage() {
  const { toast, reloadKey } = usePortal();
  const [unitTypes, setUnitTypes] = useState<UnitType[]>([]);
  const [tree, setTree] = useState<TaxonomyCategory[]>([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editTarget, setEditTarget] = useState<UnitType | null>(null);
  const [form, setForm] = useState(EMPTY_FORM);
  const [saving, setSaving] = useState(false);
  const [busy, setBusy] = useState<string | null>(null);
  const [search, setSearch] = useState("");
  const [filterCategoryId, setFilterCategoryId] = useState("");
  const [filterSubcategoryId, setFilterSubcategoryId] = useState("");

  // subcategoryId -> { subcategory name, category id/name }
  const subIndex = useMemo(() => {
    const m = new Map<string, { name: string; categoryId: string; categoryName: string }>();
    for (const c of tree) for (const s of c.subcategories) m.set(s.id, { name: s.name, categoryId: c.id, categoryName: c.name });
    return m;
  }, [tree]);

  const load = async () => {
    setLoading(true);
    try {
      const [units, t] = await Promise.all([staticApi.unitTypesAll(), staticApi.taxonomyAll()]);
      setUnitTypes((Array.isArray(units) ? units : []).map(mapUnit).filter(Boolean) as UnitType[]);
      setTree(Array.isArray(t) ? t : []);
    } catch (e) {
      toast(e instanceof ApiError ? e.message : "Failed to load unit types", "error");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { void load(); }, [reloadKey]);

  function openCreate() {
    setEditTarget(null);
    setForm({ ...EMPTY_FORM, subcategoryId: filterSubcategoryId });
    setShowModal(true);
  }

  function openEdit(u: UnitType) {
    setEditTarget(u);
    setForm({
      subcategoryId: u.subcategoryId,
      name: u.name,
      slug: u.slug ?? "",
      description: u.description ?? "",
      sortOrder: u.sortOrder != null ? String(u.sortOrder) : "",
      isActive: u.isActive,
    });
    setShowModal(true);
  }

  async function handleSave(e: FormEvent) {
    e.preventDefault();
    if (!form.name.trim() || !form.subcategoryId) return;
    setSaving(true);
    const body: Record<string, unknown> = { subcategoryId: form.subcategoryId, name: form.name.trim(), isActive: form.isActive };
    if (form.slug.trim()) body.slug = form.slug.trim();
    if (form.description.trim()) body.description = form.description.trim();
    if (form.sortOrder.trim()) body.sortOrder = Number(form.sortOrder);
    try {
      if (editTarget) {
        await staticApi.updateUnitType(editTarget.id, body);
        toast("Unit type updated.", "success");
      } else {
        await staticApi.createUnitType(body);
        toast("Unit type created.", "success");
      }
      setShowModal(false);
      void load();
    } catch (e) {
      toast(e instanceof ApiError ? e.message : "Save failed", "error");
    } finally {
      setSaving(false);
    }
  }

  async function handleToggleActive(u: UnitType) {
    setBusy(u.id);
    try {
      await staticApi.updateUnitType(u.id, { isActive: !u.isActive });
      toast(u.isActive ? "Unit type deactivated." : "Unit type reactivated.", "success");
      void load();
    } catch (e) {
      toast(e instanceof ApiError ? e.message : "Update failed", "error");
    } finally {
      setBusy(null);
    }
  }

  async function handleDelete(u: UnitType) {
    if (!confirm(`Delete unit type "${u.name}"?\n\nThis is a soft delete - it disappears from all pickers. Existing listings keep their reference.`)) return;
    setBusy(u.id);
    try {
      await staticApi.deleteUnitType(u.id);
      toast("Unit type deleted.", "success");
      void load();
    } catch (e) {
      toast(e instanceof ApiError ? e.message : "Delete failed", "error");
    } finally {
      setBusy(null);
    }
  }

  const filterCategory = tree.find(c => c.id === filterCategoryId);
  const filtered = unitTypes.filter(u => {
    const parent = subIndex.get(u.subcategoryId);
    const q = search.toLowerCase();
    const matchSearch = !search ||
      u.name.toLowerCase().includes(q) ||
      parent?.name.toLowerCase().includes(q) ||
      parent?.categoryName.toLowerCase().includes(q);
    const matchCat = !filterCategoryId || parent?.categoryId === filterCategoryId;
    const matchSub = !filterSubcategoryId || u.subcategoryId === filterSubcategoryId;
    return matchSearch && matchCat && matchSub;
  });

  const activeCount = unitTypes.filter(u => u.isActive).length;

  return (
    <div className="space-y-5 animate-slide-up">

      <div className="flex items-start justify-between flex-wrap gap-3">
        <div>
          <div className="flex items-center gap-2 mb-1">
            <div className="w-8 h-8 rounded-xl flex items-center justify-center" style={{ background: "#c9a22718" }}>
              <IcoCategory size={17} style={{ color: "#c9a227" }} />
            </div>
            <h2 className="font-display text-3xl text-brand-900">Unit Types</h2>
          </div>
          <p className="text-sm text-brand-500">
            Category → Subcategory → Unit type · {unitTypes.length} total, {activeCount} active
          </p>
        </div>
        <div className="flex gap-2">
          <button onClick={() => void load()} className="btn-secondary text-sm">
            <IcoRefresh size={14} /> Refresh
          </button>
          <button onClick={openCreate} className="btn-primary text-sm">
            <IcoPlus size={14} /> New Unit Type
          </button>
        </div>
      </div>

      <div className="grid lg:grid-cols-4 gap-4">
        <div className="lg:col-span-2">
          <input
            className="portal-input"
            placeholder="Search by unit type, subcategory or category…"
            value={search}
            onChange={e => setSearch(e.target.value)}
          />
        </div>
        <select
          className="portal-input"
          value={filterCategoryId}
          onChange={e => { setFilterCategoryId(e.target.value); setFilterSubcategoryId(""); }}
        >
          <option value="">All categories</option>
          {tree.map(c => <option key={c.id} value={c.id}>{c.name}</option>)}
        </select>
        <select
          className="portal-input"
          value={filterSubcategoryId}
          onChange={e => setFilterSubcategoryId(e.target.value)}
          disabled={!filterCategory}
        >
          <option value="">All subcategories</option>
          {filterCategory?.subcategories.map(s => <option key={s.id} value={s.id}>{s.name}</option>)}
        </select>
      </div>

      {loading ? (
        <div className="portal-card p-5 space-y-3">
          {Array.from({ length: 6 }).map((_, i) => <div key={i} className="skeleton h-5 w-full" />)}
        </div>
      ) : filtered.length === 0 ? (
        <div className="portal-card p-16 text-center">
          <IcoCategory size={40} className="text-brand-200 mx-auto mb-3" />
          <div className="font-semibold text-brand-700">
            {search || filterCategoryId ? "No matching unit types" : "No unit types yet"}
          </div>
          <div className="text-sm text-brand-400 mt-1">
            {search || filterCategoryId ? "Try clearing the filters" : "Create the first unit type to get started"}
          </div>
        </div>
      ) : (
        <div className="portal-card overflow-x-auto">
          <table className="w-full text-sm">
            <thead>
              <tr className="text-left text-xs text-brand-500 border-b border-black/[0.07]">
                <th className="p-3">Unit type</th>
                <th className="p-3">Subcategory</th>
                <th className="p-3">Category</th>
                <th className="p-3">Slug</th>
                <th className="p-3">Order</th>
                <th className="p-3">Status</th>
                <th className="p-3 text-right">Actions</th>
              </tr>
            </thead>
            <tbody>
              {filtered.map(u => {
                const parent = subIndex.get(u.subcategoryId);
                return (
                  <tr key={u.id} className="border-b border-black/[0.04] hover:bg-slate-50/60">
                    <td className="p-3 font-medium text-brand-900">{u.name}</td>
                    <td className="p-3 text-brand-700">{parent?.name ?? "—"}</td>
                    <td className="p-3"><span className="badge badge-gold text-[10px]">{parent?.categoryName ?? "—"}</span></td>
                    <td className="p-3 font-mono text-xs text-brand-500">{u.slug ?? ""}</td>
                    <td className="p-3 text-brand-500">{u.sortOrder ?? ""}</td>
                    <td className="p-3">
                      {u.isActive
                        ? <span className="badge badge-success text-[10px]"><IcoCheck size={9} />Active</span>
                        : <span className="badge badge-neutral text-[10px]">Inactive</span>}
                    </td>
                    <td className="p-3">
                      <div className="flex justify-end gap-1">
                        <button onClick={() => openEdit(u)} className="btn-icon hover:bg-blue-50 hover:text-blue-600" title="Edit">
                          <IcoEdit size={13} />
                        </button>
                        <button
                          onClick={() => void handleToggleActive(u)}
                          disabled={busy === u.id}
                          title={u.isActive ? "Deactivate" : "Reactivate"}
                          className="btn-icon hover:bg-amber-50 hover:text-amber-600 disabled:opacity-40"
                        >
                          {busy === u.id ? <IcoLoader size={13} /> : u.isActive ? <IcoX size={13} /> : <IcoRefresh size={13} />}
                        </button>
                        <button
                          onClick={() => void handleDelete(u)}
                          disabled={busy === u.id}
                          title="Delete (soft)"
                          className="btn-icon hover:bg-red-50 hover:text-red-600 disabled:opacity-40"
                        >
                          <IcoTrash size={13} />
                        </button>
                      </div>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      )}

      {showModal && (
        <div className="modal-backdrop" onClick={e => { if (e.target === e.currentTarget) setShowModal(false); }}>
          <div className="modal-panel max-w-lg w-full">
            <div className="flex items-center justify-between p-6 border-b border-black/[0.07]">
              <div>
                <h3 className="font-display text-xl text-brand-900">{editTarget ? "Edit Unit Type" : "New Unit Type"}</h3>
                <p className="text-xs text-brand-500 mt-0.5">Static Data Service</p>
              </div>
              <button onClick={() => setShowModal(false)} className="btn-icon"><IcoX size={16} /></button>
            </div>

            <form onSubmit={handleSave} className="p-6 space-y-4">
              <div className="portal-field">
                <label className="portal-label">Parent Subcategory <span className="text-red-500">*</span></label>
                <select
                  required
                  className="portal-input"
                  value={form.subcategoryId}
                  onChange={e => setForm(f => ({ ...f, subcategoryId: e.target.value }))}
                >
                  <option value="">Select a subcategory…</option>
                  {tree.map(c => (
                    <optgroup key={c.id} label={c.name}>
                      {c.subcategories.map(s => <option key={s.id} value={s.id}>{s.name}</option>)}
                    </optgroup>
                  ))}
                </select>
              </div>

              <div className="portal-field">
                <label className="portal-label">Unit Type Name <span className="text-red-500">*</span></label>
                <input
                  required
                  className="portal-input"
                  placeholder="e.g. Studios, 2-bedroom apartments"
                  value={form.name}
                  onChange={e => setForm(f => ({ ...f, name: e.target.value }))}
                />
              </div>

              <div className="portal-field">
                <label className="portal-label">Description</label>
                <textarea
                  className="portal-input resize-none"
                  rows={2}
                  value={form.description}
                  onChange={e => setForm(f => ({ ...f, description: e.target.value }))}
                />
              </div>

              <div className="grid grid-cols-2 gap-4">
                <div className="portal-field">
                  <label className="portal-label">Slug</label>
                  <input
                    className="portal-input font-mono text-xs"
                    placeholder="Auto-generated if blank"
                    value={form.slug}
                    onChange={e => setForm(f => ({ ...f, slug: e.target.value }))}
                  />
                </div>
                <div className="portal-field">
                  <label className="portal-label">Sort Order</label>
                  <input
                    type="number"
                    className="portal-input"
                    placeholder="0"
                    value={form.sortOrder}
                    onChange={e => setForm(f => ({ ...f, sortOrder: e.target.value }))}
                  />
                </div>
              </div>

              <div className="flex items-center justify-between p-3 rounded-xl border border-black/[0.07] bg-slate-50/60">
                <div>
                  <div className="text-sm font-medium text-brand-900">Active</div>
                  <div className="text-[11px] text-brand-400">Inactive unit types are hidden from listing forms</div>
                </div>
                <button
                  type="button"
                  onClick={() => setForm(f => ({ ...f, isActive: !f.isActive }))}
                  className={`relative w-10 h-5 rounded-full transition-colors ${form.isActive ? "bg-emerald-500" : "bg-brand-200"}`}
                >
                  <span className={`absolute top-0.5 w-4 h-4 rounded-full bg-white shadow transition-transform ${form.isActive ? "translate-x-5" : "translate-x-0.5"}`} />
                </button>
              </div>

              <div className="flex gap-2 pt-2">
                <button type="button" onClick={() => setShowModal(false)} className="btn-secondary flex-1">Cancel</button>
                <button type="submit" disabled={saving} className="btn-primary flex-1 disabled:opacity-50">
                  {saving ? <IcoLoader size={15} /> : <IcoCheck size={15} />}
                  {saving ? "Saving…" : editTarget ? "Save Changes" : "Create Unit Type"}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
