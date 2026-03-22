import { createContext, useContext, useState, useCallback } from 'react'
import { jwtDecode } from 'jwt-decode'

const AuthContext = createContext(null)

const TOKEN_KEY = 'tn_hr_token'

function parseToken(token) {
  try {
    const decoded = jwtDecode(token)
    return {
      token,
      userId:   decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier']
                || decoded.sub,
      username: decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name']
                || decoded.name,
      role:     decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']
                || decoded.role,
      expiry:   new Date(decoded.exp * 1000),
    }
  } catch {
    return null
  }
}

export function AuthProvider({ children }) {
  const [auth, setAuth] = useState(() => {
    const stored = localStorage.getItem(TOKEN_KEY)
    if (!stored) return null
    const parsed = parseToken(stored)
    if (!parsed || parsed.expiry < new Date()) {
      localStorage.removeItem(TOKEN_KEY)
      return null
    }
    return parsed
  })

  const login = useCallback((token) => {
    const parsed = parseToken(token)
    if (!parsed) return
    localStorage.setItem(TOKEN_KEY, token)
    setAuth(parsed)
  }, [])

  const logout = useCallback(() => {
    localStorage.removeItem(TOKEN_KEY)
    setAuth(null)
  }, [])

  const isAuthenticated = !!auth
  const isAdmin  = auth?.role === 'Admin'
  const isHR     = auth?.role === 'HR'
  const isUser   = auth?.role === 'User'
  const canWrite = isAdmin || isHR

  return (
    <AuthContext.Provider value={{
      auth,
      login,
      logout,
      isAuthenticated,
      isAdmin,
      isHR,
      isUser,
      canWrite,
    }}>
      {children}
    </AuthContext.Provider>
  )
}

export function useAuth() {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth must be used within AuthProvider')
  return ctx
}
