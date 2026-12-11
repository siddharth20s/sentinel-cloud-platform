
import {
  createContext,
  useContext,
  useState,
  type ReactNode,
} from "react";
import { authService } from "../services/authService";
import type {
  AuthUser,
  LoginRequest,
  LoginResponse,
} from "../types/auth";

interface AuthContextType {
  user: AuthUser | null;
  token: string | null;
  isAuthenticated: boolean;
  login: (credentials: LoginRequest) => Promise<void>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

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

  const login = async (credentials: LoginRequest) => {
    const response = await authService.login(credentials);

    sessionStorage.setItem("opspulse-auth", JSON.stringify(response));
    setSession(response);
  };

  const logout = () => {
    sessionStorage.removeItem("opspulse-auth");
    setSession(null);
  };

  const value: AuthContextType = {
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

export function useAuth() {
  const context = useContext(AuthContext);

  if (!context) {
    throw new Error("useAuth must be used within an AuthProvider");
  }

  return context;
}
