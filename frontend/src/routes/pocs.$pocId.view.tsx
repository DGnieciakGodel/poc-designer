import { createFileRoute, Navigate } from '@tanstack/react-router'
import { useAuth } from '../contexts/AuthContext'
import { PoCDetailPage } from '../pages/PoCDetailPage/PoCDetailPage'

export const Route = createFileRoute('/pocs/$pocId/view')({
  component: PoCDetailRoute,
})

function PoCDetailRoute() {
  const { isAuthenticated, isLoading } = useAuth()
  const { pocId } = Route.useParams()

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

  return <PoCDetailPage pocId={Number(pocId)} />
}
