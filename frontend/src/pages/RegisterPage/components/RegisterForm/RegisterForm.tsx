import { useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate } from '@tanstack/react-router'
import { toast } from 'sonner'
import { useAuth } from '../../../../contexts/AuthContext'
import { Input } from '../../../../components/Input/Input'
import { Button } from '../../../../components/Button/Button'
import '../../../LoginPage/components/LoginForm/LoginForm.css'

/**
 * Register form component
 */
export function RegisterForm() {
  const [username, setUsername] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')
  const [errors, setErrors] = useState<Record<string, string>>({})
  const [isLoading, setIsLoading] = useState(false)
  const { register } = useAuth()
  const navigate = useNavigate()

  const validateForm = (): boolean => {
    const newErrors: Record<string, string> = {}

    // Username validation
    if (!username) {
      newErrors.username = 'Username is required'
    } else if (username.length < 3 || username.length > 50) {
      newErrors.username = 'Username must be between 3 and 50 characters'
    } else if (!/^[a-zA-Z0-9_]+$/.test(username)) {
      newErrors.username = 'Username can only contain letters, numbers, and underscores'
    }

    // Email validation
    if (!email) {
      newErrors.email = 'Email is required'
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
      newErrors.email = 'Please enter a valid email address'
    }

    // Password validation
    if (!password) {
      newErrors.password = 'Password is required'
    } else if (password.length < 8) {
      newErrors.password = 'Password must be at least 8 characters'
    } else if (!/(?=.*[a-z])(?=.*[A-Z])(?=.*\d)/.test(password)) {
      newErrors.password = 'Password must contain uppercase, lowercase, and numbers'
    }

    // Confirm password validation
    if (!confirmPassword) {
      newErrors.confirmPassword = 'Please confirm your password'
    } else if (password !== confirmPassword) {
      newErrors.confirmPassword = 'Passwords do not match'
    }

    setErrors(newErrors)
    return Object.keys(newErrors).length === 0
  }

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault()
    setErrors({})

    if (!validateForm()) {
      return
    }

    setIsLoading(true)

    try {
      await register({ username, email, password, confirmPassword })
      toast.success('Account created!', {
        description: 'Welcome to PoC Designer. You are now signed in.',
      })
      // Navigate to home on success (auto-login happens in register)
      navigate({ to: '/' })
    } catch (err: any) {
      // Handle server errors
      const errorDetail = err.response?.data?.detail || 'Registration failed. Please try again.'
      const serverErrors = err.response?.data?.errors

      if (serverErrors) {
        // Map server validation errors
        const mappedErrors: Record<string, string> = {}
        Object.keys(serverErrors).forEach((key) => {
          const lowerKey = key.toLowerCase()
          mappedErrors[lowerKey] = serverErrors[key][0]
        })
        setErrors(mappedErrors)
        toast.error('Registration failed', {
          description: 'Please check the form for errors.',
        })
      } else {
        setErrors({ general: errorDetail })
        toast.error('Registration failed', {
          description: errorDetail,
        })
      }
      console.error('Registration error:', err)
    } finally {
      setIsLoading(false)
    }
  }

  return (
    <form className="auth-form" onSubmit={handleSubmit}>
      <h2 className="auth-form-title">Create Account</h2>

      {errors.general && (
        <div className="auth-error" role="alert">
          {errors.general}
        </div>
      )}

      <Input
        label="Username"
        id="username"
        type="text"
        value={username}
        onChange={(e) => setUsername(e.target.value)}
        placeholder="Choose a username"
        autoComplete="username"
        disabled={isLoading}
        error={errors.username}
        fullWidth
      />

      <Input
        label="Email"
        id="email"
        type="email"
        value={email}
        onChange={(e) => setEmail(e.target.value)}
        placeholder="Enter your email"
        autoComplete="email"
        disabled={isLoading}
        error={errors.email}
        fullWidth
      />

      <Input
        label="Password"
        id="password"
        type="password"
        value={password}
        onChange={(e) => setPassword(e.target.value)}
        placeholder="Create a password"
        autoComplete="new-password"
        disabled={isLoading}
        error={errors.password}
        fullWidth
      />

      <Input
        label="Confirm Password"
        id="confirmPassword"
        type="password"
        value={confirmPassword}
        onChange={(e) => setConfirmPassword(e.target.value)}
        placeholder="Confirm your password"
        autoComplete="new-password"
        disabled={isLoading}
        error={errors.confirmPassword}
        fullWidth
      />

      <Button type="submit" isLoading={isLoading} fullWidth>
        Create Account
      </Button>

      <p className="auth-footer">
        Already have an account?{' '}
        <Link to="/login" className="auth-link">
          Sign In
        </Link>
      </p>
    </form>
  )
}
