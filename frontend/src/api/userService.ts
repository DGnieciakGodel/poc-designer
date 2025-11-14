import axiosClient from './axiosClient'

export interface User {
  id: number
  name: string
  email: string
}

export interface CreateUserRequest {
  name: string
  email: string
}

export interface GetUsersResponse {
  users: User[]
}

/**
 * Service for user-related API calls
 */
export const userService = {
  /**
   * Fetch all users
   */
  getUsers: async (): Promise<User[]> => {
    const response = await axiosClient.get<GetUsersResponse>('/api/users')
    return response.data.users
  },

  /**
   * Fetch a user by ID
   */
  getUserById: async (id: number): Promise<User> => {
    const response = await axiosClient.get<User>(`/api/users/${id}`)
    return response.data
  },

  /**
   * Create a new user
   */
  createUser: async (userData: CreateUserRequest): Promise<User> => {
    const response = await axiosClient.post<User>('/api/users', userData)
    return response.data
  },
}
