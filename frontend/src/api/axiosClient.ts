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
 * Response interceptor to handle common error scenarios
 */
axiosClient.interceptors.response.use(
  response => response,
  error => {
    if (error.response?.status === 401) {
      // Handle unauthorized - could redirect to login
      console.error('Unauthorized access')
    }
    return Promise.reject(error)
  }
)

export default axiosClient
