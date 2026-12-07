import type { FieldValues, Path, UseFormSetError } from "react-hook-form";
import { getProblemDetails } from "../api/axiosClient";

/**
 * Memetakan error validasi API (ProblemDetails.errors) ke field form.
 */
export function applyApiFieldErrors<T extends FieldValues>(
  error: unknown,
  setError: UseFormSetError<T>,
  knownFields: readonly Path<T>[],
): boolean {
  const problem = getProblemDetails(error);
  const entries = Object.entries(problem?.errors ?? {});

  let mapped = false;

  for (const [field, messages] of entries) {
    if (messages.length === 0) {
      continue;
    }

    if (!knownFields.includes(field as Path<T>)) {
      continue;
    }

    setError(field as Path<T>, {
      type: "server",
      message: messages[0],
    });
    mapped = true;
  }

  return mapped;
}
