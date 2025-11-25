import axios from 'axios'
import type { AxiosInstance } from 'axios'

/**
 * Creates and configures the axios client instance with the backend API base URL
 * from environment variables.
 */
const axiosClient: AxiosInstance = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
})

/**
 * Request interceptor to attach JWT token to all requests
 */
axiosClient.interceptors.request.use(
  config => {
    const token = localStorage.getItem('token')
    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    }
    return config
  },
  error => {
    return Promise.reject(error)
  }
)

/**
 * Response interceptor to handle common error scenarios
 */
axiosClient.interceptors.response.use(
  response => response,
  error => {
    // Only redirect on 401 if we're not already on the login page
    // and if the user has a token (i.e., they were authenticated but token expired)
    if (error.response?.status === 401 && 
        localStorage.getItem('token') && 
        !window.location.pathname.includes('/login')) {
      // Unauthorized - clear token and redirect to login
      localStorage.removeItem('token')
      window.location.href = '/login'
    }
    return Promise.reject(error)
  }
)

export default axiosClient
