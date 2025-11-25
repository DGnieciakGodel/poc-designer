import { useState, useEffect } from 'react'
import { Link, useNavigate } from '@tanstack/react-router'
import { toast } from 'sonner'
import { pocService } from '../../api/pocService'
import type { PoCDetail } from '../../api/pocService'
import { Button } from '../../components/Button/Button'
import { Loading } from '../../components/Loading/Loading'
import { Modal } from '../../components/Modal/Modal'
import { PoCPreview } from './components/PoCPreview/PoCPreview'
import './PoCDetailPage.css'

interface PoCDetailPageProps {
  pocId: number
}

export function PoCDetailPage({ pocId }: PoCDetailPageProps) {
  const navigate = useNavigate()
  const [poc, setPoC] = useState<PoCDetail | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [deleteModalOpen, setDeleteModalOpen] = useState(false)

  const fetchPoC = async () => {
    setIsLoading(true)
    setError(null)

    try {
      const response = await pocService.getPoCById(pocId)
      setPoC(response)
    } catch (err: any) {
      const errorMessage =
        err.response?.data?.detail || 'Failed to load PoC. Please try again.'
      setError(errorMessage)
    } finally {
      setIsLoading(false)
    }
  }

  useEffect(() => {
    fetchPoC()
  }, [pocId])

  const handleEdit = () => {
    navigate({ to: `/pocs/${pocId}/edit` })
  }

  const handleDuplicate = async () => {
    const duplicateToast = toast.loading('Duplicating PoC...')
    try {
      const duplicated = await pocService.duplicatePoC(pocId)
      toast.success('PoC duplicated!', {
        id: duplicateToast,
        description: `"${duplicated.title}" has been created.`,
      })
      navigate({ to: `/pocs/${duplicated.id}/view` })
    } catch (err: any) {
      const errorMessage =
        err.response?.data?.detail || 'Failed to duplicate PoC. Please try again.'
      toast.error('Duplication failed', {
        id: duplicateToast,
        description: errorMessage,
      })
    }
  }

  const handleDeleteClick = () => {
    setDeleteModalOpen(true)
  }

  const handleDeleteConfirm = async () => {
    const deleteToast = toast.loading('Deleting PoC...')
    try {
      await pocService.deletePoC(pocId)
      toast.success('PoC deleted', {
        id: deleteToast,
        description: 'The PoC has been permanently removed.',
      })
      navigate({ to: '/pocs' })
    } catch (err: any) {
      const errorMessage =
        err.response?.data?.detail || 'Failed to delete PoC. Please try again.'
      toast.error('Deletion failed', {
        id: deleteToast,
        description: errorMessage,
      })
    } finally {
      setDeleteModalOpen(false)
    }
  }

  const formatDate = (dateString: string) => {
    const date = new Date(dateString)
    return date.toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    })
  }

  const formatTime = (dateString: string) => {
    const date = new Date(dateString)
    return date.toLocaleTimeString('en-US', {
      hour: '2-digit',
      minute: '2-digit',
    })
  }

  if (isLoading) {
    return (
      <div className="poc-detail-page">
        <Loading size="large" text="Loading PoC..." />
      </div>
    )
  }

  if (error) {
    return (
      <div className="poc-detail-page">
        <div className="error-state">
          <p>{error}</p>
          <Button onClick={fetchPoC}>Retry</Button>
        </div>
      </div>
    )
  }

  if (!poc) {
    return (
      <div className="poc-detail-page">
        <div className="error-state">
          <p>PoC not found.</p>
          <Link to="/pocs" className="retry-btn">
            Back to List
          </Link>
        </div>
      </div>
    )
  }

  return (
    <div className="poc-detail-page">
      <div className="detail-header">
        <Link to="/pocs" className="back-link">
          ← Back to PoCs
        </Link>

        <div className="detail-title-section">
          <h1 className="detail-title">{poc.title}</h1>
          <div className="detail-actions">
            <Button variant="primary" onClick={handleEdit}>
              ✏️ Edit
            </Button>
            <Button variant="secondary" onClick={handleDuplicate}>
              📋 Duplicate
            </Button>
            <Button variant="danger" onClick={handleDeleteClick}>
              🗑️ Delete
            </Button>
          </div>
        </div>

        <p className={`detail-description ${!poc.description ? 'empty' : ''}`}>
          {poc.description || 'No description provided'}
        </p>

        <div className="detail-metadata">
          <div className="metadata-item">
            <span className="metadata-label">Created</span>
            <span>
              {formatDate(poc.createdAt)} at {formatTime(poc.createdAt)}
            </span>
          </div>
          {poc.updatedAt !== poc.createdAt && (
            <div className="metadata-item">
              <span className="metadata-label">Last Updated</span>
              <span>
                {formatDate(poc.updatedAt)} at {formatTime(poc.updatedAt)}
              </span>
            </div>
          )}
        </div>
      </div>

      <div className="preview-section">
        <PoCPreview content={poc.content} />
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
