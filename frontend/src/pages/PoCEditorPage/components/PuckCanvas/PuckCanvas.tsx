import { Puck } from '@measured/puck'
import type { Data } from '@measured/puck'
import '@measured/puck/puck.css'
import { puckConfig } from '../puckConfig'
import './PuckCanvas.css'

interface PuckCanvasProps {
  data: Data
  onChange: (data: Data) => void
  onPublish?: (data: Data) => void
}

export function PuckCanvas({ data, onChange, onPublish }: PuckCanvasProps) {
  return (
    <div className="puck-canvas">
      <Puck config={puckConfig} data={data} onChange={onChange} onPublish={onPublish} />
    </div>
  )
}
