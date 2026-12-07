import { api } from "./axiosClient";
import type { Category, CategoryPayload } from "../types/category";

export const categoriesApi = {
  getAll: () => api.get<Category[]>("/categories").then((response) => response.data),

  getById: (id: string) =>
    api.get<Category>(`/categories/${id}`).then((response) => response.data),

  create: (payload: CategoryPayload) =>
    api.post<Category>("/categories", payload).then((response) => response.data),

  update: (id: string, payload: CategoryPayload) =>
    api.put<Category>(`/categories/${id}`, payload).then((response) => response.data),

  remove: (id: string) => api.delete(`/categories/${id}`).then(() => undefined),
};
