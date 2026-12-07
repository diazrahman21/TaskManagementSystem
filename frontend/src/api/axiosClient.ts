import axios from "axios";
import type { ProblemDetails } from "../types/common";

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL ?? "/api",
  headers: { "Content-Type": "application/json" },
});

api.interceptors.response.use(
  (response) => response,
  (error) => Promise.reject((error.response?.data as ProblemDetails | undefined) ?? error),
);

export function isProblemDetails(value: unknown): value is ProblemDetails {
  return (
    typeof value === "object" &&
    value !== null &&
    ("title" in value || "detail" in value || "errors" in value)
  );
}

export function getProblemDetails(error: unknown): ProblemDetails | null {
  return isProblemDetails(error) ? error : null;
}

export function getErrorMessage(error: unknown, fallback = "Terjadi kesalahan. Silakan coba lagi."): string {
  const problem = getProblemDetails(error);

  return problem?.detail ?? problem?.title ?? fallback;
}
