import { createFileRoute } from '@tanstack/react-router'
import { ProtectedRoute } from '../components/ProtectedRoute/ProtectedRoute'
import { PoCsListPage } from '../pages/PoCsListPage/PoCsListPage'

function PoCsRoute() {
  return (
    <ProtectedRoute>
      <PoCsListPage />
    </ProtectedRoute>
  )
}

export const Route = createFileRoute('/pocs/')({
  component: PoCsRoute,
})
