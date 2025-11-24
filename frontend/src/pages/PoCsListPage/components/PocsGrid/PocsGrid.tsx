import type { PoC } from '../../../../api/pocService'
import { PoCCard } from '../PoCCard/PoCCard'
import './PocsGrid.css'

interface PocsGridProps {
  pocs: PoC[]
  onEdit: (id: number) => void
  onDuplicate: (id: number) => void
  onDelete: (id: number) => void
}

export function PocsGrid({ pocs, onEdit, onDuplicate, onDelete }: PocsGridProps) {
  return (
    <div className="pocs-grid">
      {pocs.map((poc) => (
        <PoCCard
          key={poc.id}
          poc={poc}
          onEdit={onEdit}
          onDuplicate={onDuplicate}
          onDelete={onDelete}
        />
      ))}
    </div>
  )
}
