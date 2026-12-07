const dateFormatter = new Intl.DateTimeFormat("id-ID", {
  day: "2-digit",
  month: "short",
  year: "numeric",
});

const dateTimeFormatter = new Intl.DateTimeFormat("id-ID", {
  day: "2-digit",
  month: "short",
  year: "numeric",
  hour: "2-digit",
  minute: "2-digit",
});

const dateOnlyFormatter = new Intl.DateTimeFormat("id-ID", {
  day: "2-digit",
  month: "short",
  year: "numeric",
  timeZone: "UTC",
});

export function formatDate(value?: string | null): string {
  if (!value) {
    return "—";
  }

  return dateFormatter.format(new Date(value));
}

/** Format tanggal tanpa konversi timezone (untuk due date yang bersifat date-only). */
export function formatDateOnly(value?: string | null): string {
  if (!value) {
    return "—";
  }

  const date = new Date(`${value.slice(0, 10)}T00:00:00Z`);
  return Number.isNaN(date.getTime()) ? "—" : dateOnlyFormatter.format(date);
}

export function formatDateTime(value?: string | null): string {
  if (!value) {
    return "—";
  }

  return dateTimeFormatter.format(new Date(value));
}

/** Nilai untuk <input type="date"> (yyyy-MM-dd). */
export function toDateInputValue(value?: string | null): string {
  return value ? value.slice(0, 10) : "";
}

/** Tanggal hari ini (UTC) dalam format yyyy-MM-dd. */
export function todayInputValue(): string {
  return new Date().toISOString().slice(0, 10);
}

/** Mengubah nilai input date menjadi ISO 8601 UTC. */
export function toUtcIsoDate(value?: string | null): string | null {
  return value ? `${value}T00:00:00Z` : null;
}
