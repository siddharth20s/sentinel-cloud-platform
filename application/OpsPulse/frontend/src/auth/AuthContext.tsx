import { useState, type ReactNode } from "react";
import { AuthContext } from "./AuthContext";
import { authService } from "../services/authService";
import type { LoginResponse } from "../types/auth";

function getStoredSession(): LoginResponse | null {
  const storedSession = sessionStorage.getItem("opspulse-auth");

  if (!storedSession) {
    return null;
  }

  try {
    return JSON.parse(storedSession) as LoginResponse;
  } catch {
    sessionStorage.removeItem("opspulse-auth");
    return null;
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<LoginResponse | null>(
    getStoredSession
  );

  const login = async (credentials: import("../types/auth").LoginRequest) => {
    const response = await authService.login(credentials);

    sessionStorage.setItem("opspulse-auth", JSON.stringify(response));
    setSession(response);
  };

  const logout = () => {
    sessionStorage.removeItem("opspulse-auth");
    setSession(null);
  };

  const value = {
    user: session
      ? { username: session.username, role: session.role }
      : null,
    token: session?.accessToken ?? null,
    isAuthenticated: !!session?.accessToken,
    login,
    logout,
  };

  return (
    <AuthContext.Provider value={value}>
      {children}
    </AuthContext.Provider>
  );
}
