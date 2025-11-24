import { createFileRoute } from '@tanstack/react-router'
import { ProtectedRoute } from '../components/ProtectedRoute/ProtectedRoute'

function IndexPage() {
  return (
    <ProtectedRoute>
      <div style={{ padding: '2rem' }}>
        <h1>Welcome to PoC Designer</h1>
        <p>This is the home page. PoC management features will be implemented in Phase 2.</p>
      </div>
    </ProtectedRoute>
  )
}

export const Route = createFileRoute('/')({ 
  component: IndexPage,
})