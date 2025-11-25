import { useEditor } from '../../../../contexts/EditorContext'
import { Button } from '../../../../components/Button/Button'
import { Input } from '../../../../components/Input/Input'
import { Textarea } from '../../../../components/Textarea/Textarea'
import './SavePanel.css'

export function SavePanel() {
  const { title, description, saveStatus, isDirty, setTitle, setDescription, save } =
    useEditor()

  const handleSave = async () => {
    if (!title.trim()) {
      return
    }
    await save()
  }

  const getSaveStatusText = () => {
    switch (saveStatus) {
      case 'saving':
        return 'Saving...'
      case 'saved':
        return isDirty ? 'Unsaved changes' : 'All changes saved'
      case 'error':
        return 'Error saving'
      default:
        return 'Unsaved changes'
    }
  }

  const getSaveStatusClass = () => {
    switch (saveStatus) {
      case 'saving':
        return 'save-status-saving'
      case 'saved':
        return isDirty ? 'save-status-unsaved' : 'save-status-saved'
      case 'error':
        return 'save-status-error'
      default:
        return 'save-status-unsaved'
    }
  }

  return (
    <div className="save-panel">
      <div className="save-panel-header">
        <h2 className="save-panel-title">PoC Details</h2>
        <div className={`save-status ${getSaveStatusClass()}`}>
          <span className="save-status-dot"></span>
          <span className="save-status-text">{getSaveStatusText()}</span>
        </div>
      </div>

      <div className="save-panel-form">
        <Input
          label="Title"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          placeholder="Enter PoC title"
          required
        />

        <Textarea
          label="Description"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          placeholder="Enter PoC description (optional)"
          rows={4}
        />

        <Button
          variant="primary"
          onClick={handleSave}
          disabled={!title.trim() || saveStatus === 'saving'}
          fullWidth
        >
          {saveStatus === 'saving' ? 'Saving...' : 'Save Changes'}
        </Button>
      </div>
    </div>
  )
}
