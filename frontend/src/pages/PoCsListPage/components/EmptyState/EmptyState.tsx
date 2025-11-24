import { Link } from '@tanstack/react-router'
import './EmptyState.css'

interface EmptyStateProps {
  isSearchResult?: boolean
  searchTerm?: string
}

export function EmptyState({ isSearchResult = false, searchTerm = '' }: EmptyStateProps) {
  if (isSearchResult) {
    return (
      <div className="empty-state">
        <div className="empty-icon">🔍</div>
        <h2 className="empty-title">No results found</h2>
        <p className="empty-description">
          No PoCs match your search for "{searchTerm}". Try a different search term.
        </p>
      </div>
    )
  }

  return (
    <div className="empty-state">
      <div className="empty-icon">📄</div>
      <h2 className="empty-title">No PoCs yet</h2>
      <p className="empty-description">
        Get started by creating your first Proof of Concept design.
      </p>
      <Link to="/pocs/new" className="empty-action">
        ✨ Create Your First PoC
      </Link>
    </div>
  )
}
