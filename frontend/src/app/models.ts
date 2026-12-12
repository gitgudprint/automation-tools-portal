export interface Tool {
  id: number;
  name: string;
  description: string | null;
  category: string;
  url: string;
  sortOrder: number;
  isActive: boolean;
}

export interface ToolRequest {
  name: string;
  description: string | null;
  category: string;
  url: string;
  sortOrder: number;
  isActive: boolean;
}

export interface ToolAccess {
  userId: number;
  username: string;
  grantedAt: string;
}

export interface LoginResponse {
  accessToken: string;
  expiresAt: string;
  username: string;
  role: string;
}

export interface ProblemDetails {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}
