import type { Task, TaskStatus } from "../../types/task";
import { STATUS_BADGE_CLASSES, STATUS_LABELS, TASK_STATUSES } from "../../utils/constants";
import { formatDate, formatDateOnly } from "../../utils/date";
import { PriorityBadge } from "./PriorityBadge";

export type TaskSortField = "title" | "status" | "priority" | "dueDate" | "createdAt";
export type SortDirection = "asc" | "desc";

interface TaskTableProps {
  tasks: Task[];
  sortBy: string;
  sortDir: SortDirection;
  updatingTaskId: string | null;
  onSort: (field: TaskSortField) => void;
  onEdit: (task: Task) => void;
  onDelete: (task: Task) => void;
  onStatusChange: (task: Task, status: TaskStatus) => void;
}

const columns: { field: TaskSortField; label: string; className?: string }[] = [
  { field: "title", label: "Tugas" },
  { field: "status", label: "Status" },
  { field: "priority", label: "Prioritas" },
  { field: "dueDate", label: "Due Date" },
  { field: "createdAt", label: "Dibuat" },
];

function SortIndicator({ active, direction }: { active: boolean; direction: SortDirection }) {
  return (
    <svg
      viewBox="0 0 12 16"
      className={`h-3 w-3 shrink-0 ${active ? "text-blue-600" : "text-slate-300"}`}
      aria-hidden="true"
    >
      <path
        d="M6 1.5l3.5 4h-7L6 1.5z"
        fill="currentColor"
        opacity={active && direction === "asc" ? 1 : 0.45}
      />
      <path
        d="M6 14.5l-3.5-4h7L6 14.5z"
        fill="currentColor"
        opacity={active && direction === "desc" ? 1 : 0.45}
      />
    </svg>
  );
}

export function TaskTable({
  tasks,
  sortBy,
  sortDir,
  updatingTaskId,
  onSort,
  onEdit,
  onDelete,
  onStatusChange,
}: TaskTableProps) {
  return (
    <div className="overflow-x-auto">
      <table className="min-w-[920px] w-full border-collapse text-left text-sm">
        <thead>
          <tr className="border-b border-slate-200 bg-slate-50/80">
            {columns.map((column) => {
              const isActive = sortBy.toLowerCase() === column.field.toLowerCase();
              return (
                <th
                  key={column.field}
                  scope="col"
                  aria-sort={isActive ? (sortDir === "asc" ? "ascending" : "descending") : "none"}
                  className={`px-4 py-3 text-xs font-semibold uppercase tracking-wide text-slate-500 ${column.className ?? ""}`}
                >
                  <button
                    type="button"
                    onClick={() => onSort(column.field)}
                    className="inline-flex items-center gap-1.5 rounded transition hover:text-slate-800 focus:outline-none focus-visible:ring-2 focus-visible:ring-blue-500"
                  >
                    {column.label}
                    <SortIndicator active={isActive} direction={sortDir} />
                  </button>
                </th>
              );
            })}
            <th scope="col" className="px-4 py-3 text-right text-xs font-semibold uppercase tracking-wide text-slate-500">
              Aksi
            </th>
          </tr>
        </thead>

        <tbody className="divide-y divide-slate-100">
          {tasks.map((task) => {
            const isUpdating = updatingTaskId === task.id;

            return (
              <tr key={task.id} className="group transition hover:bg-slate-50/70">
                <td className="max-w-[340px] px-4 py-3 align-top">
                  <p
                    className={`font-medium ${
                      task.status === "Completed" ? "text-slate-400 line-through" : "text-slate-800"
                    }`}
                  >
                    {task.title}
                  </p>
                  {task.description && (
                    <p className="mt-0.5 line-clamp-2 max-w-[320px] text-xs leading-relaxed text-slate-500">
                      {task.description}
                    </p>
                  )}
                  {task.category && (
                    <span className="mt-1.5 inline-flex items-center gap-1.5 text-xs text-slate-500">
                      <span
                        className="h-2 w-2 rounded-full ring-1 ring-inset ring-black/10"
                        style={{ backgroundColor: task.category.color ?? "#94a3b8" }}
                        aria-hidden="true"
                      />
                      {task.category.name}
                    </span>
                  )}
                </td>

                <td className="px-4 py-3 align-top">
                  <select
                    value={task.status}
                    disabled={isUpdating}
                    onChange={(event) => onStatusChange(task, event.target.value as TaskStatus)}
                    aria-label={`Ubah status ${task.title}`}
                    className={`cursor-pointer rounded-full border-0 py-1 pl-2 pr-7 text-xs font-semibold ring-1 ring-inset transition focus:outline-none focus-visible:ring-2 focus-visible:ring-blue-500 disabled:cursor-wait disabled:opacity-60 ${STATUS_BADGE_CLASSES[task.status]}`}
                  >
                    {TASK_STATUSES.map((status) => (
                      <option key={status} value={status}>
                        {STATUS_LABELS[status]}
                      </option>
                    ))}
                  </select>
                </td>

                <td className="px-4 py-3 align-top">
                  <PriorityBadge priority={task.priority} />
                </td>

                <td className="whitespace-nowrap px-4 py-3 align-top">
                  <span className={task.isOverdue ? "font-semibold text-red-600" : "text-slate-600"}>
                    {formatDateOnly(task.dueDate)}
                  </span>
                  {task.isOverdue && (
                    <span className="ml-2 rounded bg-red-50 px-1.5 py-0.5 text-[10px] font-bold uppercase tracking-wide text-red-600 ring-1 ring-inset ring-red-200">
                      Overdue
                    </span>
                  )}
                </td>

                <td className="whitespace-nowrap px-4 py-3 align-top text-slate-500">
                  {formatDate(task.createdAt)}
                </td>

                <td className="whitespace-nowrap px-4 py-3 text-right align-top">
                  <div className="inline-flex items-center gap-1">
                    <button
                      type="button"
                      onClick={() => onEdit(task)}
                      className="rounded-md px-2 py-1 text-xs font-semibold text-blue-600 transition hover:bg-blue-50 focus:outline-none focus-visible:ring-2 focus-visible:ring-blue-500"
                    >
                      Edit
                    </button>
                    <button
                      type="button"
                      onClick={() => onDelete(task)}
                      className="rounded-md px-2 py-1 text-xs font-semibold text-red-600 transition hover:bg-red-50 focus:outline-none focus-visible:ring-2 focus-visible:ring-red-500"
                    >
                      Hapus
                    </button>
                  </div>
                </td>
              </tr>
            );
          })}
        </tbody>
      </table>
    </div>
  );
}
