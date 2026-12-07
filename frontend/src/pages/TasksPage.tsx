import { useEffect, useMemo, useState } from "react";
import { useSearchParams } from "react-router-dom";
import { Button } from "../components/common/Button";
import { ConfirmDialog } from "../components/common/ConfirmDialog";
import { EmptyState } from "../components/common/EmptyState";
import { Pagination } from "../components/common/Pagination";
import { Spinner } from "../components/common/Spinner";
import { useToast } from "../components/common/Toast";
import { TaskFilters } from "../components/tasks/TaskFilters";
import { TaskFormModal } from "../components/tasks/TaskFormModal";
import { TaskTable, type TaskSortField } from "../components/tasks/TaskTable";
import { useCategories } from "../hooks/useCategories";
import { useDebounce } from "../hooks/useDebounce";
import {
  useCreateTask,
  useDeleteTask,
  useTasks,
  useUpdateTask,
  useUpdateTaskStatus,
} from "../hooks/useTasks";
import type {
  CreateTaskPayload,
  Task,
  TaskPriority,
  TaskQuery,
  TaskStatus,
  UpdateTaskPayload,
} from "../types/task";
import { DEFAULT_PAGE_SIZE, TASK_PRIORITIES, TASK_STATUSES } from "../utils/constants";
import { getErrorMessage } from "../api/axiosClient";

const SORT_FIELDS: TaskSortField[] = ["title", "status", "priority", "dueDate", "createdAt"];

const isSortField = (value: string): value is TaskSortField =>
  SORT_FIELDS.includes(value as TaskSortField);

const parseStatus = (value: string | null): TaskStatus | "" =>
  value && TASK_STATUSES.includes(value as TaskStatus) ? (value as TaskStatus) : "";

const parsePriority = (value: string | null): TaskPriority | "" =>
  value && TASK_PRIORITIES.includes(value as TaskPriority) ? (value as TaskPriority) : "";

function PlusIcon() {
  return (
    <svg viewBox="0 0 24 24" fill="none" className="h-4 w-4" aria-hidden="true">
      <path d="M12 5v14M5 12h14" stroke="currentColor" strokeWidth="2" strokeLinecap="round" />
    </svg>
  );
}

