import { useEffect, useState } from "react";
import { staticApi } from "../lib/api";
import type { TaxonomyCategory } from "../lib/api";

let taxonomyCache: Promise<TaxonomyCategory[]> | null = null;

/** Active Category → Subcategory → UnitType tree, fetched once per page load. */
export function useTaxonomy(): TaxonomyCategory[] {
  const [tree, setTree] = useState<TaxonomyCategory[]>([]);
  useEffect(() => {
    taxonomyCache ??= staticApi.taxonomy().then(t => (Array.isArray(t) ? t : [])).catch(err => { taxonomyCache = null; throw err; });
    let alive = true;
    taxonomyCache.then(t => { if (alive) setTree(t); }).catch(() => { if (alive) setTree([]); });
    return () => { alive = false; };
  }, []);
  return tree;
}

export type TaxonomyValue = { categoryId: string; subcategoryId: string; unitTypeId: string };

type Props = {
  tree: TaxonomyCategory[];
  value: TaxonomyValue;
  onChange: (v: TaxonomyValue) => void;
  /** Property forms classify only down to subcategory. */
  showUnitType?: boolean;
  required?: boolean;
  /** Show category/subcategory read-only (inherited from the parent property); only the unit type is editable. */
  lockParents?: boolean;
};

export function TaxonomySelect({ tree, value, onChange, showUnitType = true, required = false, lockParents = false }: Props) {
  const category = tree.find(c => c.id === value.categoryId);
  const subs = category?.subcategories ?? [];
  const sub = subs.find(s => s.id === value.subcategoryId);
  const units = sub?.unitTypes ?? [];

  return (
    <div className={`grid gap-3 ${showUnitType ? "grid-cols-1 sm:grid-cols-3" : "grid-cols-2"}`}>
      <div className="field">
        <label className="field-label">Category{required && " *"}</label>
        <select className="select" required={required} value={value.categoryId} disabled={lockParents}
          onChange={e => onChange({ categoryId: e.target.value, subcategoryId: "", unitTypeId: "" })}>
          <option value="">Select category…</option>
          {tree.map(c => <option key={c.id} value={c.id}>{c.name}</option>)}
        </select>
      </div>
      <div className="field">
        <label className="field-label">Subcategory{required && " *"}</label>
        <select className="select" required={required && subs.length > 0} value={value.subcategoryId}
          disabled={lockParents || !category || subs.length === 0}
          onChange={e => onChange({ ...value, subcategoryId: e.target.value, unitTypeId: "" })}>
          <option value="">{!category ? "Select category first" : "Select subcategory…"}</option>
          {subs.map(s => <option key={s.id} value={s.id}>{s.name}</option>)}
        </select>
      </div>
      {showUnitType && (
        <div className="field">
          <label className="field-label">Unit Type{units.length > 0 && " *"}</label>
          <select className="select" required={units.length > 0} value={value.unitTypeId}
            disabled={!sub || units.length === 0}
            onChange={e => onChange({ ...value, unitTypeId: e.target.value })}>
            <option value="">{!sub ? "Select subcategory first" : units.length === 0 ? "Not applicable" : "Select unit type…"}</option>
            {units.map(u => <option key={u.id} value={u.id}>{u.name}</option>)}
          </select>
        </div>
      )}
    </div>
  );
}
