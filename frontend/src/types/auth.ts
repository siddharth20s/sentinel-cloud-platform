
export type UserRole = "Admin" | "Engineer" | "Viewer";

export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  tokenType: string;
  expiresInMinutes: number;
  username: string;
  role: UserRole;
}

export interface AuthUser {
  username: string;
  role: UserRole;
}
