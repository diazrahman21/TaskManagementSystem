export interface Category {
  id: string;
  name: string;
  color: string | null;
  taskCount: number;
  createdAt: string;
  updatedAt: string | null;
}

export interface CategoryPayload {
  name: string;
  color?: string | null;
}
