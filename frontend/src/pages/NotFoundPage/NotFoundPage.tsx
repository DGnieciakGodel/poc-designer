import { useNavigate } from '@tanstack/react-router'
import { Button } from '../../components'
import './NotFoundPage.css'

export function NotFoundPage() {
  const navigate = useNavigate()

  const handleGoHome = () => {
    navigate({ to: '/' })
  }

  const handleGoBack = () => {
    window.history.back()
  }

  return (
    <div className="not-found-page">
      <div className="not-found-content">
        <h1 className="not-found-title">404</h1>
        <h2 className="not-found-subtitle">Page Not Found</h2>
        <p className="not-found-message">
          The page you're looking for doesn't exist or has been moved.
        </p>
        <div className="not-found-actions">
          <Button onClick={handleGoHome} variant="primary">
            Go to Home
          </Button>
          <Button onClick={handleGoBack} variant="secondary">
            Go Back
          </Button>
        </div>
      </div>
    </div>
  )
}
