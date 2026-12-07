import { useEffect, useState } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { useForm, type Path } from "react-hook-form";
import { Button } from "../common/Button";
import { Modal } from "../common/Modal";
import { useCategories } from "../../hooks/useCategories";
import {
  createTaskSchema,
  taskSchema,
  type TaskFormValues,
} from "../../schemas/taskSchema";
import type { CreateTaskPayload, Task, UpdateTaskPayload } from "../../types/task";
import { getErrorMessage } from "../../api/axiosClient";
import { applyApiFieldErrors } from "../../utils/formErrors";
import {
  PRIORITY_LABELS,
  STATUS_LABELS,
  TASK_PRIORITIES,
  TASK_STATUSES,
} from "../../utils/constants";
import { toDateInputValue, todayInputValue, toUtcIsoDate } from "../../utils/date";

interface TaskFormModalProps {
  open: boolean;
  task: Task | null;
  onClose: () => void;
  onSubmit: (payload: CreateTaskPayload | UpdateTaskPayload) => Promise<void>;
}

const KNOWN_FIELDS: Path<TaskFormValues>[] = [
  "title",
  "description",
  "priority",
  "status",
  "dueDate",
  "categoryId",
];

const buildDefaultValues = (task: Task | null): TaskFormValues => ({
  title: task?.title ?? "",
  description: task?.description ?? "",
  priority: task?.priority ?? "Medium",
  status: task?.status ?? "Todo",
  dueDate: toDateInputValue(task?.dueDate),
  categoryId: task?.category?.id ?? "",
});

export function TaskFormModal({ open, task, onClose, onSubmit }: TaskFormModalProps) {
  const isEditing = task !== null;
  const { data: categories = [] } = useCategories();
  const [submitError, setSubmitError] = useState<string | null>(null);

  const {
    register,
    handleSubmit,
    reset,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<TaskFormValues>({
    resolver: zodResolver(isEditing ? taskSchema : createTaskSchema),
    defaultValues: buildDefaultValues(task),
  });

  useEffect(() => {
    if (!open) {
      return;
    }

    reset(buildDefaultValues(task));
    setSubmitError(null);
  }, [open, task, reset]);

  const submitForm = handleSubmit(async (values) => {
    setSubmitError(null);

    const payload = {
      title: values.title.trim(),
      description: values.description?.trim() ? values.description.trim() : null,
      priority: values.priority,
      dueDate: toUtcIsoDate(values.dueDate),
      categoryId: values.categoryId ? values.categoryId : null,
    };

    try {
      if (isEditing) {
        await onSubmit({ ...payload, status: values.status });
      } else {
        await onSubmit(payload);
      }
      onClose();
    } catch (error) {
      const mapped = applyApiFieldErrors(error, setError, KNOWN_FIELDS);
      setSubmitError(mapped ? null : getErrorMessage(error));
    }
  });

  return (
    <Modal
      open={open}
      title={isEditing ? "Edit Tugas" : "Tambah Tugas"}
      description={
        isEditing
          ? "Perbarui detail tugas lalu simpan perubahan."
          : "Isi detail tugas baru. Status awal otomatis Todo."
      }
      onClose={onClose}
      size="lg"
      footer={
        <>
          <Button variant="secondary" onClick={onClose} disabled={isSubmitting}>
            Batal
          </Button>
          <Button type="submit" form="task-form" isLoading={isSubmitting}>
            {isEditing ? "Simpan Perubahan" : "Tambah Tugas"}
          </Button>
        </>
      }
    >
      <form id="task-form" onSubmit={submitForm} className="space-y-4" noValidate>
        {submitError && (
          <div
            role="alert"
            className="rounded-lg border border-red-200 bg-red-50 px-3 py-2 text-sm font-medium text-red-700"
          >
            {submitError}
          </div>
        )}

        <div>
          <label htmlFor="task-title" className="label">
            Judul <span className="text-red-500">*</span>
          </label>
          <input
            id="task-title"
            type="text"
            placeholder="Contoh: Siapkan laporan bulanan"
            maxLength={200}
            className="input"
            aria-invalid={errors.title ? "true" : "false"}
            {...register("title")}
          />
          {errors.title && <p className="field-error">{errors.title.message}</p>}
        </div>

        <div>
          <label htmlFor="task-description" className="label">
            Deskripsi
          </label>
          <textarea
            id="task-description"
            rows={3}
            placeholder="Detail tambahan tentang tugas ini (opsional)"
            maxLength={2000}
            className="input resize-y"
            {...register("description")}
          />
          {errors.description && <p className="field-error">{errors.description.message}</p>}
        </div>

        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
          <div>
            <label htmlFor="task-priority" className="label">
              Prioritas <span className="text-red-500">*</span>
            </label>
            <select id="task-priority" className="input" {...register("priority")}>
              {TASK_PRIORITIES.map((priority) => (
                <option key={priority} value={priority}>
                  {PRIORITY_LABELS[priority]}
                </option>
              ))}
            </select>
            {errors.priority && <p className="field-error">{errors.priority.message}</p>}
          </div>

          <div>
            <label htmlFor="task-due-date" className="label">
              Due Date
            </label>
            <input
              id="task-due-date"
              type="date"
              min={isEditing ? undefined : todayInputValue()}
              className="input"
              {...register("dueDate")}
            />
            {errors.dueDate && <p className="field-error">{errors.dueDate.message}</p>}
          </div>
        </div>

        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
          <div>
            <label htmlFor="task-category" className="label">
              Kategori
            </label>
            <select id="task-category" className="input" {...register("categoryId")}>
              <option value="">Tanpa kategori</option>
              {categories.map((category) => (
                <option key={category.id} value={category.id}>
                  {category.name}
                </option>
              ))}
            </select>
            {errors.categoryId && <p className="field-error">{errors.categoryId.message}</p>}
          </div>

          {isEditing && (
            <div>
              <label htmlFor="task-status" className="label">
                Status
              </label>
              <select id="task-status" className="input" {...register("status")}>
                {TASK_STATUSES.map((status) => (
                  <option key={status} value={status}>
                    {STATUS_LABELS[status]}
                  </option>
                ))}
              </select>
              {errors.status && <p className="field-error">{errors.status.message}</p>}
            </div>
          )}
        </div>
      </form>
    </Modal>
  );
}
