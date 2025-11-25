import { createFileRoute, Navigate } from '@tanstack/react-router'
import { useAuth } from '../contexts/AuthContext'
import { PoCEditorPage } from '../pages/PoCEditorPage/PoCEditorPage'

export const Route = createFileRoute('/pocs/new')({
  component: NewPoCRoute,
})

function NewPoCRoute() {
  const { isAuthenticated, isLoading } = useAuth()

  if (isLoading) {
    return (
      <div style={{ padding: '2rem', textAlign: 'center' }}>
        <p>Loading...</p>
      </div>
    )
  }

  if (!isAuthenticated) {
    return <Navigate to="/login" />
  }

  return <PoCEditorPage mode="create" />
}
