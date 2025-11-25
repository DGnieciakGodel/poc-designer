import type { ReactNode } from 'react'
import { useNavigate } from '@tanstack/react-router'
import { useEditor } from '../../../../contexts/EditorContext'
import { Button } from '../../../../components/Button/Button'
import './EditorLayout.css'

interface EditorLayoutProps {
  children: ReactNode
  exitPath: string
}

export function EditorLayout({ children, exitPath }: EditorLayoutProps) {
  const navigate = useNavigate()
  const { isDirty, title } = useEditor()

  const handleExit = () => {
    if (isDirty) {
      const confirmed = window.confirm(
        'You have unsaved changes. Are you sure you want to leave?'
      )
      if (!confirmed) {
        return
      }
    }

    navigate({ to: exitPath })
  }

  return (
    <div className="editor-layout">
      <header className="editor-header">
        <div className="editor-header-left">
          <Button variant="ghost" onClick={handleExit}>
            ← Back
          </Button>
          <h1 className="editor-title">{title || 'Untitled PoC'}</h1>
        </div>
      </header>

      <div className="editor-content">{children}</div>
    </div>
  )
}
