import { createFileRoute, Navigate } from '@tanstack/react-router'
import { useAuth } from '../contexts/AuthContext'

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

  // Phase 3: Implement PoCEditorPage
  return (
    <div style={{ padding: '2rem', textAlign: 'center' }}>
      <h1>PoC Editor (Coming in Phase 3)</h1>
      <p>This page will allow you to create new PoCs using the Puck visual editor.</p>
    </div>
  )
}
