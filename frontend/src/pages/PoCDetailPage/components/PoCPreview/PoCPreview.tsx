import { Render } from '@measured/puck'
import type { Data } from '@measured/puck'
import '@measured/puck/puck.css'
import { puckConfig } from '../../../PoCEditorPage/components/puckConfig'
import './PoCPreview.css'

interface PoCPreviewProps {
  content: string
}

export function PoCPreview({ content }: PoCPreviewProps) {
  try {
    const parsedContent: Data = JSON.parse(content)

    return (
      <div className="poc-preview">
        <div className="preview-render">
          <Render config={puckConfig} data={parsedContent} />
        </div>
      </div>
    )
  } catch (error) {
    return (
      <div className="poc-preview">
        <div className="preview-error">
          <div className="error-icon">⚠️</div>
          <h3 className="error-title">Invalid Content</h3>
          <p className="error-description">
            The PoC content is not valid JSON and cannot be previewed.
          </p>
        </div>
      </div>
    )
  }
}
