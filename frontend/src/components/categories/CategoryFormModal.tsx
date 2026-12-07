import { useEffect, useState } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { useForm, type Path } from "react-hook-form";
import { Button } from "../common/Button";
import { Modal } from "../common/Modal";
import {
  categorySchema,
  type CategoryFormValues,
} from "../../schemas/categorySchema";
import type { Category, CategoryPayload } from "../../types/category";
import { getErrorMessage } from "../../api/axiosClient";
import { applyApiFieldErrors } from "../../utils/formErrors";

interface CategoryFormModalProps {
  open: boolean;
  category: Category | null;
  onClose: () => void;
  onSubmit: (payload: CategoryPayload) => Promise<void>;
}

const KNOWN_FIELDS: Path<CategoryFormValues>[] = ["name", "color"];
const DEFAULT_COLOR = "#3B82F6";

const buildDefaultValues = (category: Category | null): CategoryFormValues => ({
  name: category?.name ?? "",
  color: category?.color ?? "",
});

export function CategoryFormModal({
  open,
  category,
  onClose,
  onSubmit,
}: CategoryFormModalProps) {
  const isEditing = category !== null;
  const [submitError, setSubmitError] = useState<string | null>(null);

  const {
    register,
    handleSubmit,
    reset,
    setError,
    setValue,
    watch,
    formState: { errors, isSubmitting },
  } = useForm<CategoryFormValues>({
    resolver: zodResolver(categorySchema),
    defaultValues: buildDefaultValues(category),
  });

  const colorValue = watch("color") ?? "";
  const pickerValue = /^#([0-9A-Fa-f]{6})$/.test(colorValue) ? colorValue : DEFAULT_COLOR;

  useEffect(() => {
    if (!open) {
      return;
    }

    reset(buildDefaultValues(category));
    setSubmitError(null);
  }, [open, category, reset]);

  const submitForm = handleSubmit(async (values) => {
    setSubmitError(null);

    try {
      await onSubmit({
        name: values.name.trim(),
        color: values.color ? values.color.toUpperCase() : null,
      });
      onClose();
    } catch (error) {
      const mapped = applyApiFieldErrors(error, setError, KNOWN_FIELDS);
      setSubmitError(mapped ? null : getErrorMessage(error));
    }
  });

  return (
    <Modal
      open={open}
      title={isEditing ? "Edit Kategori" : "Tambah Kategori"}
      description={
        isEditing
          ? "Perbarui nama atau warna kategori."
          : "Buat kategori baru untuk mengelompokkan tugas."
      }
      onClose={onClose}
      size="sm"
      footer={
        <>
          <Button variant="secondary" onClick={onClose} disabled={isSubmitting}>
            Batal
          </Button>
          <Button type="submit" form="category-form" isLoading={isSubmitting}>
            {isEditing ? "Simpan Perubahan" : "Tambah Kategori"}
          </Button>
        </>
      }
    >
      <form id="category-form" onSubmit={submitForm} className="space-y-4" noValidate>
        {submitError && (
          <div
            role="alert"
            className="rounded-lg border border-red-200 bg-red-50 px-3 py-2 text-sm font-medium text-red-700"
          >
            {submitError}
          </div>
        )}

        <div>
          <label htmlFor="category-name" className="label">
            Nama Kategori <span className="text-red-500">*</span>
          </label>
          <input
            id="category-name"
            type="text"
            placeholder="Contoh: Kerja"
            maxLength={100}
            className="input"
            aria-invalid={errors.name ? "true" : "false"}
            {...register("name")}
          />
          {errors.name && <p className="field-error">{errors.name.message}</p>}
        </div>

        <div>
          <label htmlFor="category-color" className="label">
            Warna
          </label>
          <div className="flex items-center gap-2">
            <input
              type="color"
              value={pickerValue}
              onChange={(event) =>
                setValue("color", event.target.value, {
                  shouldValidate: true,
                  shouldDirty: true,
                })
              }
              className="h-10 w-12 cursor-pointer rounded-lg border border-slate-300 bg-white p-1"
              aria-label="Pilih warna kategori"
            />
            <input
              id="category-color"
              type="text"
              placeholder="#3B82F6"
              maxLength={7}
              className="input font-mono uppercase"
              {...register("color")}
            />
            {colorValue && (
              <button
                type="button"
                onClick={() => setValue("color", "", { shouldValidate: true, shouldDirty: true })}
                className="shrink-0 rounded-lg px-2 py-1 text-xs font-semibold text-slate-500 transition hover:bg-slate-100 hover:text-slate-700"
              >
                Hapus
              </button>
            )}
          </div>
          <p className="mt-1 text-xs text-slate-400">Format hex 6 digit, contoh #3B82F6.</p>
          {errors.color && <p className="field-error">{errors.color.message}</p>}
        </div>
      </form>
    </Modal>
  );
}
