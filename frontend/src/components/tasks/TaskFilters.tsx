import { Button } from "../common/Button";
import type { Category } from "../../types/category";
import type { TaskPriority, TaskStatus } from "../../types/task";
import {
  PRIORITY_LABELS,
  STATUS_LABELS,
  TASK_PRIORITIES,
  TASK_STATUSES,
} from "../../utils/constants";

interface TaskFiltersProps {
  search: string;
  status: TaskStatus | "";
  priority: TaskPriority | "";
  categoryId: string;
  dueFrom: string;
  dueTo: string;
  overdueOnly: boolean;
  categories: Category[];
  onSearchChange: (value: string) => void;
  onStatusChange: (value: TaskStatus | "") => void;
  onPriorityChange: (value: TaskPriority | "") => void;
  onCategoryChange: (value: string) => void;
  onDueFromChange: (value: string) => void;
  onDueToChange: (value: string) => void;
  onOverdueChange: (value: boolean) => void;
  onReset: () => void;
  hasActiveFilters: boolean;
}

export function TaskFilters({
  search,
  status,
  priority,
  categoryId,
  dueFrom,
  dueTo,
  overdueOnly,
  categories,
  onSearchChange,
  onStatusChange,
  onPriorityChange,
  onCategoryChange,
  onDueFromChange,
  onDueToChange,
  onOverdueChange,
  onReset,
  hasActiveFilters,
}: TaskFiltersProps) {
  return (
    <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-card">
      <div className="flex flex-col gap-3">
        <div className="relative">
          <svg
            viewBox="0 0 24 24"
            fill="none"
            className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400"
            aria-hidden="true"
          >
            <circle cx="11" cy="11" r="7" stroke="currentColor" strokeWidth="1.8" />
            <path d="M20 20l-3.5-3.5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
          </svg>
          <input
            type="search"
            value={search}
            onChange={(event) => onSearchChange(event.target.value)}
            placeholder="Cari judul atau deskripsi tugas..."
            className="input pl-9"
            aria-label="Cari tugas"
          />
        </div>

        <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 lg:grid-cols-4">
          <div>
            <label htmlFor="filter-status" className="label">
              Status
            </label>
            <select
              id="filter-status"
              value={status}
              onChange={(event) => onStatusChange(event.target.value as TaskStatus | "")}
              className="input"
            >
              <option value="">Semua status</option>
              {TASK_STATUSES.map((item) => (
                <option key={item} value={item}>
                  {STATUS_LABELS[item]}
                </option>
              ))}
            </select>
          </div>

          <div>
            <label htmlFor="filter-priority" className="label">
              Prioritas
            </label>
            <select
              id="filter-priority"
              value={priority}
              onChange={(event) => onPriorityChange(event.target.value as TaskPriority | "")}
              className="input"
            >
              <option value="">Semua prioritas</option>
              {TASK_PRIORITIES.map((item) => (
                <option key={item} value={item}>
                  {PRIORITY_LABELS[item]}
                </option>
              ))}
            </select>
          </div>

          <div>
            <label htmlFor="filter-category" className="label">
              Kategori
            </label>
            <select
              id="filter-category"
              value={categoryId}
              onChange={(event) => onCategoryChange(event.target.value)}
              className="input"
            >
              <option value="">Semua kategori</option>
              {categories.map((category) => (
                <option key={category.id} value={category.id}>
                  {category.name}
                </option>
              ))}
            </select>
          </div>

          <div className="grid grid-cols-2 gap-2">
            <div>
              <label htmlFor="filter-due-from" className="label">
                Due dari
              </label>
              <input
                id="filter-due-from"
                type="date"
                value={dueFrom}
                max={dueTo || undefined}
                onChange={(event) => onDueFromChange(event.target.value)}
                className="input px-2"
              />
            </div>
            <div>
              <label htmlFor="filter-due-to" className="label">
                Due sampai
              </label>
              <input
                id="filter-due-to"
                type="date"
                value={dueTo}
                min={dueFrom || undefined}
                onChange={(event) => onDueToChange(event.target.value)}
                className="input px-2"
              />
            </div>
          </div>
        </div>

        <div className="flex flex-wrap items-center justify-between gap-3 border-t border-slate-100 pt-3">
          <label className="inline-flex cursor-pointer items-center gap-2 text-sm font-medium text-slate-600">
            <input
              type="checkbox"
              checked={overdueOnly}
              onChange={(event) => onOverdueChange(event.target.checked)}
              className="h-4 w-4 rounded border-slate-300 text-blue-600 focus:ring-blue-500"
            />
            Hanya tugas overdue
          </label>

          <Button
            variant="ghost"
            onClick={onReset}
            disabled={!hasActiveFilters}
            className="text-sm"
          >
            Reset filter
          </Button>
        </div>
      </div>
    </section>
  );
}
