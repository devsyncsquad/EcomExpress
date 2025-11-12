// src/components/protected-route.tsx
import { Navigate, Outlet } from 'react-router-dom';
import { useAuth } from 'src/contexts/auth-context';
import { ReactNode } from 'react';

interface ProtectedRouteProps {
  children?: ReactNode;
}

export function ProtectedRoute({ children }: ProtectedRouteProps) {
  const { isAuthenticated } = useAuth();
  const token = localStorage.getItem('userToken');
  if (!token) {
    return <Navigate to="/sign-in" replace />;
  }

  if (children) {
    return children;
  }

  return <Outlet />;
}
