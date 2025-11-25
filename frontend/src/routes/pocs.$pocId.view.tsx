import { createFileRoute } from '@tanstack/react-router'
import { ProtectedRoute } from '../components/ProtectedRoute/ProtectedRoute'
import { PoCDetailPage } from '../pages/PoCDetailPage/PoCDetailPage'

function PoCDetailRoute() {
  const { pocId } = Route.useParams()

  return (
    <ProtectedRoute>
      <PoCDetailPage pocId={Number(pocId)} />
    </ProtectedRoute>
  )
}

export const Route = createFileRoute('/pocs/$pocId/view')({
  component: PoCDetailRoute,
})
