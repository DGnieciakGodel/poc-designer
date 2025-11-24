import type { ReactNode } from 'react'
import './AuthLayout.css'

interface AuthLayoutProps {
  children: ReactNode
}

/**
 * Layout component for authentication pages (login, register)
 * Provides centered card layout with branding
 */
export function AuthLayout({ children }: AuthLayoutProps) {
  return (
    <div className="auth-layout">
      <div className="auth-card">
        <div className="auth-header">
          <h1 className="auth-logo">PoC Designer</h1>
          <p className="auth-tagline">Create stunning designs with ease</p>
        </div>
        {children}
      </div>
    </div>
  )
}
