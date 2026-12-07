import { api } from "./axiosClient";
import type { PagedResult } from "../types/common";
import type { CreateTaskPayload, Task, TaskQuery, TaskStatus, UpdateTaskPayload } from "../types/task";

export const tasksApi = {
  getAll: (params: TaskQuery) =>
    api.get<PagedResult<Task>>("/tasks", { params }).then((response) => response.data),

  getById: (id: string) =>
    api.get<Task>(`/tasks/${id}`).then((response) => response.data),

  create: (payload: CreateTaskPayload) =>
    api.post<Task>("/tasks", payload).then((response) => response.data),

  update: (id: string, payload: UpdateTaskPayload) =>
    api.put<Task>(`/tasks/${id}`, payload).then((response) => response.data),

  updateStatus: (id: string, status: TaskStatus) =>
    api.patch<Task>(`/tasks/${id}/status`, { status }).then((response) => response.data),

  remove: (id: string) => api.delete(`/tasks/${id}`).then(() => undefined),
};
