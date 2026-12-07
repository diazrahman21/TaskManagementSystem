import { z } from "zod";

export const categorySchema = z.object({
  name: z
    .string()
    .trim()
    .min(1, "Nama kategori wajib diisi")
    .max(100, "Maksimal 100 karakter"),
  color: z
    .string()
    .regex(/^#([0-9A-Fa-f]{6})$/, "Warna harus hex 6 digit, contoh #3B82F6")
    .optional()
    .or(z.literal("")),
});

export type CategoryFormValues = z.infer<typeof categorySchema>;
