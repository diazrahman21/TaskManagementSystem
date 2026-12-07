import {
  Bar,
  BarChart,
  CartesianGrid,
  Cell,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from "recharts";
import type { PriorityBreakdown } from "../../types/dashboard";
import {
  PRIORITY_CHART_COLORS,
  PRIORITY_LABELS,
} from "../../utils/constants";

interface PriorityChartProps {
  data: PriorityBreakdown;
}

export function PriorityChart({ data }: PriorityChartProps) {
  const chartData = [
    { name: PRIORITY_LABELS.Low, value: data.low, color: PRIORITY_CHART_COLORS.Low },
    { name: PRIORITY_LABELS.Medium, value: data.medium, color: PRIORITY_CHART_COLORS.Medium },
    { name: PRIORITY_LABELS.High, value: data.high, color: PRIORITY_CHART_COLORS.High },
  ];

  const total = chartData.reduce((sum, item) => sum + item.value, 0);

  return (
    <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-card">
      <div className="flex items-baseline justify-between">
        <h2 className="text-sm font-semibold text-slate-800">Distribusi Prioritas</h2>
        <span className="text-xs text-slate-400">{total} tugas</span>
      </div>

      {total === 0 ? (
        <p className="py-16 text-center text-sm text-slate-400">Belum ada data prioritas.</p>
      ) : (
        <div className="mt-2 h-64 w-full">
          <ResponsiveContainer width="100%" height="100%">
            <BarChart data={chartData} margin={{ top: 12, right: 8, bottom: 0, left: -16 }}>
              <CartesianGrid strokeDasharray="3 3" stroke="#e2e8f0" vertical={false} />
              <XAxis
                dataKey="name"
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
                cursor={{ fill: "#f8fafc" }}
                contentStyle={{
                  borderRadius: 10,
                  border: "1px solid #e2e8f0",
                  fontSize: 12,
                }}
              />
              <Bar dataKey="value" name="Tugas" radius={[6, 6, 0, 0]} maxBarSize={56}>
                {chartData.map((entry) => (
                  <Cell key={entry.name} fill={entry.color} />
                ))}
              </Bar>
            </BarChart>
          </ResponsiveContainer>
        </div>
      )}
    </section>
  );
}
