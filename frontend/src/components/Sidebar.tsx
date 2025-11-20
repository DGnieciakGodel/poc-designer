import { Link, useLocation } from '@tanstack/react-router'
import './Sidebar.css'

export function Sidebar() {
  const location = useLocation()

  const isActive = (path: string) => location.pathname === path

  return (
    <aside className="sidebar">
      <div className="sidebar-header">
        <h1 className="sidebar-title">AttendanceReport</h1>
      </div>

      <nav className="sidebar-nav">
        <ul className="nav-list">
          <li className="nav-item">
            <Link
              to="/"
              className={isActive('/') ? 'nav-link active' : 'nav-link'}
            >
              <span className="nav-icon">👥</span>
              <span className="nav-label">Users</span>
            </Link>
          </li>
          <li className="nav-item">
            <Link
              to="/about"
              className={isActive('/about') ? 'nav-link active' : 'nav-link'}
            >
              <span className="nav-icon">ℹ️</span>
              <span className="nav-label">About</span>
            </Link>
          </li>
        </ul>
      </nav>

      <div className="sidebar-footer">
        <p className="sidebar-version">v1.0.0</p>
      </div>
    </aside>
  )
}
