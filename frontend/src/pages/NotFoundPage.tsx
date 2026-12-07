import { Link } from "react-router-dom";

export function NotFoundPage() {
  return (
    <div className="flex min-h-[60vh] flex-col items-center justify-center rounded-xl border border-dashed border-slate-300 bg-white/70 px-6 py-16 text-center">
      <span className="text-6xl font-black tracking-tight text-slate-200">404</span>
      <h2 className="mt-3 text-lg font-bold text-slate-900">Halaman tidak ditemukan</h2>
      <p className="mt-1 max-w-md text-sm text-slate-500">
        Halaman yang kamu cari tidak tersedia atau sudah dipindahkan.
      </p>
      <Link
        to="/"
        className="mt-5 inline-flex items-center justify-center rounded-lg bg-blue-600 px-4 py-2 text-sm font-semibold text-white shadow-sm transition hover:bg-blue-700 focus:outline-none focus-visible:ring-2 focus-visible:ring-blue-500 focus-visible:ring-offset-1"
      >
        Kembali ke Dashboard
      </Link>
    </div>
  );
}
