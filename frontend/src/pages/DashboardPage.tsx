import { Link } from "react-router-dom";
import {
  Area,
  AreaChart,
  CartesianGrid,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from "recharts";
import { Button } from "../components/common/Button";
import { EmptyState } from "../components/common/EmptyState";
import { Spinner } from "../components/common/Spinner";
import { PriorityChart } from "../components/dashboard/PriorityChart";
import { StatCard } from "../components/dashboard/StatCard";
import { StatusChart } from "../components/dashboard/StatusChart";
import { PriorityBadge } from "../components/tasks/PriorityBadge";
import { useDashboard } from "../hooks/useDashboard";
import { useTasks } from "../hooks/useTasks";
import { formatDateOnly } from "../utils/date";

const icons = {
  total: (
    <svg viewBox="0 0 24 24" fill="none" className="h-5 w-5">
      <path d="M5 7h14M5 12h14M5 17h8" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
    </svg>
  ),
  todo: (
    <svg viewBox="0 0 24 24" fill="none" className="h-5 w-5">
      <circle cx="12" cy="12" r="8" stroke="currentColor" strokeWidth="1.7" />
      <path d="M12 8v4l2.5 1.5" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" />
    </svg>
  ),
  progress: (
    <svg viewBox="0 0 24 24" fill="none" className="h-5 w-5">
      <path d="M4 12a8 8 0 018-8" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
      <path d="M12 4a8 8 0 11-8 8" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" opacity=".3" />
    </svg>
  ),
  completed: (
    <svg viewBox="0 0 24 24" fill="none" className="h-5 w-5">
      <circle cx="12" cy="12" r="8" stroke="currentColor" strokeWidth="1.7" />
      <path d="M8.5 12.5l2.2 2.2 4.8-5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round" />
    </svg>
  ),
  overdue: (
    <svg viewBox="0 0 24 24" fill="none" className="h-5 w-5">
      <path d="M12 3l9 16H3L12 3z" stroke="currentColor" strokeWidth="1.7" strokeLinejoin="round" />
      <path d="M12 9v4M12 16.2v.1" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
    </svg>
  ),
  today: (
    <svg viewBox="0 0 24 24" fill="none" className="h-5 w-5">
      <rect x="3.5" y="5" width="17" height="15" rx="2" stroke="currentColor" strokeWidth="1.6" />
      <path d="M3.5 9.5h17M8 3v4M16 3v4" stroke="currentColor" strokeWidth="1.6" strokeLinecap="round" />
      <circle cx="12" cy="14.5" r="1.5" fill="currentColor" />
    </svg>
  ),
  week: (
    <svg viewBox="0 0 24 24" fill="none" className="h-5 w-5">
      <rect x="3.5" y="5" width="17" height="15" rx="2" stroke="currentColor" strokeWidth="1.6" />
      <path d="M3.5 9.5h17M7 13.5h3M7 16.5h6" stroke="currentColor" strokeWidth="1.6" strokeLinecap="round" />
    </svg>
  ),
  rate: (
    <svg viewBox="0 0 24 24" fill="none" className="h-5 w-5">
      <path d="M4 17l5-5 3.5 3.5L20 8" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round" />
      <path d="M14.5 8H20v5.5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round" />
    </svg>
  ),
};

export function DashboardPage() {
  const statsQuery = useDashboard();
  const overdueQuery = useTasks({
    overdueOnly: true,
    pageSize: 5,
    sortBy: "dueDate",
    sortDir: "asc",
  });

  if (statsQuery.isLoading) {
    return <Spinner size="lg" label="Memuat statistik dashboard" />;
  }

  if (statsQuery.isError || !statsQuery.data) {
    return (
      <div className="rounded-xl border border-red-200 bg-red-50 p-6 text-center">
        <h2 className="text-sm font-semibold text-red-700">Gagal memuat dashboard</h2>
        <p className="mt-1 text-sm text-red-600">Pastikan backend API berjalan dan dapat diakses.</p>
        <Button variant="secondary" className="mt-4" onClick={() => void statsQuery.refetch()}>
          Coba lagi
        </Button>
      </div>
    );
  }

  const stats = statsQuery.data;
  const overdueItems = overdueQuery.data?.items ?? [];
  const trendData = stats.completedLast7Days.map((item) => ({
    ...item,
    label: item.date.slice(5).split("-").reverse().join("/"),
  }));

  return (
    <div className="space-y-5">
      <section className="grid grid-cols-2 gap-3 md:grid-cols-4">
        <StatCard label="Total Tugas" value={stats.totalTasks} icon={icons.total} />
        <StatCard label="Todo" value={stats.byStatus.todo} tone="default" icon={icons.todo} />
        <StatCard
          label="In Progress"
          value={stats.byStatus.inProgress}
          tone="blue"
          icon={icons.progress}
        />
        <StatCard
          label="Completed"
          value={stats.byStatus.completed}
          tone="green"
          icon={icons.completed}
        />
        <StatCard
          label="Overdue"
          value={stats.overdueCount}
          tone="red"
          hint="Melewati due date"
          icon={icons.overdue}
        />
        <StatCard
          label="Due Hari Ini"
          value={stats.dueTodayCount}
          tone="amber"
          hint="Belum selesai"
          icon={icons.today}
        />
        <StatCard
          label="Due Minggu Ini"
          value={stats.dueThisWeekCount}
          tone="violet"
          hint="7 hari ke depan"
          icon={icons.week}
        />
        <StatCard
          label="Completion Rate"
          value={`${stats.completionRate.toFixed(1)}%`}
          tone="green"
          hint={`${stats.byStatus.completed} dari ${stats.totalTasks} tugas`}
          icon={icons.rate}
        />
      </section>

      <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
        <StatusChart data={stats.byStatus} />
        <PriorityChart data={stats.byPriority} />
      </div>

      <div className="grid grid-cols-1 gap-4 lg:grid-cols-3">
        <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-card lg:col-span-2">
          <div className="flex items-baseline justify-between">
            <h2 className="text-sm font-semibold text-slate-800">Tugas Selesai 7 Hari Terakhir</h2>
            <span className="text-xs text-slate-400">UTC</span>
          </div>
          <div className="mt-2 h-56 w-full">
            <ResponsiveContainer width="100%" height="100%">
              <AreaChart data={trendData} margin={{ top: 12, right: 8, bottom: 0, left: -16 }}>
                <defs>
                  <linearGradient id="completedFill" x1="0" y1="0" x2="0" y2="1">
                    <stop offset="0%" stopColor="#10b981" stopOpacity={0.35} />
                    <stop offset="100%" stopColor="#10b981" stopOpacity={0.02} />
                  </linearGradient>
                </defs>
                <CartesianGrid strokeDasharray="3 3" stroke="#e2e8f0" vertical={false} />
                <XAxis
                  dataKey="label"
                  tickLine={false}
                  axisLine={{ stroke: "#e2e8f0" }}
                  tick={{ fontSize: 12, fill: "#64748b" }}
                />
                <YAxis
                  allowDecimals={false}
                  tickLine={false}
                  axisLine={false}
                  tick={{ fontSize: 12, fill: "#94a3b8" }}
                />
                <Tooltip
                  contentStyle={{
                    borderRadius: 10,
                    border: "1px solid #e2e8f0",
                    fontSize: 12,
                  }}
                />
                <Area
                  type="monotone"
                  dataKey="count"
                  name="Selesai"
                  stroke="#10b981"
                  strokeWidth={2}
                  fill="url(#completedFill)"
                />
              </AreaChart>
            </ResponsiveContainer>
          </div>
        </section>

        <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-card">
          <div className="flex items-center justify-between">
            <h2 className="text-sm font-semibold text-slate-800">Tugas Overdue</h2>
            <Link
              to="/tasks?overdueOnly=true"
              className="text-xs font-semibold text-blue-600 transition hover:text-blue-700"
            >
              Lihat semua
            </Link>
          </div>

          <div className="mt-3 space-y-2">
            {overdueQuery.isLoading && <Spinner size="sm" label="Memuat tugas overdue" />}

            {!overdueQuery.isLoading && overdueItems.length === 0 && (
              <EmptyState
                title="Tidak ada tugas overdue"
                description="Semua tugas masih dalam tenggat. Kerja bagus!"
              />
            )}

            {overdueItems.map((task) => (
              <div
                key={task.id}
                className="rounded-lg border border-slate-100 bg-slate-50/60 px-3 py-2.5"
              >
                <div className="flex items-start justify-between gap-2">
                  <p className="line-clamp-2 text-sm font-medium text-slate-700">{task.title}</p>
                  <PriorityBadge priority={task.priority} />
                </div>
                <div className="mt-1.5 flex items-center gap-2 text-xs text-slate-500">
                  <span className="font-semibold text-red-600">{formatDateOnly(task.dueDate)}</span>
                  {task.category && (
                    <>
                      <span aria-hidden="true">·</span>
                      <span className="truncate">{task.category.name}</span>
                    </>
                  )}
                </div>
              </div>
            ))}
          </div>
        </section>
      </div>
    </div>
  );
}
