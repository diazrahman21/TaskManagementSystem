export interface StatusBreakdown {
  todo: number;
  inProgress: number;
  completed: number;
}

export interface PriorityBreakdown {
  low: number;
  medium: number;
  high: number;
}

export interface CategoryCount {
  categoryId: string | null;
  name: string;
  count: number;
}

export interface DailyCount {
  date: string;
  count: number;
}

export interface DashboardStats {
  totalTasks: number;
  byStatus: StatusBreakdown;
  byPriority: PriorityBreakdown;
  overdueCount: number;
  dueTodayCount: number;
  dueThisWeekCount: number;
  completionRate: number;
  byCategory: CategoryCount[];
  completedLast7Days: DailyCount[];
}
