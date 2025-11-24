import './PoCPreview.css'

interface PoCPreviewProps {
  content: string
}

export function PoCPreview({ content }: PoCPreviewProps) {
  try {
    // For now, we'll just display a placeholder since Puck is not yet integrated
    // In Phase 3, this will use the Puck Render component
    const parsedContent = JSON.parse(content)

    return (
      <div className="poc-preview">
        <div className="preview-placeholder">
          <div className="placeholder-icon">🎨</div>
          <h3 className="placeholder-title">Preview Mode</h3>
          <p className="placeholder-description">
            Puck editor integration coming in Phase 3. Your design is saved and ready to
            be rendered.
          </p>
          <details className="preview-debug">
            <summary>View Raw Content (Debug)</summary>
            <pre className="preview-json">{JSON.stringify(parsedContent, null, 2)}</pre>
          </details>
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
