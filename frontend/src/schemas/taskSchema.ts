import { z } from "zod";
import { todayInputValue } from "../utils/date";

export const taskSchema = z.object({
  title: z
    .string()
    .trim()
    .min(3, "Minimal 3 karakter")
    .max(200, "Maksimal 200 karakter"),
  description: z.string().max(2000, "Maksimal 2000 karakter").optional(),
  priority: z.enum(["Low", "Medium", "High"]),
  status: z.enum(["Todo", "InProgress", "Completed"]).optional(),
  dueDate: z.string().optional(),
  categoryId: z.string().uuid("Kategori tidak valid").optional().or(z.literal("")),
});

export const createTaskSchema = taskSchema.superRefine((values, context) => {
  if (values.dueDate && values.dueDate < todayInputValue()) {
    context.addIssue({
      code: z.ZodIssueCode.custom,
      path: ["dueDate"],
      message: "Due date tidak boleh di masa lalu",
    });
  }
});

export type TaskFormValues = z.infer<typeof taskSchema>;
