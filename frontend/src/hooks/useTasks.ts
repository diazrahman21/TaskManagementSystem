import {
  keepPreviousData,
  useMutation,
  useQuery,
  useQueryClient,
  type QueryClient,
} from "@tanstack/react-query";
import { tasksApi } from "../api/tasksApi";
import type { TaskQuery } from "../types/task";

const invalidateTaskData = (queryClient: QueryClient) => {
  void queryClient.invalidateQueries({ queryKey: ["tasks"] });
  void queryClient.invalidateQueries({ queryKey: ["dashboard"] });
  void queryClient.invalidateQueries({ queryKey: ["categories"] });
};

export const useTasks = (params: TaskQuery) =>
  useQuery({
    queryKey: ["tasks", params],
    queryFn: () => tasksApi.getAll(params),
    placeholderData: keepPreviousData,
  });

export const useCreateTask = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: tasksApi.create,
    onSuccess: () => invalidateTaskData(queryClient),
  });
};

export const useUpdateTask = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, payload }: { id: string; payload: Parameters<typeof tasksApi.update>[1] }) =>
      tasksApi.update(id, payload),
    onSuccess: () => invalidateTaskData(queryClient),
  });
};

export const useUpdateTaskStatus = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, status }: { id: string; status: Parameters<typeof tasksApi.updateStatus>[1] }) =>
      tasksApi.updateStatus(id, status),
    onSuccess: () => invalidateTaskData(queryClient),
  });
};

export const useDeleteTask = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: tasksApi.remove,
    onSuccess: () => invalidateTaskData(queryClient),
  });
};
