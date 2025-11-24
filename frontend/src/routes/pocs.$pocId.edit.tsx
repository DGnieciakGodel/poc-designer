import { createFileRoute, Navigate } from '@tanstack/react-router'
import { useAuth } from '../contexts/AuthContext'

export const Route = createFileRoute('/pocs/$pocId/edit')({
  component: EditPoCRoute,
})

function EditPoCRoute() {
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

  // Phase 3: Implement PoCEditorPage with pocId
  return (
    <div style={{ padding: '2rem', textAlign: 'center' }}>
      <h1>Edit PoC {pocId} (Coming in Phase 3)</h1>
      <p>This page will allow you to edit existing PoCs using the Puck visual editor.</p>
    </div>
  )
}
