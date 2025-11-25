import { useState, useEffect } from 'react'
import { Link, useNavigate } from '@tanstack/react-router'
import { toast } from 'sonner'
import { pocService } from '../../api/pocService'
import type { PoC } from '../../api/pocService'
import { Button } from '../../components/Button/Button'
import { Loading } from '../../components/Loading/Loading'
import { Modal } from '../../components/Modal/Modal'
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
  const [deleteModalOpen, setDeleteModalOpen] = useState(false)
  const [pocToDelete, setPocToDelete] = useState<number | null>(null)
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
    const duplicateToast = toast.loading('Duplicating PoC...')
    try {
      const duplicated = await pocService.duplicatePoC(id)
      toast.success('PoC duplicated!', {
        id: duplicateToast,
        description: `"${duplicated.title}" has been created.`,
      })
      // Refresh the list
      fetchPoCs(currentPage, searchTerm)
    } catch (err: any) {
      const errorMessage =
        err.response?.data?.detail || 'Failed to duplicate PoC. Please try again.'
      toast.error('Duplication failed', {
        id: duplicateToast,
        description: errorMessage,
      })
    }
  }

  const handleDeleteClick = (id: number) => {
    setPocToDelete(id)
    setDeleteModalOpen(true)
  }

  const handleDeleteConfirm = async () => {
    if (!pocToDelete) return

    const deleteToast = toast.loading('Deleting PoC...')
    try {
      await pocService.deletePoC(pocToDelete)
      toast.success('PoC deleted', {
        id: deleteToast,
        description: 'The PoC has been permanently removed.',
      })
      // If we're on a page that will be empty after deletion, go to previous page
      if (pocs.length === 1 && currentPage > 1) {
        setCurrentPage(currentPage - 1)
      } else {
        fetchPoCs(currentPage, searchTerm)
      }
    } catch (err: any) {
      const errorMessage =
        err.response?.data?.detail || 'Failed to delete PoC. Please try again.'
      toast.error('Deletion failed', {
        id: deleteToast,
        description: errorMessage,
      })
    } finally {
      setDeleteModalOpen(false)
      setPocToDelete(null)
    }
  }

  return (
    <div className="pocs-list-page">
      <div className="page-header">
        <h1 className="page-title">My PoCs</h1>
        <Link to="/pocs/new">
          <Button variant="primary">
            ✨ Create New PoC
          </Button>
        </Link>
      </div>

      <SearchBar onSearch={handleSearch} initialValue={searchTerm} />

      <div className="content-section">
        {isLoading && <Loading size="large" text="Loading PoCs..." />}

        {error && (
          <div className="error-state">
            <p>{error}</p>
            <Button onClick={() => fetchPoCs(currentPage, searchTerm)}>
              Retry
            </Button>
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
              onDelete={handleDeleteClick}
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

      <Modal
        isOpen={deleteModalOpen}
        onClose={() => setDeleteModalOpen(false)}
        title="Delete PoC"
        size="small"
      >
        <div style={{ marginBottom: '1.5rem' }}>
          <p>Are you sure you want to delete this PoC? This action cannot be undone.</p>
        </div>
        <div style={{ display: 'flex', gap: '0.75rem', justifyContent: 'flex-end' }}>
          <Button variant="secondary" onClick={() => setDeleteModalOpen(false)}>
            Cancel
          </Button>
          <Button variant="danger" onClick={handleDeleteConfirm}>
            Delete
          </Button>
        </div>
      </Modal>
    </div>
  )
}
