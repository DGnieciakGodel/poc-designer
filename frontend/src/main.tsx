import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './index.css'
import { UsersPage } from './pages/UsersPage'

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <div className="centered-root">
      <UsersPage />
    </div>
  </StrictMode>,
)
