import { createFileRoute } from '@tanstack/react-router'
import { ProtectedRoute } from '../components/ProtectedRoute/ProtectedRoute'
import { PoCEditorPage } from '../pages/PoCEditorPage/PoCEditorPage'

function EditPoCRoute() {
  const { pocId } = Route.useParams()

  return (
    <ProtectedRoute>
      <PoCEditorPage mode="edit" pocId={Number(pocId)} />
    </ProtectedRoute>
  )
}

export const Route = createFileRoute('/pocs/$pocId/edit')({
  component: EditPoCRoute,
})
