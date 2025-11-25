import { createRootRoute, Outlet } from '@tanstack/react-router'
// import { TanStackRouterDevtools } from '@tanstack/react-router-devtools'
import { Toaster } from 'sonner'
import { AuthProvider } from '../contexts/AuthContext'
import { Sidebar } from '../components/Sidebar/Sidebar'
import { NotFoundPage } from '../pages/NotFoundPage/NotFoundPage'
import './root.css'

function RootLayout() {
  return (
    <AuthProvider>
      <div className="app-layout">
        <Sidebar />
        <main className="main-content">
          <Outlet />
        </main>
        <Toaster position="bottom-right" richColors closeButton />
        {/* <TanStackRouterDevtools /> */}
      </div>
    </AuthProvider>
  )
}

export const Route = createRootRoute({
  component: RootLayout,
  notFoundComponent: NotFoundPage,
})
