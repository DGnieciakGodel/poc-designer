import axiosClient from './axiosClient'

/**
 * User response interface
 */
export interface User {
  id: number
  username: string
  email: string
  createdAt: string
}

/**
 * Authentication response from login/register
 */
export interface AuthResponse {
  token: string
  userId: number
  username: string
  expiresIn: number
}

/**
 * Register request payload
 */
export interface RegisterRequest {
  username: string
  email: string
  password: string
  confirmPassword: string
}

/**
 * Login request payload
 */
export interface LoginRequest {
  username: string
  password: string
}

/**
 * Service for authentication-related API calls
 */
export const authService = {
  /**
   * Register a new user
   */
  register: async (userData: RegisterRequest): Promise<User> => {
    const response = await axiosClient.post<User>('/api/auth/register', userData)
    return response.data
  },

  /**
   * Login user and receive JWT token
   */
  login: async (credentials: LoginRequest): Promise<AuthResponse> => {
    const response = await axiosClient.post<AuthResponse>('/api/auth/login', credentials)
    return response.data
  },

  /**
   * Get current authenticated user information
   */
  getCurrentUser: async (): Promise<User> => {
    const response = await axiosClient.get<User>('/api/auth/me')
    return response.data
  },

  /**
   * Logout (client-side token removal)
   */
  logout: (): void => {
    localStorage.removeItem('token')
  },
}
