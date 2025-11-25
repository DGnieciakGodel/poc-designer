import { createFileRoute } from '@tanstack/react-router'
import { ProtectedRoute } from '../components/ProtectedRoute/ProtectedRoute'
import { PoCEditorPage } from '../pages/PoCEditorPage/PoCEditorPage'

function NewPoCRoute() {
  return (
    <ProtectedRoute>
      <PoCEditorPage mode="create" />
    </ProtectedRoute>
  )
}

export const Route = createFileRoute('/pocs/new')({
  component: NewPoCRoute,
})
