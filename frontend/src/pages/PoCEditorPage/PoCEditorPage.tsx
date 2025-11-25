import { useState } from 'react'
import type { Data } from '@measured/puck'
import { EditorProvider } from '../../contexts/EditorContext'
import { EditorLayout } from './components/EditorLayout/EditorLayout'
import { EditorContent } from './components/EditorContent/EditorContent'
import './PoCEditorPage.css'

const DEFAULT_CONTENT: Data = {
  content: [],
  root: { props: { title: '' } },
}

interface PoCEditorPageProps {
  pocId?: number
  mode: 'create' | 'edit'
}

export function PoCEditorPage({ pocId, mode }: PoCEditorPageProps) {
  const [initialContent] = useState<Data>(DEFAULT_CONTENT)
  const [initialTitle] = useState('')
  const [initialDescription] = useState('')

  return (
    <EditorProvider
      initialContent={initialContent}
      initialTitle={initialTitle}
      initialDescription={initialDescription}
      autoSaveInterval={30000}
    >
      <EditorLayout exitPath="/pocs">
        <EditorContent pocId={pocId} mode={mode} />
      </EditorLayout>
    </EditorProvider>
  )
}
