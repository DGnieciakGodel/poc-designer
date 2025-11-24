import { useNavigate } from '@tanstack/react-router'
import type { PoC } from '../../../../api/pocService'
import './PoCCard.css'

interface PoCCardProps {
  poc: PoC
  onEdit: (id: number) => void
  onDuplicate: (id: number) => void
  onDelete: (id: number) => void
}

export function PoCCard({ poc, onEdit, onDuplicate, onDelete }: PoCCardProps) {
  const navigate = useNavigate()

  const handleCardClick = () => {
    navigate({ to: `/pocs/${poc.id}/view` })
  }

  const handleEdit = (e: React.MouseEvent) => {
    e.stopPropagation()
    onEdit(poc.id)
  }

  const handleDuplicate = (e: React.MouseEvent) => {
    e.stopPropagation()
    onDuplicate(poc.id)
  }

  const handleDelete = (e: React.MouseEvent) => {
    e.stopPropagation()
    onDelete(poc.id)
  }

  const formatDate = (dateString: string) => {
    const date = new Date(dateString)
    return date.toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'short',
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

  return (
    <div className="poc-card" onClick={handleCardClick}>
      <div className="card-header">
        <h3 className="card-title">{poc.title}</h3>
        <div className="card-actions">
          <button
            className="action-btn"
            onClick={handleEdit}
            title="Edit"
            aria-label="Edit PoC"
          >
            ✏️
          </button>
          <button
            className="action-btn"
            onClick={handleDuplicate}
            title="Duplicate"
            aria-label="Duplicate PoC"
          >
            📋
          </button>
          <button
            className="action-btn delete"
            onClick={handleDelete}
            title="Delete"
            aria-label="Delete PoC"
          >
            🗑️
          </button>
        </div>
      </div>

      <p className={`card-description ${!poc.description ? 'empty' : ''}`}>
        {poc.description || 'No description provided'}
      </p>

      <div className="card-footer">
        <div className="card-date">
          <span className="date-label">Created</span>
          <span>
            {formatDate(poc.createdAt)} at {formatTime(poc.createdAt)}
          </span>
        </div>
        {poc.updatedAt !== poc.createdAt && (
          <div className="card-date">
            <span className="date-label">Updated</span>
            <span>
              {formatDate(poc.updatedAt)} at {formatTime(poc.updatedAt)}
            </span>
          </div>
        )}
      </div>
    </div>
  )
}
