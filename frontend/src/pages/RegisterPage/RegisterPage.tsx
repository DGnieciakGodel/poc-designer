import { Navigate } from '@tanstack/react-router'
import { useAuth } from '../../contexts/AuthContext'
import { AuthLayout } from '../../components/AuthLayout/AuthLayout'
import { RegisterForm } from './components/RegisterForm/RegisterForm'

export function RegisterPage() {
  const { isAuthenticated, isLoading } = useAuth()

  if (isLoading) {
    return (
      <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', height: '100vh' }}>
        <p>Loading...</p>
      </div>
    )
  }

  if (isAuthenticated) {
    return <Navigate to="/" />
  }

  return (
    <AuthLayout>
      <RegisterForm />
    </AuthLayout>
  )
}