export function TasksPage() {
  const [searchParams, setSearchParams] = useSearchParams();
  const toast = useToast();

  const searchParam = searchParams.get("search") ?? "";
  const status = parseStatus(searchParams.get("status"));
  const priority = parsePriority(searchParams.get("priority"));
  const categoryId = searchParams.get("categoryId") ?? "";
  const dueFrom = searchParams.get("dueFrom") ?? "";
  const dueTo = searchParams.get("dueTo") ?? "";
  const overdueOnly = searchParams.get("overdueOnly") === "true";

  const rawSortBy = searchParams.get("sortBy") ?? "createdAt";
  const sortBy = isSortField(rawSortBy) ? rawSortBy : "createdAt";
  const sortDir = searchParams.get("sortDir") === "asc" ? "asc" : "desc";

  const rawPage = Number(searchParams.get("page") ?? "1");
  const page = Number.isFinite(rawPage) && rawPage >= 1 ? Math.floor(rawPage) : 1;

  const rawPageSize = Number(searchParams.get("pageSize") ?? String(DEFAULT_PAGE_SIZE));
  const pageSize =
    Number.isFinite(rawPageSize) && rawPageSize >= 1 && rawPageSize <= 100
      ? Math.floor(rawPageSize)
      : DEFAULT_PAGE_SIZE;

  const query = useMemo<TaskQuery>(
    () => ({
      search: searchParam || undefined,
      status: status || undefined,
      priority: priority || undefined,
      categoryId: categoryId || undefined,
      dueFrom: dueFrom || undefined,
      dueTo: dueTo || undefined,
      overdueOnly: overdueOnly || undefined,
      sortBy,
      sortDir,
      page,
      pageSize,
    }),
    [
      searchParam,
      status,
      priority,
      categoryId,
      dueFrom,
      dueTo,
      overdueOnly,
      sortBy,
      sortDir,
      page,
      pageSize,
    ],
  );

  const tasksQuery = useTasks(query);
  const { data: categories = [] } = useCategories();
  const createTask = useCreateTask();
  const updateTask = useUpdateTask();
  const updateStatus = useUpdateTaskStatus();
  const deleteTask = useDeleteTask();

  const [searchInput, setSearchInput] = useState(searchParam);
  const debouncedSearch = useDebounce(searchInput, 400);

  const [formOpen, setFormOpen] = useState(false);
  const [editingTask, setEditingTask] = useState<Task | null>(null);
  const [deletingTask, setDeletingTask] = useState<Task | null>(null);

  const updateQuery = (
    updates: Record<string, string | number | boolean | null | undefined>,
    options: { resetPage?: boolean } = {},
  ) => {
    setSearchParams(
      (current) => {
        const next = new URLSearchParams(current);

        for (const [key, value] of Object.entries(updates)) {
          if (value === undefined || value === null || value === "" || value === false) {
            next.delete(key);
          } else {
            next.set(key, String(value));
          }
        }

        if (options.resetPage) {
          next.set("page", "1");
        }

        return next;
      },
      { replace: true },
    );
  };

  // Debounce input pencarian sebelum ditulis ke URL (dan dipakai query).
  useEffect(() => {
    if (debouncedSearch === searchParam) {
      return;
    }

    updateQuery({ search: debouncedSearch }, { resetPage: true });
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [debouncedSearch]);

  // Sinkronkan input saat URL berubah dari luar (back/forward, reset).
  useEffect(() => {
    if (searchParam !== debouncedSearch) {
      setSearchInput(searchParam);
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [searchParam]);

  const hasActiveFilters = Boolean(
    searchParam || status || priority || categoryId || dueFrom || dueTo || overdueOnly,
  );

  const resetFilters = () => {
    setSearchInput("");
    setSearchParams({}, { replace: true });
  };

  const handleTaskSubmit = async (payload: CreateTaskPayload | UpdateTaskPayload) => {
    if (editingTask) {
      await updateTask.mutateAsync({ id: editingTask.id, payload: payload as UpdateTaskPayload });
      toast.success("Tugas berhasil diperbarui.");
    } else {
      await createTask.mutateAsync(payload as CreateTaskPayload);
      toast.success("Tugas berhasil ditambahkan.");
    }
  };

  const handleStatusChange = async (task: Task, nextStatus: TaskStatus) => {
    if (task.status === nextStatus) {
      return;
    }

    try {
      await updateStatus.mutateAsync({ id: task.id, status: nextStatus });
      toast.success(`Status "${task.title}" diperbarui.`);
    } catch (error) {
      toast.error(getErrorMessage(error));
    }
  };

  const handleDelete = async () => {
    if (!deletingTask) {
      return;
    }

    try {
      await deleteTask.mutateAsync(deletingTask.id);
      toast.success(`Tugas "${deletingTask.title}" dihapus.`);
      setDeletingTask(null);
    } catch (error) {
      toast.error(getErrorMessage(error));
    }
  };

  const openEdit = (task: Task) => {
    setEditingTask(task);
    setFormOpen(true);
  };

  const closeForm = () => {
    setFormOpen(false);
    setEditingTask(null);
  };

  const updatingTaskId = updateStatus.isPending ? updateStatus.variables?.id ?? null : null;
  const data = tasksQuery.data;

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-end justify-between gap-3">
        <div>
          <h2 className="text-lg font-bold text-slate-900">Semua Tugas</h2>
          <p className="mt-0.5 text-sm text-slate-500">
            Cari, filter, dan ubah status tugas langsung dari tabel.
          </p>
        </div>
        <Button leftIcon={<PlusIcon />} onClick={() => setFormOpen(true)}>
          Tambah Tugas
        </Button>
      </div>

      <TaskFilters
        search={searchInput}
        status={status}
        priority={priority}
        categoryId={categoryId}
        dueFrom={dueFrom}
        dueTo={dueTo}
        overdueOnly={overdueOnly}
        categories={categories}
        onSearchChange={setSearchInput}
        onStatusChange={(value) => updateQuery({ status: value }, { resetPage: true })}
        onPriorityChange={(value) => updateQuery({ priority: value }, { resetPage: true })}
        onCategoryChange={(value) => updateQuery({ categoryId: value }, { resetPage: true })}
        onDueFromChange={(value) => updateQuery({ dueFrom: value }, { resetPage: true })}
        onDueToChange={(value) => updateQuery({ dueTo: value }, { resetPage: true })}
        onOverdueChange={(value) => updateQuery({ overdueOnly: value }, { resetPage: true })}
        onReset={resetFilters}
        hasActiveFilters={hasActiveFilters}
      />

      {tasksQuery.isError && (
        <div className="rounded-xl border border-red-200 bg-red-50 p-6 text-center">
          <h3 className="text-sm font-semibold text-red-700">Gagal memuat daftar tugas</h3>
          <p className="mt-1 text-sm text-red-600">Periksa koneksi ke backend lalu coba lagi.</p>
          <Button variant="secondary" className="mt-4" onClick={() => void tasksQuery.refetch()}>
            Coba lagi
          </Button>
        </div>
      )}

      {tasksQuery.isLoading && <Spinner size="lg" label="Memuat daftar tugas" />}

      {!tasksQuery.isLoading && !tasksQuery.isError && data && (
        <div className="overflow-hidden rounded-xl border border-slate-200 bg-white shadow-card">
          <div className="flex items-center justify-between border-b border-slate-200 px-4 py-3">
            <p className="text-sm font-medium text-slate-600">
              {data.totalCount > 0 ? `${data.totalCount} tugas ditemukan` : "Tidak ada tugas"}
            </p>
            {tasksQuery.isFetching && (
              <span className="inline-flex items-center gap-1.5 text-xs font-medium text-slate-400">
                <span className="h-3 w-3 animate-spin rounded-full border-2 border-slate-300 border-t-slate-600" />
                Memperbarui
              </span>
            )}
          </div>

          {data.items.length === 0 ? (
            <div className="p-4">
              <EmptyState
                title={hasActiveFilters ? "Tidak ada tugas yang cocok" : "Belum ada tugas"}
                description={
                  hasActiveFilters
                    ? "Coba ubah kata kunci atau reset filter untuk melihat semua tugas."
                    : "Mulai dengan menambahkan tugas pertama kamu."
                }
                action={
                  hasActiveFilters ? (
                    <Button variant="secondary" onClick={resetFilters}>
                      Reset filter
                    </Button>
                  ) : (
                    <Button leftIcon={<PlusIcon />} onClick={() => setFormOpen(true)}>
                      Tambah Tugas
                    </Button>
                  )
                }
              />
            </div>
          ) : (
            <TaskTable
              tasks={data.items}
              sortBy={sortBy}
              sortDir={sortDir}
              updatingTaskId={updatingTaskId}
              onSort={(field) => {
                const nextDir = field === sortBy && sortDir === "asc" ? "desc" : "asc";
                updateQuery({ sortBy: field, sortDir: nextDir }, { resetPage: true });
              }}
              onEdit={openEdit}
              onDelete={setDeletingTask}
              onStatusChange={(task, nextStatus) => void handleStatusChange(task, nextStatus)}
            />
          )}

          <Pagination
            page={data.page}
            pageSize={data.pageSize}
            totalCount={data.totalCount}
            totalPages={data.totalPages}
            hasNext={data.hasNext}
            hasPrevious={data.hasPrevious}
            onPageChange={(nextPage) =>
              updateQuery({ page: nextPage }, { resetPage: false })
            }
            onPageSizeChange={(nextPageSize) =>
              updateQuery({ pageSize: nextPageSize }, { resetPage: true })
            }
          />
        </div>
      )}

      <TaskFormModal
        open={formOpen}
        task={editingTask}
        onClose={closeForm}
        onSubmit={handleTaskSubmit}
      />

      <ConfirmDialog
        open={Boolean(deletingTask)}
        title="Hapus Tugas"
        message={
          deletingTask
            ? `Yakin ingin menghapus tugas "${deletingTask.title}"? Tindakan ini tidak dapat dibatalkan.`
            : ""
        }
        isLoading={deleteTask.isPending}
        onConfirm={() => void handleDelete()}
        onCancel={() => setDeletingTask(null)}
      />
    </div>
  );
}
