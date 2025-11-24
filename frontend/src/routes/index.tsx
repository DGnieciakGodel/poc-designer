import { createFileRoute } from '@tanstack/react-router'
import { ProtectedRoute } from '../components/ProtectedRoute/ProtectedRoute'
import { HomePage } from '../pages/HomePage/HomePage'

function ProtectedHomePage() {
  return (
    <ProtectedRoute>
      <HomePage />
    </ProtectedRoute>
  )
}

export const Route = createFileRoute('/')({ 
  component: ProtectedHomePage,
})