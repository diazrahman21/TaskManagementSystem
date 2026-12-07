import {
  Cell,
  Legend,
  Pie,
  PieChart,
  ResponsiveContainer,
  Tooltip,
} from "recharts";
import type { StatusBreakdown } from "../../types/dashboard";
import {
  STATUS_CHART_COLORS,
  STATUS_LABELS,
} from "../../utils/constants";

interface StatusChartProps {
  data: StatusBreakdown;
}

export function StatusChart({ data }: StatusChartProps) {
  const chartData = [
    { name: STATUS_LABELS.Todo, value: data.todo, color: STATUS_CHART_COLORS.Todo },
    {
      name: STATUS_LABELS.InProgress,
      value: data.inProgress,
      color: STATUS_CHART_COLORS.InProgress,
    },
    {
      name: STATUS_LABELS.Completed,
      value: data.completed,
      color: STATUS_CHART_COLORS.Completed,
    },
  ];

  const total = chartData.reduce((sum, item) => sum + item.value, 0);

  return (
    <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-card">
      <div className="flex items-baseline justify-between">
        <h2 className="text-sm font-semibold text-slate-800">Distribusi Status</h2>
        <span className="text-xs text-slate-400">{total} tugas</span>
      </div>

      {total === 0 ? (
        <p className="py-16 text-center text-sm text-slate-400">Belum ada data status.</p>
      ) : (
        <div className="mt-2 h-64 w-full">
          <ResponsiveContainer width="100%" height="100%">
            <PieChart>
              <Pie
                data={chartData}
                dataKey="value"
                nameKey="name"
                innerRadius={55}
                outerRadius={88}
                paddingAngle={3}
                stroke="none"
              >
                {chartData.map((entry) => (
                  <Cell key={entry.name} fill={entry.color} />
                ))}
              </Pie>
              <Tooltip
                contentStyle={{
                  borderRadius: 10,
                  border: "1px solid #e2e8f0",
                  fontSize: 12,
                }}
              />
              <Legend
                iconType="circle"
                iconSize={8}
                wrapperStyle={{ fontSize: 12, color: "#475569" }}
              />
            </PieChart>
          </ResponsiveContainer>
        </div>
      )}
    </section>
  );
}
