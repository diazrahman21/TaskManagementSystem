import { useState } from "react";
import { Button } from "../components/common/Button";
import { ConfirmDialog } from "../components/common/ConfirmDialog";
import { EmptyState } from "../components/common/EmptyState";
import { Spinner } from "../components/common/Spinner";
import { useToast } from "../components/common/Toast";
import { CategoryFormModal } from "../components/categories/CategoryFormModal";
import { CategoryList } from "../components/categories/CategoryList";
import {
  useCategories,
  useCreateCategory,
  useDeleteCategory,
  useUpdateCategory,
} from "../hooks/useCategories";
import type { Category, CategoryPayload } from "../types/category";
import { getErrorMessage } from "../api/axiosClient";

function PlusIcon() {
  return (
    <svg viewBox="0 0 24 24" fill="none" className="h-4 w-4" aria-hidden="true">
      <path d="M12 5v14M5 12h14" stroke="currentColor" strokeWidth="2" strokeLinecap="round" />
    </svg>
  );
}

export function CategoriesPage() {
  const toast = useToast();
  const categoriesQuery = useCategories();
  const createCategory = useCreateCategory();
  const updateCategory = useUpdateCategory();
  const deleteCategory = useDeleteCategory();

  const [formOpen, setFormOpen] = useState(false);
  const [editingCategory, setEditingCategory] = useState<Category | null>(null);
  const [deletingCategory, setDeletingCategory] = useState<Category | null>(null);

  const categories = categoriesQuery.data ?? [];

  const handleSubmit = async (payload: CategoryPayload) => {
    if (editingCategory) {
      await updateCategory.mutateAsync({ id: editingCategory.id, payload });
      toast.success("Kategori berhasil diperbarui.");
    } else {
      await createCategory.mutateAsync(payload);
      toast.success("Kategori berhasil ditambahkan.");
    }
  };

  const handleDelete = async () => {
    if (!deletingCategory) {
      return;
    }

    try {
      await deleteCategory.mutateAsync(deletingCategory.id);
      toast.success(`Kategori "${deletingCategory.name}" dihapus.`);
      setDeletingCategory(null);
    } catch (error) {
      toast.error(getErrorMessage(error));
    }
  };

  const openEdit = (category: Category) => {
    setEditingCategory(category);
    setFormOpen(true);
  };

  const closeForm = () => {
    setFormOpen(false);
    setEditingCategory(null);
  };

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-end justify-between gap-3">
        <div>
          <h2 className="text-lg font-bold text-slate-900">Kategori Tugas</h2>
          <p className="mt-0.5 text-sm text-slate-500">
            Kategori yang masih dipakai tugas tidak dapat dihapus.
          </p>
        </div>
        <Button leftIcon={<PlusIcon />} onClick={() => setFormOpen(true)}>
          Tambah Kategori
        </Button>
      </div>

      {categoriesQuery.isError && (
        <div className="rounded-xl border border-red-200 bg-red-50 p-6 text-center">
          <h3 className="text-sm font-semibold text-red-700">Gagal memuat kategori</h3>
          <p className="mt-1 text-sm text-red-600">Periksa koneksi ke backend lalu coba lagi.</p>
          <Button variant="secondary" className="mt-4" onClick={() => void categoriesQuery.refetch()}>
            Coba lagi
          </Button>
        </div>
      )}

      {categoriesQuery.isLoading && <Spinner size="lg" label="Memuat kategori" />}

      {!categoriesQuery.isLoading &&
        !categoriesQuery.isError &&
        (categories.length === 0 ? (
          <EmptyState
            title="Belum ada kategori"
            description="Buat kategori seperti Kerja, Pribadi, atau Belajar untuk mengelompokkan tugas."
            action={
              <Button leftIcon={<PlusIcon />} onClick={() => setFormOpen(true)}>
                Tambah Kategori
              </Button>
            }
          />
        ) : (
          <CategoryList
            categories={categories}
            onEdit={openEdit}
            onDelete={setDeletingCategory}
          />
        ))}

      <CategoryFormModal
        open={formOpen}
        category={editingCategory}
        onClose={closeForm}
        onSubmit={handleSubmit}
      />

      <ConfirmDialog
        open={Boolean(deletingCategory)}
        title="Hapus Kategori"
        message={
          deletingCategory
            ? deletingCategory.taskCount > 0
              ? `Kategori "${deletingCategory.name}" masih dipakai oleh ${deletingCategory.taskCount} tugas. Pindahkan atau hapus tugas tersebut terlebih dahulu.`
              : `Yakin ingin menghapus kategori "${deletingCategory.name}"?`
            : ""
        }
        isLoading={deleteCategory.isPending}
        onConfirm={() => void handleDelete()}
        onCancel={() => setDeletingCategory(null)}
      />
    </div>
  );
}
