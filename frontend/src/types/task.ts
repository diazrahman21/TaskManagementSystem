export type TaskStatus = "Todo" | "InProgress" | "Completed";
export type TaskPriority = "Low" | "Medium" | "High";

export interface CategorySummary {
  id: string;
  name: string;
  color: string | null;
}

export interface Task {
  id: string;
  title: string;
  description: string | null;
  status: TaskStatus;
  priority: TaskPriority;
  dueDate: string | null;
  completedAt: string | null;
  isOverdue: boolean;
  category: CategorySummary | null;
  createdAt: string;
  updatedAt: string | null;
}

export interface TaskQuery {
  search?: string;
  status?: TaskStatus;
  priority?: TaskPriority;
  categoryId?: string;
  dueFrom?: string;
  dueTo?: string;
  overdueOnly?: boolean;
  sortBy?: string;
  sortDir?: "asc" | "desc";
  page?: number;
  pageSize?: number;
}

export interface CreateTaskPayload {
  title: string;
  description?: string | null;
  priority: TaskPriority;
  dueDate?: string | null;
  categoryId?: string | null;
}

export interface UpdateTaskPayload extends CreateTaskPayload {
  status?: TaskStatus;
}
