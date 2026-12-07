import type { ReactNode } from "react";

type StatTone = "default" | "blue" | "green" | "red" | "amber" | "violet";

interface StatCardProps {
  label: string;
  value: string | number;
  hint?: string;
  tone?: StatTone;
  icon?: ReactNode;
}

const toneClasses: Record<StatTone, { icon: string; value: string }> = {
  default: { icon: "bg-slate-100 text-slate-600", value: "text-slate-900" },
  blue: { icon: "bg-blue-50 text-blue-600", value: "text-blue-700" },
  green: { icon: "bg-emerald-50 text-emerald-600", value: "text-emerald-700" },
  red: { icon: "bg-red-50 text-red-600", value: "text-red-600" },
  amber: { icon: "bg-amber-50 text-amber-600", value: "text-amber-700" },
  violet: { icon: "bg-violet-50 text-violet-600", value: "text-violet-700" },
};

export function StatCard({ label, value, hint, tone = "default", icon }: StatCardProps) {
  return (
    <div className="flex items-start gap-3 rounded-xl border border-slate-200 bg-white p-4 shadow-card">
      <div
        className={`flex h-10 w-10 shrink-0 items-center justify-center rounded-lg ${toneClasses[tone].icon}`}
        aria-hidden="true"
      >
        {icon ?? (
          <svg viewBox="0 0 24 24" fill="none" className="h-5 w-5">
            <path
              d="M5 12h14M12 5v14"
              stroke="currentColor"
              strokeWidth="1.8"
              strokeLinecap="round"
            />
          </svg>
        )}
      </div>
      <div className="min-w-0">
        <p className="truncate text-xs font-medium uppercase tracking-wide text-slate-500">
          {label}
        </p>
        <p className={`mt-1 text-2xl font-bold leading-none ${toneClasses[tone].value}`}>
          {value}
        </p>
        {hint && <p className="mt-1.5 text-xs text-slate-400">{hint}</p>}
      </div>
    </div>
  );
}
