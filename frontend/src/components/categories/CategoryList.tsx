import type { Category } from "../../types/category";
import { formatDate } from "../../utils/date";

interface CategoryListProps {
  categories: Category[];
  onEdit: (category: Category) => void;
  onDelete: (category: Category) => void;
}

export function CategoryList({ categories, onEdit, onDelete }: CategoryListProps) {
  return (
    <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 xl:grid-cols-3">
      {categories.map((category) => (
        <article
          key={category.id}
          className="flex flex-col gap-3 rounded-xl border border-slate-200 bg-white p-4 shadow-card transition hover:border-slate-300"
        >
          <div className="flex items-start gap-3">
            <span
              className="mt-1 h-4 w-4 shrink-0 rounded-full ring-2 ring-inset ring-black/10"
              style={{ backgroundColor: category.color ?? "#cbd5e1" }}
              aria-hidden="true"
            />
            <div className="min-w-0 flex-1">
              <h3 className="truncate text-sm font-semibold text-slate-800">{category.name}</h3>
              <p className="mt-0.5 text-xs text-slate-500">
                {category.taskCount} tugas
                {category.color ? ` · ${category.color}` : " · tanpa warna"}
              </p>
            </div>
            <span className="rounded-full bg-slate-100 px-2 py-0.5 text-xs font-semibold text-slate-600">
              {category.taskCount}
            </span>
          </div>

          <div className="flex items-center justify-between border-t border-slate-100 pt-3">
            <span className="text-xs text-slate-400">Dibuat {formatDate(category.createdAt)}</span>
            <div className="flex items-center gap-1">
              <button
                type="button"
                onClick={() => onEdit(category)}
                className="rounded-md px-2 py-1 text-xs font-semibold text-blue-600 transition hover:bg-blue-50 focus:outline-none focus-visible:ring-2 focus-visible:ring-blue-500"
              >
                Edit
              </button>
              <button
                type="button"
                onClick={() => onDelete(category)}
                className="rounded-md px-2 py-1 text-xs font-semibold text-red-600 transition hover:bg-red-50 focus:outline-none focus-visible:ring-2 focus-visible:ring-red-500"
              >
                Hapus
              </button>
            </div>
          </div>
        </article>
      ))}
    </div>
  );
}
