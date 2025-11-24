import { useState, useEffect } from 'react'
import { Link, useNavigate } from '@tanstack/react-router'
import { pocService } from '../../api/pocService'
import type { PoC } from '../../api/pocService'
import { SearchBar } from './components/SearchBar/SearchBar'
import { PocsGrid } from './components/PocsGrid/PocsGrid'
import { EmptyState } from './components/EmptyState/EmptyState'
import { Pagination } from './components/Pagination/Pagination'
import './PoCsListPage.css'

export function PoCsListPage() {
  const navigate = useNavigate()
  const [pocs, setPocs] = useState<PoC[]>([])
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [currentPage, setCurrentPage] = useState(1)
  const [totalPages, setTotalPages] = useState(0)
  const [totalCount, setTotalCount] = useState(0)
  const [searchTerm, setSearchTerm] = useState('')
  const pageSize = 12

  const fetchPoCs = async (page: number, search?: string) => {
    setIsLoading(true)
    setError(null)

    try {
      let response
      if (search) {
        response = await pocService.searchPoCs(search, page, pageSize)
        setPocs(response.poCs)
        setTotalPages(response.totalPages)
        setTotalCount(response.totalCount)
      } else {
        response = await pocService.listUserPoCs(page, pageSize)
        setPocs(response.poCs)
        setTotalPages(response.totalPages)
        setTotalCount(response.totalCount)
      }
    } catch (err: any) {
      const errorMessage =
        err.response?.data?.detail || 'Failed to load PoCs. Please try again.'
      setError(errorMessage)
    } finally {
      setIsLoading(false)
    }
  }

  useEffect(() => {
    fetchPoCs(currentPage, searchTerm)
  }, [currentPage, searchTerm])

  const handleSearch = (query: string) => {
    setSearchTerm(query)
    setCurrentPage(1) // Reset to first page on new search
  }

  const handlePageChange = (page: number) => {
    setCurrentPage(page)
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  const handleEdit = (id: number) => {
    navigate({ to: `/pocs/${id}/edit` })
  }

  const handleDuplicate = async (id: number) => {
    try {
      await pocService.duplicatePoC(id)
      // Refresh the list
      fetchPoCs(currentPage, searchTerm)
    } catch (err: any) {
      const errorMessage =
        err.response?.data?.detail || 'Failed to duplicate PoC. Please try again.'
      alert(errorMessage)
    }
  }

  const handleDelete = async (id: number) => {
    const confirmed = window.confirm(
      'Are you sure you want to delete this PoC? This action cannot be undone.'
    )

    if (!confirmed) {
      return
    }

    try {
      await pocService.deletePoC(id)
      // If we're on a page that will be empty after deletion, go to previous page
      if (pocs.length === 1 && currentPage > 1) {
        setCurrentPage(currentPage - 1)
      } else {
        fetchPoCs(currentPage, searchTerm)
      }
    } catch (err: any) {
      const errorMessage =
        err.response?.data?.detail || 'Failed to delete PoC. Please try again.'
      alert(errorMessage)
    }
  }

  return (
    <div className="pocs-list-page">
      <div className="page-header">
        <h1 className="page-title">My PoCs</h1>
        <Link to="/pocs/new" className="create-btn">
          ✨ Create New PoC
        </Link>
      </div>

      <SearchBar onSearch={handleSearch} initialValue={searchTerm} />

      <div className="content-section">
        {isLoading && (
          <div className="loading-state">
            <div className="spinner"></div>
            <p>Loading PoCs...</p>
          </div>
        )}

        {error && (
          <div className="error-state">
            <p>{error}</p>
            <button
              className="retry-btn"
              onClick={() => fetchPoCs(currentPage, searchTerm)}
            >
              Retry
            </button>
          </div>
        )}

        {!isLoading && !error && pocs.length === 0 && (
          <EmptyState isSearchResult={!!searchTerm} searchTerm={searchTerm} />
        )}

        {!isLoading && !error && pocs.length > 0 && (
          <>
            <PocsGrid
              pocs={pocs}
              onEdit={handleEdit}
              onDuplicate={handleDuplicate}
              onDelete={handleDelete}
            />
            <Pagination
              currentPage={currentPage}
              totalPages={totalPages}
              totalCount={totalCount}
              pageSize={pageSize}
              onPageChange={handlePageChange}
            />
          </>
        )}
      </div>
    </div>
  )
}
