import { useMutation, useQuery, useQueryClient, type QueryClient } from "@tanstack/react-query";
import { categoriesApi } from "../api/categoriesApi";
import type { CategoryPayload } from "../types/category";

const invalidateCategoryData = (queryClient: QueryClient) => {
  void queryClient.invalidateQueries({ queryKey: ["categories"] });
  void queryClient.invalidateQueries({ queryKey: ["tasks"] });
  void queryClient.invalidateQueries({ queryKey: ["dashboard"] });
};

export const useCategories = () =>
  useQuery({
    queryKey: ["categories"],
    queryFn: categoriesApi.getAll,
  });

export const useCreateCategory = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: categoriesApi.create,
    onSuccess: () => invalidateCategoryData(queryClient),
  });
};

export const useUpdateCategory = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, payload }: { id: string; payload: CategoryPayload }) =>
      categoriesApi.update(id, payload),
    onSuccess: () => invalidateCategoryData(queryClient),
  });
};

export const useDeleteCategory = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: categoriesApi.remove,
    onSuccess: () => invalidateCategoryData(queryClient),
  });
};
