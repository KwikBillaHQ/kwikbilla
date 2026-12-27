export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors?: Record<string, string[]> | null;
  traceId?: string | null;
}

export interface Page<T> {
  items: T[];
  page: number;
  hasNext: boolean;
}

export interface ClientConfig {
  whatsAppNumber: string;
}