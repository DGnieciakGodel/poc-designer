import { createFileRoute } from '@tanstack/react-router'
import { ProtectedRoute } from '../components/ProtectedRoute/ProtectedRoute'
import { AboutPage } from '../pages/AboutPage/AboutPage'

function ProtectedAboutPage() {
  return (
    <ProtectedRoute>
      <AboutPage />
    </ProtectedRoute>
  )
}

export const Route = createFileRoute('/about')({
  component: ProtectedAboutPage,
})
