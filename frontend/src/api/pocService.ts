import axiosClient from './axiosClient'

// PoC Interfaces
export interface PoC {
  id: number
  title: string
  description: string | null
  createdAt: string
  updatedAt: string
}

export interface PoCDetail extends PoC {
  content: string // JSON serialized Puck design
}

export interface PoCsListResponse {
  poCs: PoC[]
  totalCount: number
  pageNumber: number
  pageSize: number
  totalPages: number
}

export interface SearchPoCsResponse extends PoCsListResponse {
  searchTerm: string
}

export interface CreatePoCRequest {
  title: string
  description?: string
  content: string
}

export interface UpdatePoCRequest {
  title: string
  description?: string
  content: string
}

export interface CreatePoCResponse {
  id: number
  title: string
  description: string | null
  createdAt: string
}

export interface UpdatePoCResponse {
  id: number
  title: string
  description: string | null
  updatedAt: string
}

export interface DuplicatePoCRequest {
  newTitle?: string
}

export interface DuplicatePoCResponse {
  id: number
  title: string
  description: string | null
  createdAt: string
}

// PoC Service
export const pocService = {
  /**
   * List all PoCs owned by the authenticated user
   * @param pageNumber - Page number (1-based)
   * @param pageSize - Items per page (1-50)
   */
  listUserPoCs: async (
    pageNumber: number = 1,
    pageSize: number = 10
  ): Promise<PoCsListResponse> => {
    const response = await axiosClient.get<PoCsListResponse>('/api/pocs', {
      params: { pageNumber, pageSize },
    })
    return response.data
  },

  /**
   * Get a specific PoC by ID with full content
   * @param id - PoC ID
   */
  getPoCById: async (id: number): Promise<PoCDetail> => {
    const response = await axiosClient.get<PoCDetail>(`/api/pocs/${id}`)
    return response.data
  },

  /**
   * Create a new PoC
   * @param data - PoC creation data
   */
  createPoC: async (data: CreatePoCRequest): Promise<CreatePoCResponse> => {
    const response = await axiosClient.post<CreatePoCResponse>('/api/pocs', data)
    return response.data
  },

  /**
   * Update an existing PoC
   * @param id - PoC ID
   * @param data - Updated PoC data
   */
  updatePoC: async (
    id: number,
    data: UpdatePoCRequest
  ): Promise<UpdatePoCResponse> => {
    const response = await axiosClient.put<UpdatePoCResponse>(
      `/api/pocs/${id}`,
      data
    )
    return response.data
  },

  /**
   * Delete a PoC permanently
   * @param id - PoC ID
   */
  deletePoC: async (id: number): Promise<void> => {
    await axiosClient.delete(`/api/pocs/${id}`)
  },

  /**
   * Search PoCs by title and description
   * @param searchTerm - Search query (1-100 characters)
   * @param pageNumber - Page number (1-based)
   * @param pageSize - Items per page (1-50)
   */
  searchPoCs: async (
    searchTerm: string,
    pageNumber: number = 1,
    pageSize: number = 10
  ): Promise<SearchPoCsResponse> => {
    const response = await axiosClient.get<SearchPoCsResponse>(
      '/api/pocs/search',
      {
        params: { q: searchTerm, pageNumber, pageSize },
      }
    )
    return response.data
  },

  /**
   * Duplicate an existing PoC
   * @param id - Source PoC ID
   * @param newTitle - Optional custom title for the duplicate
   */
  duplicatePoC: async (
    id: number,
    newTitle?: string
  ): Promise<DuplicatePoCResponse> => {
    const response = await axiosClient.post<DuplicatePoCResponse>(
      `/api/pocs/${id}/duplicate`,
      newTitle ? { newTitle } : {}
    )
    return response.data
  },
}
