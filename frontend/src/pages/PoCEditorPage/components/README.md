# Editor Components

This directory contains all components related to the Puck-powered PoC editor.

## Components

### PuckCanvas
The main Puck editor canvas component that wraps the `@measured/puck` editor.

**Props:**
- `data: Data` - The Puck data structure to render
- `onChange: (data: Data) => void` - Callback when content changes

### SavePanel
A side panel for managing PoC metadata (title, description) and triggering saves.

**Features:**
- Title and description inputs
- Save status indicator (saved, unsaved, saving, error)
- Save button with loading state
- Auto-save status display

### EditorLayout
The main layout wrapper for the editor page.

**Props:**
- `children: ReactNode` - The editor content (PuckCanvas + SavePanel)
- `exitPath: string` - Path to navigate when exiting the editor

**Features:**
- Header with back button and PoC title
- Unsaved changes warning on navigation
- Responsive grid layout (editor + save panel)

### puckConfig
Puck configuration defining available components and their properties.

**Available Components:**
1. **HeadingBlock** - Headings (H1-H6)
2. **TextBlock** - Paragraph text with alignment
3. **ButtonBlock** - Buttons with variants (primary, secondary, outline)
4. **ImageBlock** - Images with customizable dimensions
5. **DividerBlock** - Horizontal dividers with spacing
6. **ContainerBlock** - Container with padding and background color (supports nested components via slot)
7. **ColumnsBlock** - 2-column layout with gap control (supports nested components via slots)

**Categories:**
- Typography: HeadingBlock, TextBlock
- Interactive: ButtonBlock
- Media: ImageBlock
- Layout: DividerBlock, ContainerBlock, ColumnsBlock

## Context

### EditorContext
Global state management for the editor using React Context API.

**State:**
- `content: Data` - Current Puck design data
- `title: string` - PoC title
- `description: string` - PoC description
- `saveStatus: SaveStatus` - Current save status
- `isDirty: boolean` - Whether there are unsaved changes

**Methods:**
- `setContent(content)` - Update content and mark as dirty
- `setTitle(title)` - Update title and mark as dirty
- `setDescription(description)` - Update description and mark as dirty
- `loadData(content, title, description)` - Load data without marking as dirty (for initial load)
- `save()` - Trigger save operation
- `setSaveHandler(handler)` - Set the save handler function
- `markClean()` - Mark content as clean (no unsaved changes)
- `resetEditor()` - Reset editor to initial state

**Features:**
- Auto-save every 30 seconds (configurable)
- beforeunload warning for unsaved changes
- Centralized save error handling with toast notifications

## Usage

### Creating a new PoC

```tsx
import { PoCEditorPage } from '../pages/PoCEditorPage/PoCEditorPage'

function NewPoCRoute() {
  return <PoCEditorPage mode="create" />
}
```

### Editing an existing PoC

```tsx
import { PoCEditorPage } from '../pages/PoCEditorPage/PoCEditorPage'

function EditPoCRoute() {
  const { pocId } = Route.useParams()
  
  return <PoCEditorPage mode="edit" pocId={Number(pocId)} />
}
```

### Rendering a PoC preview

```tsx
import { Render } from '@measured/puck'
import '@measured/puck/puck.css'
import { puckConfig } from './puckConfig'

function PoCPreview({ content }: { content: string }) {
  const data = JSON.parse(content)
  
  return <Render config={puckConfig} data={data} />
}
```

## Architecture

The editor follows a layered architecture:

1. **Route Layer** (`routes/pocs.new.tsx`, `routes/pocs.$pocId.edit.tsx`)
   - Authentication checks
   - Route parameter handling
   - Renders PoCEditorPage

2. **Page Layer** (`pages/PoCEditorPage/`)
   - EditorProvider setup with initial data
   - Data loading for edit mode
   - Save handler configuration
   - Navigation logic

3. **Layout Layer** (`components/Editor/EditorLayout.tsx`)
   - Page structure and header
   - Exit confirmation

4. **Editor Layer** (`components/Editor/PuckCanvas.tsx`, `SavePanel.tsx`)
   - Puck integration
   - Metadata editing
   - Save controls

5. **Context Layer** (`contexts/EditorContext.tsx`)
   - State management
   - Auto-save logic
   - Unsaved changes tracking

## Data Flow

### Create Mode
1. User navigates to `/pocs/new`
2. EditorProvider initializes with empty content
3. User edits content via PuckCanvas
4. Changes update EditorContext state and mark as dirty
5. Auto-save or manual save triggers save handler
6. Save handler creates new PoC via API
7. On success, navigate to edit mode with new PoC ID

### Edit Mode
1. User navigates to `/pocs/{id}/edit`
2. EditorContent loads PoC data from API
3. Data loaded via `loadData()` (doesn't mark as dirty)
4. User edits content
5. Changes mark content as dirty
6. Save handler updates existing PoC via API

## Styling

- `PuckCanvas.css` - Canvas wrapper styles
- `SavePanel.css` - Save panel layout and save status indicator
- `EditorLayout.css` - Editor page layout and header
- `@measured/puck/puck.css` - Puck's built-in styles (imported)

## Dependencies

- `@measured/puck` - Visual editor library
- `sonner` - Toast notifications
- `@tanstack/react-router` - Navigation
