import { useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate } from '@tanstack/react-router'
import { toast } from 'sonner'
import { useAuth } from '../../../../contexts/AuthContext'
import { Input } from '../../../../components/Input/Input'
import { Button } from '../../../../components/Button/Button'
import './LoginForm.css'

/**
 * Login form component
 */
export function LoginForm() {
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [isLoading, setIsLoading] = useState(false)
  const { login } = useAuth()
  const navigate = useNavigate()

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault()
    setError('')

    // Basic validation
    if (!username || !password) {
      setError('Please enter both username and password')
      return
    }

    if (password.length < 8) {
      setError('Password must be at least 8 characters')
      return
    }

    setIsLoading(true)

    try {
      await login({ username, password })
      toast.success('Welcome back!', {
        description: 'You have successfully signed in.',
      })
      // Navigate to home on success
      navigate({ to: '/' })
    } catch (err) {
      const errorMessage = 'Invalid username or password'
      setError(errorMessage)
      toast.error('Login failed', {
        description: errorMessage,
      })
      console.error('Login error:', err)
    } finally {
      setIsLoading(false)
    }
  }

  return (
    <form className="auth-form" onSubmit={handleSubmit}>
      <h2 className="auth-form-title">Sign In</h2>

      {error && (
        <div className="auth-error" role="alert">
          {error}
        </div>
      )}

      <Input
        label="Username"
        id="username"
        type="text"
        value={username}
        onChange={(e) => setUsername(e.target.value)}
        placeholder="Enter your username"
        autoComplete="username"
        disabled={isLoading}
        fullWidth
      />

      <Input
        label="Password"
        id="password"
        type="password"
        value={password}
        onChange={(e) => setPassword(e.target.value)}
        placeholder="Enter your password"
        autoComplete="current-password"
        disabled={isLoading}
        fullWidth
      />

      <Button type="submit" isLoading={isLoading} fullWidth>
        Sign In
      </Button>

      <p className="auth-footer">
        Don't have an account?{' '}
        <Link to="/register" className="auth-link">
          Register
        </Link>
      </p>
    </form>
  )
}
