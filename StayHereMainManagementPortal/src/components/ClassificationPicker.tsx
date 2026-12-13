import { useEffect, useState } from "react";
import { staticApi, type TaxonomyCategory } from "../lib/api";

export type ClassificationValue = { categoryId: string; subcategoryId: string; unitTypeId: string };

export const EMPTY_CLASSIFICATION: ClassificationValue = { categoryId: "", subcategoryId: "", unitTypeId: "" };

let treeCache: Promise<TaxonomyCategory[]> | null = null;

export function useTaxonomy() {
  const [tree, setTree] = useState<TaxonomyCategory[]>([]);
  useEffect(() => {
    treeCache ??= staticApi.taxonomy().then(t => (Array.isArray(t) ? t : [])).catch(() => { treeCache = null; return []; });
    let alive = true;
    void treeCache.then(t => { if (alive) setTree(t); });
    return () => { alive = false; };
  }, []);
  return tree;
}

/** True when the chosen subcategory has unit types but none is picked. */
export function isUnitTypeMissing(tree: TaxonomyCategory[], v: ClassificationValue) {
  if (!v.subcategoryId || v.unitTypeId) return false;
  const sub = tree.flatMap(c => c.subcategories).find(s => s.id === v.subcategoryId);
  return !!sub && sub.unitTypes.length > 0;
}

type Props = {
  value: ClassificationValue;
  onChange: (v: ClassificationValue) => void;
  /** Property forms pick only category + subcategory. */
  includeUnitType?: boolean;
  required?: boolean;
  /** Show category/subcategory read-only (inherited from the parent property); only the unit type is editable. */
  lockParents?: boolean;
};

export function ClassificationPicker({ value, onChange, includeUnitType = true, required = true, lockParents = false }: Props) {
  const tree = useTaxonomy();
  const category = tree.find(c => c.id === value.categoryId);
  const subcategory = category?.subcategories.find(s => s.id === value.subcategoryId);
  const unitTypes = subcategory?.unitTypes ?? [];

  return (
    <div className={`grid gap-4 ${includeUnitType ? "md:grid-cols-3" : "md:grid-cols-2"}`}>
      <div className="portal-field">
        <label className="portal-label">Category {required && <span className="text-red-500">*</span>}</label>
        <select
          required={required}
          disabled={lockParents}
          className="portal-input disabled:opacity-50"
          value={value.categoryId}
          onChange={e => onChange({ categoryId: e.target.value, subcategoryId: "", unitTypeId: "" })}
        >
          <option value="">{tree.length ? "Select a category…" : "Loading…"}</option>
          {tree.map(c => <option key={c.id} value={c.id}>{c.name}</option>)}
        </select>
      </div>
      <div className="portal-field">
        <label className="portal-label">Subcategory {required && <span className="text-red-500">*</span>}</label>
        <select
          required={required}
          disabled={lockParents || !category}
          className="portal-input disabled:opacity-50"
          value={value.subcategoryId}
          onChange={e => onChange({ ...value, subcategoryId: e.target.value, unitTypeId: "" })}
        >
          <option value="">Select a subcategory…</option>
          {category?.subcategories.map(s => <option key={s.id} value={s.id}>{s.name}</option>)}
        </select>
      </div>
      {includeUnitType && (
        <div className="portal-field">
          <label className="portal-label">
            Unit Type {unitTypes.length > 0 && <span className="text-red-500">*</span>}
          </label>
          <select
            required={unitTypes.length > 0}
            disabled={unitTypes.length === 0}
            className="portal-input disabled:opacity-50"
            value={value.unitTypeId}
            onChange={e => onChange({ ...value, unitTypeId: e.target.value })}
          >
            <option value="">{subcategory && unitTypes.length === 0 ? "Not applicable" : "Select a unit type…"}</option>
            {unitTypes.map(u => <option key={u.id} value={u.id}>{u.name}</option>)}
          </select>
        </div>
      )}
    </div>
  );
}
