import type { TaskPriority, TaskStatus } from "../types/task";

export const TASK_STATUSES: TaskStatus[] = ["Todo", "InProgress", "Completed"];
export const TASK_PRIORITIES: TaskPriority[] = ["Low", "Medium", "High"];

export const STATUS_LABELS: Record<TaskStatus, string> = {
  Todo: "Todo",
  InProgress: "In Progress",
  Completed: "Completed",
};

export const STATUS_BADGE_CLASSES: Record<TaskStatus, string> = {
  Todo: "bg-slate-100 text-slate-700 ring-slate-300",
  InProgress: "bg-blue-50 text-blue-700 ring-blue-200",
  Completed: "bg-emerald-50 text-emerald-700 ring-emerald-200",
};

export const STATUS_CHART_COLORS: Record<TaskStatus, string> = {
  Todo: "#94a3b8",
  InProgress: "#3b82f6",
  Completed: "#10b981",
};

export const PRIORITY_LABELS: Record<TaskPriority, string> = {
  Low: "Low",
  Medium: "Medium",
  High: "High",
};

export const PRIORITY_BADGE_CLASSES: Record<TaskPriority, string> = {
  Low: "bg-emerald-50 text-emerald-700 ring-emerald-200",
  Medium: "bg-amber-50 text-amber-700 ring-amber-200",
  High: "bg-red-50 text-red-700 ring-red-200",
};

export const PRIORITY_CHART_COLORS: Record<TaskPriority, string> = {
  Low: "#86efac",
  Medium: "#fbbf24",
  High: "#ef4444",
};

export const DEFAULT_PAGE_SIZE = 10;
export const PAGE_SIZE_OPTIONS = [5, 10, 20, 50];
