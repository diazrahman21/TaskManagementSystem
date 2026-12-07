import { api } from "./axiosClient";
import type { DashboardStats } from "../types/dashboard";

export const dashboardApi = {
  getStats: () => api.get<DashboardStats>("/dashboard/stats").then((response) => response.data),
};
