import { createContext, useContext, useState, useEffect } from 'react'
import type { ReactNode } from 'react'
import { authService, type User, type LoginRequest, type RegisterRequest } from '../api/authService'

/**
 * Authentication context state
 */
interface AuthContextType {
  user: User | null
  token: string | null
  isAuthenticated: boolean
  isLoading: boolean
  login: (credentials: LoginRequest) => Promise<void>
  register: (userData: RegisterRequest) => Promise<void>
  logout: () => void
  getCurrentUser: () => Promise<void>
}

const AuthContext = createContext<AuthContextType | undefined>(undefined)

/**
 * Authentication provider props
 */
interface AuthProviderProps {
  children: ReactNode
}

/**
 * Authentication provider component
 * Manages authentication state and provides auth methods to the application
 */
export function AuthProvider({ children }: AuthProviderProps) {
  const [user, setUser] = useState<User | null>(null)
  const [token, setToken] = useState<string | null>(localStorage.getItem('token'))
  const [isLoading, setIsLoading] = useState(true)

  /**
   * Fetch current user on mount if token exists
   */
  useEffect(() => {
    const initAuth = async () => {
      if (token) {
        try {
          const currentUser = await authService.getCurrentUser()
          setUser(currentUser)
        } catch (error) {
          // Token is invalid, clear it
          console.error('Failed to fetch current user:', error)
          localStorage.removeItem('token')
          setToken(null)
        }
      }
      setIsLoading(false)
    }

    initAuth()
  }, [token])

  /**
   * Login user with credentials
   */
  const login = async (credentials: LoginRequest) => {
    const authResponse = await authService.login(credentials)
    localStorage.setItem('token', authResponse.token)
    setToken(authResponse.token)
    
    // Fetch user data after login
    const currentUser = await authService.getCurrentUser()
    setUser(currentUser)
  }

  /**
   * Register new user and auto-login
   */
  const register = async (userData: RegisterRequest) => {
    await authService.register(userData)
    
    // Auto-login after successful registration
    await login({
      username: userData.username,
      password: userData.password,
    })
  }

  /**
   * Logout current user
   */
  const logout = () => {
    authService.logout()
    setToken(null)
    setUser(null)
  }

  /**
   * Refresh current user data
   */
  const getCurrentUser = async () => {
    const currentUser = await authService.getCurrentUser()
    setUser(currentUser)
  }

  const value: AuthContextType = {
    user,
    token,
    isAuthenticated: !!user,
    isLoading,
    login,
    register,
    logout,
    getCurrentUser,
  }

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

/**
 * Hook to access authentication context
 * Throws error if used outside AuthProvider
 */
export function useAuth() {
  const context = useContext(AuthContext)
  if (context === undefined) {
    throw new Error('useAuth must be used within an AuthProvider')
  }
  return context
}
