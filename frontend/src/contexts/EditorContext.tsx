import { createContext, useContext, useState, useCallback, useEffect, useRef } from 'react'
import type { ReactNode } from 'react'
import type { Data } from '@measured/puck'
import { toast } from 'sonner'

type SaveStatus = 'unsaved' | 'saving' | 'saved' | 'error'

interface EditorContextType {
  content: Data
  title: string
  description: string
  saveStatus: SaveStatus
  isDirty: boolean
  setContent: (content: Data) => void
  setTitle: (title: string) => void
  setDescription: (description: string) => void
  loadData: (content: Data, title: string, description: string) => void
  save: () => Promise<void>
  setSaveHandler: (handler: (() => Promise<void>) | null) => void
  markClean: () => void
  resetEditor: () => void
}

const EditorContext = createContext<EditorContextType | null>(null)

interface EditorProviderProps {
  children: ReactNode
  initialContent?: Data
  initialTitle?: string
  initialDescription?: string
  autoSaveInterval?: number
}

const DEFAULT_CONTENT: Data = {
  content: [],
  root: { props: { title: '' } },
}

export function EditorProvider({
  children,
  initialContent = DEFAULT_CONTENT,
  initialTitle = '',
  initialDescription = '',
  autoSaveInterval = 30000, // 30 seconds
}: EditorProviderProps) {
  const [content, setContentState] = useState<Data>(initialContent)
  const [title, setTitleState] = useState(initialTitle)
  const [description, setDescriptionState] = useState(initialDescription)
  const [saveStatus, setSaveStatus] = useState<SaveStatus>('saved')
  const [isDirty, setIsDirty] = useState(false)
  const saveHandlerRef = useRef<(() => Promise<void>) | null>(null)
  const autoSaveTimerRef = useRef<number | null>(null)

  // Set content and mark as dirty
  const setContent = useCallback((newContent: Data) => {
    setContentState(newContent)
    setIsDirty(true)
    setSaveStatus('unsaved')
  }, [])

  // Set title and mark as dirty
  const setTitle = useCallback((newTitle: string) => {
    setTitleState(newTitle)
    setIsDirty(true)
    setSaveStatus('unsaved')
  }, [])

  // Set description and mark as dirty
  const setDescription = useCallback((newDescription: string) => {
    setDescriptionState(newDescription)
    setIsDirty(true)
    setSaveStatus('unsaved')
  }, [])

  // Load data without marking as dirty (for initial load)
  const loadData = useCallback(
    (newContent: Data, newTitle: string, newDescription: string) => {
      setContentState(newContent)
      setTitleState(newTitle)
      setDescriptionState(newDescription)
      setIsDirty(false)
      setSaveStatus('saved')
    },
    []
  )

  // Save content
  const save = useCallback(async () => {
    if (!saveHandlerRef.current) {
      toast.error('Save handler not configured')
      return
    }

    if (!isDirty) {
      return
    }

    setSaveStatus('saving')

    try {
      await saveHandlerRef.current()
      setSaveStatus('saved')
      setIsDirty(false)
      toast.success('Changes saved')
    } catch (error: any) {
      setSaveStatus('error')
      const errorMessage = error.response?.data?.detail || error.message || 'Failed to save'
      toast.error(`Save failed: ${errorMessage}`)
    }
  }, [isDirty])

  // Set save handler (provided by page component)
  const setSaveHandler = useCallback((handler: (() => Promise<void>) | null) => {
    saveHandlerRef.current = handler
  }, [])

  // Mark content as clean
  const markClean = useCallback(() => {
    setIsDirty(false)
    setSaveStatus('saved')
  }, [])

  // Reset editor to initial state
  const resetEditor = useCallback(() => {
    setContentState(initialContent)
    setTitleState(initialTitle)
    setDescriptionState(initialDescription)
    setIsDirty(false)
    setSaveStatus('saved')
  }, [initialContent, initialTitle, initialDescription])

  // Auto-save
  useEffect(() => {
    if (isDirty && autoSaveInterval > 0) {
      autoSaveTimerRef.current = setTimeout(() => {
        save()
      }, autoSaveInterval)
    }

    return () => {
      if (autoSaveTimerRef.current) {
        clearTimeout(autoSaveTimerRef.current)
      }
    }
  }, [isDirty, autoSaveInterval, save])

  // Warn before unload if there are unsaved changes
  useEffect(() => {
    const handleBeforeUnload = (e: BeforeUnloadEvent) => {
      if (isDirty) {
        e.preventDefault()
        e.returnValue = ''
      }
    }

    window.addEventListener('beforeunload', handleBeforeUnload)

    return () => {
      window.removeEventListener('beforeunload', handleBeforeUnload)
    }
  }, [isDirty])

  const value: EditorContextType = {
    content,
    title,
    description,
    saveStatus,
    isDirty,
    setContent,
    setTitle,
    setDescription,
    loadData,
    save,
    setSaveHandler,
    markClean,
    resetEditor,
  }

  return <EditorContext.Provider value={value}>{children}</EditorContext.Provider>
}

export function useEditor() {
  const context = useContext(EditorContext)

  if (!context) {
    throw new Error('useEditor must be used within an EditorProvider')
  }

  return context
}
