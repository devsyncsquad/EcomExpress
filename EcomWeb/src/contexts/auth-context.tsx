// src/contexts/auth-context.tsx
import {
  createContext,
  useContext,
  ReactNode,
  useState,
  useCallback,
  useMemo,
  useEffect,
} from 'react';
import axios from 'axios';
import { useRouter } from 'src/routes/hooks';
import { getApiBaseUrl } from 'src/utils/api-config';

// const baseUrl = process.env.REACT_APP_API_BASE_URL;

interface User {
  userId: number;
  firstName: string;
  lastName: string;
  username: string;
  token: string;
  // Add other user properties as needed
}

interface AuthContextType {
  user: User | null;
  login: (username: string, password: string) => Promise<void>;
  logout: () => void;
  isAuthenticated: boolean;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(null);
  const router = useRouter();
  // ✅ Load user from localStorage on mount
  useEffect(() => {
    const storedUser = localStorage.getItem('user');
    if (storedUser) {
      setUser(JSON.parse(storedUser));
    }
  }, []);
  const login = useCallback(
    async (username: string, password: string) => {
      try {
        const baseUrl = getApiBaseUrl();
        const response = await axios.post(`${baseUrl}/Users/authenticate`, {
          username,
          password,
        });

        const userData = response.data;
        setUser(userData);
        // You might want to store the token in localStorage/sessionStorage here
        localStorage.setItem('userToken', userData.token);
        // ✅ Save full user data to localStorage
        localStorage.setItem('user', JSON.stringify(userData));

        router.push('/');
      } catch (error) {
        console.error('Login failed:', error);
        throw error;
      }
    },
    [router]
  );

  const logout = useCallback(() => {
    setUser(null);
    localStorage.removeItem('userToken');
    localStorage.removeItem('user');

    router.push('/sign-in');
  }, [router]);

  const isAuthenticated = !!user;

  const contextValue = useMemo(
    () => ({
      user,
      login,
      logout,
      isAuthenticated,
    }),
    [user, login, logout, isAuthenticated]
  );

  return <AuthContext.Provider value={contextValue}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (context === undefined) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
}
