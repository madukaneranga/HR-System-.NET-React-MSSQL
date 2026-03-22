import { Navigate, Outlet } from 'react-router-dom'
import { useAuth } from '../contexts/AuthContext'

export default function ProtectedRoute({ requiredRole, children }) {
  const { isAuthenticated, auth } = useAuth()

  if (!isAuthenticated) {
    return <Navigate to="/login" replace />
  }

  if (requiredRole && auth?.role !== requiredRole) {
    return <Navigate to="/dashboard" replace />
  }

  // Wrap children (for role-guarded leaf routes) or render nested routes
  return children ? children : <Outlet />
}
