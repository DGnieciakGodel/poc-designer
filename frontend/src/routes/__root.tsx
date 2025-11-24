import { createRootRoute, Outlet } from '@tanstack/react-router'
import { TanStackRouterDevtools } from '@tanstack/react-router-devtools'
import { AuthProvider } from '../contexts/AuthContext'
import { Sidebar } from '../components/Sidebar/Sidebar'
import './root.css'

function RootLayout() {
  return (
    <AuthProvider>
      <div className="app-layout">
        <Sidebar />
        <main className="main-content">
          <Outlet />
        </main>
        <TanStackRouterDevtools />
      </div>
    </AuthProvider>
  )
}

export const Route = createRootRoute({
  component: RootLayout,
})
