import { createFileRoute, Navigate } from '@tanstack/react-router'
import { useAuth } from '../contexts/AuthContext'
import { PoCsListPage } from '../pages/PoCsListPage/PoCsListPage'

export const Route = createFileRoute('/pocs/')({
  component: PoCsRoute,
})

function PoCsRoute() {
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

  return <PoCsListPage />
}
