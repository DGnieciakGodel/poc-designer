import { Link, useLocation, useNavigate } from '@tanstack/react-router'
import { toast } from 'sonner'
import { useAuth } from '../../contexts/AuthContext'
import { Button } from '../Button/Button'
import './Sidebar.css'

export function Sidebar() {
  const location = useLocation()
  const navigate = useNavigate()
  const { user, isAuthenticated, logout } = useAuth()

  const isActive = (path: string) => location.pathname === path

  // Hide sidebar on auth pages
  if (location.pathname === '/login' || location.pathname === '/register') {
    return null
  }

  return (
    <aside className="sidebar">
      <div className="sidebar-header">
        <h1 className="sidebar-title">PoC Designer</h1>
      </div>

      <nav className="sidebar-nav">
        <ul className="nav-list">
          {isAuthenticated && (
            <>
              <li className="nav-item">
                <Link
                  to="/"
                  className={isActive('/') ? 'nav-link active' : 'nav-link'}
                >
                  <span className="nav-icon">🏠</span>
                  <span className="nav-label">Home</span>
                </Link>
              </li>
              <li className="nav-item">
                <Link
                  to="/pocs"
                  className={location.pathname.startsWith('/pocs') ? 'nav-link active' : 'nav-link'}
                >
                  <span className="nav-icon">📁</span>
                  <span className="nav-label">My PoCs</span>
                </Link>
              </li>
            </>
          )}
          {!isAuthenticated && (
            <>
              <li className="nav-item">
                <Link
                  to="/login"
                  className={isActive('/login') ? 'nav-link active' : 'nav-link'}
                >
                  <span className="nav-icon">🔐</span>
                  <span className="nav-label">Login</span>
                </Link>
              </li>
              <li className="nav-item">
                <Link
                  to="/register"
                  className={isActive('/register') ? 'nav-link active' : 'nav-link'}
                >
                  <span className="nav-icon">📝</span>
                  <span className="nav-label">Register</span>
                </Link>
              </li>
            </>
          )}
        </ul>
      </nav>

      {isAuthenticated && user && (
        <div className="sidebar-footer">
          <div className="user-info">
            <span className="user-icon">👤</span>
            <span className="user-name">{user.username}</span>
          </div>
          <Button 
            variant="secondary" 
            fullWidth 
            onClick={() => {
              logout()
              toast.info('Logged out', {
                description: 'You have been signed out successfully.',
              })
              navigate({ to: '/login' })
            }}
          >
            Logout
          </Button>
        </div>
      )}

      {!isAuthenticated && (
        <div className="sidebar-footer">
          <p className="sidebar-version">v1.0.0</p>
        </div>
      )}
    </aside>
  )
}
