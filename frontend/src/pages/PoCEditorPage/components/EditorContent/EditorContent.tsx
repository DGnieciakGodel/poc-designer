import { useEffect, useState } from 'react'
import { useNavigate } from '@tanstack/react-router'
import { useEditor } from '../../../../contexts/EditorContext'
import { PuckCanvas } from '../PuckCanvas/PuckCanvas'
import { SavePanel } from '../SavePanel/SavePanel'
import { Loading } from '../../../../components/Loading/Loading'
import { pocService } from '../../../../api/pocService'
import { toast } from 'sonner'

interface EditorContentProps {
  pocId?: number
  mode: 'create' | 'edit'
}

export function EditorContent({ pocId, mode }: EditorContentProps) {
  const navigate = useNavigate()
  const { content, setContent, title, description, loadData, setSaveHandler, save } = useEditor()
  const [isLoading, setIsLoading] = useState(mode === 'edit')

  // Load existing PoC data for edit mode
  useEffect(() => {
    if (mode === 'edit' && pocId) {
      const loadPoC = async () => {
        try {
          const poc = await pocService.getPoCById(pocId)
          const parsedContent = JSON.parse(poc.content)

          loadData(parsedContent, poc.title, poc.description || '')
          setIsLoading(false)
        } catch (error: any) {
          toast.error('Failed to load PoC')
          navigate({ to: '/pocs' })
        }
      }

      loadPoC()
    }
  }, [mode, pocId, loadData, navigate])

  // Set up save handler
  useEffect(() => {
    const saveHandler = async () => {
      // Don't save if title is empty
      if (!title.trim()) {
        return
      }

      const contentString = JSON.stringify(content)

      if (mode === 'create') {
        const response = await pocService.createPoC({
          title,
          description,
          content: contentString,
        })
        // After first save, navigate to edit mode
        navigate({ to: `/pocs/${response.id}/edit` })
      } else if (mode === 'edit' && pocId) {
        await pocService.updatePoC(pocId, {
          title,
          description,
          content: contentString,
        })
      }
    }

    setSaveHandler(saveHandler)

    return () => {
      setSaveHandler(null)
    }
  }, [mode, pocId, content, title, description, setSaveHandler, navigate])

  const handlePublish = async () => {
    // Save changes first
    await save()
    
    // Navigate to view page
    if (mode === 'edit' && pocId) {
      navigate({ to: `/pocs/${pocId}/view` })
    }
  }

  if (isLoading) {
    return (
      <div className="editor-loading">
        <Loading size="large" text="Loading PoC..." />
      </div>
    )
  }

  return (
    <>
      <PuckCanvas data={content} onChange={setContent} onPublish={handlePublish} />
      <SavePanel />
    </>
  )
}
