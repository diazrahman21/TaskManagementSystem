import { useLocation } from "react-router-dom";

interface NavbarProps {
  onMenuClick: () => void;
}

const pageTitles: { match: (pathname: string) => boolean; title: string; description: string }[] = [
  {
    match: (pathname) => pathname === "/",
    title: "Dashboard",
    description: "Ringkasan progres dan beban tugas kamu.",
  },
  {
    match: (pathname) => pathname.startsWith("/tasks"),
    title: "Daftar Tugas",
    description: "Kelola, filter, dan pantau seluruh tugas.",
  },
  {
    match: (pathname) => pathname.startsWith("/categories"),
    title: "Kategori",
    description: "Kelompokkan tugas berdasarkan kategori.",
  },
];

const dateFormatter = new Intl.DateTimeFormat("id-ID", {
  weekday: "long",
  day: "numeric",
  month: "long",
  year: "numeric",
});

export function Navbar({ onMenuClick }: NavbarProps) {
  const { pathname } = useLocation();
  const page = pageTitles.find((item) => item.match(pathname)) ?? {
    title: "Halaman",
    description: "",
  };

  return (
    <header className="sticky top-0 z-20 border-b border-slate-200 bg-white/85 backdrop-blur">
      <div className="flex items-center gap-3 px-4 py-3 sm:px-6 lg:px-8">
        <button
          type="button"
          onClick={onMenuClick}
          className="rounded-lg p-2 text-slate-500 transition hover:bg-slate-100 hover:text-slate-800 lg:hidden"
          aria-label="Buka menu"
        >
          <svg viewBox="0 0 24 24" fill="none" className="h-5 w-5" aria-hidden="true">
            <path d="M4 6h16M4 12h16M4 18h16" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
          </svg>
        </button>

        <div className="min-w-0 flex-1">
          <h1 className="truncate text-base font-bold text-slate-900 sm:text-lg">{page.title}</h1>
          <p className="hidden truncate text-xs text-slate-500 sm:block">{page.description}</p>
        </div>

        <div className="hidden items-center gap-2 rounded-lg border border-slate-200 bg-white px-3 py-1.5 text-xs font-medium text-slate-500 md:flex">
          <svg viewBox="0 0 24 24" fill="none" className="h-4 w-4 text-slate-400" aria-hidden="true">
            <rect x="3.5" y="5" width="17" height="15" rx="2" stroke="currentColor" strokeWidth="1.6" />
            <path d="M3.5 9.5h17M8 3v4M16 3v4" stroke="currentColor" strokeWidth="1.6" strokeLinecap="round" />
          </svg>
          {dateFormatter.format(new Date())}
        </div>

        <div className="flex items-center gap-2">
          <span className="flex h-9 w-9 items-center justify-center rounded-full bg-gradient-to-br from-blue-500 to-violet-500 text-xs font-bold text-white shadow-sm">
            TM
          </span>
        </div>
      </div>
    </header>
  );
}
