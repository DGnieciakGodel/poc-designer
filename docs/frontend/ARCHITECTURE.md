# Frontend Architecture - React 19 + TypeScript + Vite

## Overview

This frontend is built using **React 19** with **TypeScript**, **Vite** as the build tool, and **TanStack Router** for file-based routing. The application follows modern React best practices with a component-based architecture, Context API for state management, and a modular CSS approach.

**Current Status**: Phase 1, 2, 3, 4 & 5 Complete
- ✅ Authentication system with JWT token management
- ✅ PoC Management (list, detail, search, pagination)
- ✅ API layer
- ✅ Common UI Components & Toast Notifications
- ✅ Puck Editor integration with auto-save

## Technology Stack

- **React 19.1.1**: Latest React with React Compiler enabled
- **TypeScript 5.9**: Strict mode with verbatimModuleSyntax
- **Vite 7**: Fast build tool with HMR and auto code-splitting
- **TanStack Router 1.x**: Type-safe file-based routing
- **Axios 1.13**: HTTP client for API communication
- **Sonner**: Toast notification library
- **@measured/puck 0.20.2**: Visual page builder library
- **ESLint 9**: Code linting with TypeScript and React rules
- **CSS Modules**: Scoped styling with modular CSS files

## Directory Structure

```
frontend/
├── src/
│   ├── api/                    # API service layer
│   │   ├── axiosClient.ts      # Configured Axios instance with interceptors
│   │   ├── authService.ts      # Authentication API calls
│   │   └── pocService.ts       # PoC CRUD operations and search
│   ├── components/             # Shared/common UI components
│   │   ├── AuthLayout/         # Shared auth page layout
│   │   │   ├── AuthLayout.tsx
│   │   │   └── AuthLayout.css
│   │   ├── ProtectedRoute/     # Route guard component
│   │   │   └── ProtectedRoute.tsx
│   │   ├── Sidebar/            # Application sidebar navigation
│   │   │   ├── Sidebar.tsx
│   │   │   └── Sidebar.css
│   │   ├── Button/             # Reusable button component (Phase 4)
│   │   │   ├── Button.tsx
│   │   │   └── Button.css
│   │   ├── Input/              # Reusable input component (Phase 4)
│   │   │   ├── Input.tsx
│   │   │   └── Input.css
│   │   ├── Textarea/           # Reusable textarea component (Phase 4)
│   │   │   ├── Textarea.tsx
│   │   │   └── Textarea.css
│   │   ├── Modal/              # Modal/dialog component (Phase 4)
│   │   │   ├── Modal.tsx
│   │   │   └── Modal.css
│   │   ├── Loading/            # Loading spinner/skeleton (Phase 4)
│   │   │   ├── Loading.tsx
│   │   │   └── Loading.css
│   │   ├── Card/               # Card container component (Phase 4)
│   │   │   ├── Card.tsx
│   │   │   └── Card.css
│   │   ├── Badge/              # Status badge component (Phase 4)
│   │   │   ├── Badge.tsx
│   │   │   └── Badge.css
│   │   └── index.ts            # Component exports (Phase 4)
│   ├── contexts/               # React Context providers
│   │   ├── AuthContext.tsx     # Authentication state management
│   │   └── EditorContext.tsx   # Editor state management (Phase 5)
│   ├── pages/                  # Page components (route-level components)
│   │   ├── HomePage/
│   │   │   ├── HomePage.tsx
│   │   │   └── HomePage.css
│   │   ├── LoginPage/
│   │   │   ├── LoginPage.tsx
│   │   │   └── components/     # Components specific to LoginPage
│   │   │       └── LoginForm/
│   │   │           ├── LoginForm.tsx
│   │   │           └── LoginForm.css
│   │   ├── RegisterPage/
│   │   │   ├── RegisterPage.tsx
│   │   │   └── components/     # Components specific to RegisterPage
│   │   │       └── RegisterForm/
│   │   │           └── RegisterForm.tsx
│   │   ├── PoCsListPage/       # PoC list with search & pagination
│   │   │   ├── PoCsListPage.tsx
│   │   │   ├── PoCsListPage.css
│   │   │   └── components/
│   │   │       ├── SearchBar/
│   │   │       ├── PoCCard/
│   │   │       ├── PocsGrid/
│   │   │       ├── Pagination/
│   │   │       └── EmptyState/
│   │   ├── PoCDetailPage/      # PoC detail view with actions
│   │   │   ├── PoCDetailPage.tsx
│   │   │   ├── PoCDetailPage.css
│   │   │   └── components/
│   │   │       └── PoCPreview/
│   │   ├── PoCEditorPage/      # PoC editor with Puck (Phase 5)
│   │   │   ├── PoCEditorPage.tsx
│   │   │   ├── PoCEditorPage.css
│   │   │   └── components/
│   │   │       ├── EditorContent/
│   │   │       ├── EditorLayout/
│   │   │       ├── SavePanel/
│   │   │       ├── PuckCanvas/
│   │   │       ├── puckConfig.tsx
│   │   │       └── README.md
│   │   └── NotFoundPage/       # 404 error page (Phase 6)
│   │       ├── PoCEditorPage.tsx
│   │       ├── PoCEditorPage.css
│   │       └── components/
│   │           ├── EditorContent/
│   │           ├── EditorLayout/
│   │           ├── SavePanel/
│   │           ├── PuckCanvas/
│   │           ├── puckConfig.tsx
│   │           └── README.md
│   ├── routes/                 # TanStack Router file-based routes
│   │   ├── __root.tsx          # Root layout with providers
│   │   ├── index.tsx           # Home page route (renders HomePage)
│   │   ├── login.tsx           # Login page route
│   │   ├── register.tsx        # Register page route
│   │   ├── pocs.index.tsx      # PoCs list page route
│   │   ├── pocs.$pocId.view.tsx # PoC detail page route
│   │   ├── pocs.new.tsx        # New PoC editor (Phase 5 complete)
│   │   └── pocs.$pocId.edit.tsx # Edit PoC editor (Phase 5 complete)
│   ├── assets/                 # Static assets (images, fonts, etc.)
│   ├── index.css               # Global styles
│   ├── main.tsx                # Application entry point
│   ├── router.ts               # Router configuration
│   └── routeTree.gen.ts        # Auto-generated route tree
├── public/                     # Public static files
├── docs/                       # Documentation
├── .env                        # Environment variables
├── package.json                # Dependencies and scripts
├── tsconfig.json               # TypeScript configuration
├── vite.config.ts              # Vite configuration
└── eslint.config.js            # ESLint configuration
```

## Core Architecture Patterns

### 1. Authentication & State Management

**AuthContext** (`src/contexts/AuthContext.tsx`) provides global authentication state using React Context API:

```typescript
interface AuthContextType {
  user: User | null
  token: string | null
  isAuthenticated: boolean
  isLoading: boolean
  login: (credentials: LoginRequest) => Promise<void>
  register: (userData: RegisterRequest) => Promise<void>
  logout: () => void
  getCurrentUser: () => Promise<void>
}
```

**Key Features:**
- JWT token persistence in localStorage
- Auto-fetch user data on mount if token exists
- Auto-login after successful registration
- Centralized authentication state accessible via `useAuth()` hook

**Usage:**
```typescript
const { user, isAuthenticated, login, logout } = useAuth()
```

### 2. API Service Layer

**Axios Client** (`src/api/axiosClient.ts`) with interceptors:

**Request Interceptor:**
- Automatically attaches JWT token to all requests
- Adds `Authorization: Bearer <token>` header

**Response Interceptor:**
- Handles 401 Unauthorized errors intelligently
- Only redirects on expired tokens (not failed login attempts)
- Clears token and redirects to login on auth failure
- Centralizes error handling

**Service Structure:**
```typescript
export const authService = {
  register: async (userData: RegisterRequest): Promise<User>
  login: async (credentials: LoginRequest): Promise<AuthResponse>
  getCurrentUser: async (): Promise<User>
  logout: (): void
}

export const pocService = {
  listUserPoCs: async (pageNumber, pageSize): Promise<PoCsListResponse>
  getPoCById: async (id): Promise<PoCDetail>
  createPoC: async (data): Promise<CreatePoCResponse>
  updatePoC: async (id, data): Promise<UpdatePoCResponse>
  deletePoC: async (id): Promise<void>
  searchPoCs: async (searchTerm, pageNumber, pageSize): Promise<SearchPoCsResponse>
  duplicatePoC: async (id, newTitle?): Promise<DuplicatePoCResponse>
}
```

### 3. Routing & Navigation

**TanStack Router** with file-based routing:

```
/                    → index.tsx (protected, redirects to login if not authenticated)
/login               → login.tsx (public, redirects to home if authenticated)
/register            → register.tsx (public, redirects to home if authenticated)
/about               → about.tsx (public)
/pocs                → pocs.index.tsx (protected, PoC list with search & pagination)
/pocs/{id}/view      → pocs.$pocId.view.tsx (protected, PoC detail page)
/pocs/new            → pocs.new.tsx (protected, Puck editor - Phase 5 complete)
/pocs/{id}/edit      → pocs.$pocId.edit.tsx (protected, Puck editor - Phase 5 complete)
/*                   → NotFoundPage (via notFoundComponent in __root.tsx - Phase 6 complete)
```

**Route Protection:**
```typescript
// In index.tsx
if (!isAuthenticated) {
  return <Navigate to="/login" />
}
```

**Root Layout:**
```typescript
// __root.tsx wraps entire app
<AuthProvider>
  <div className="app-layout">
    <Sidebar />
    <main className="main-content">
      <Outlet />
    </main>
    <Toaster position="bottom-right" richColors closeButton />
  </div>
</AuthProvider>
```

### 4. Component Organization

**Component Location Strategy:**
- **Shared Components** (`src/components/`): Reusable components used across multiple pages (Sidebar, ProtectedRoute, AuthLayout)
- **Page-Specific Components** (`src/pages/[PageName]/components/`): Components used only by a specific page (LoginForm, RegisterForm)
- **Pages** (`src/pages/[PageName]/`): Route-level page components that compose smaller components

**Atomic Design Principles:**
- **Atoms**: Basic UI elements (buttons, inputs - to be added in Phase 2)
- **Molecules**: Composite components (LoginForm, RegisterForm)
- **Organisms**: Complex components (Sidebar, AuthLayout)
- **Pages**: Route-level components (IndexPage, LoginPage)

**Component Structure:**
```typescript
// Example: LoginForm component
export function LoginForm() {
  const [state, setState] = useState()
  const { login } = useAuth()
  const navigate = useNavigate()

  const handleSubmit = async (e: FormEvent) => {
    // Validation
    // API call via auth context
    // Navigation on success
    // Error handling
  }

  return <form>...</form>
}
```

### 5. Styling Strategy

**Modular CSS:**
- Each component has its own CSS file
- Scoped styles to prevent conflicts
- Shared styles in `index.css`
- CSS variables for theming

**CSS Variables (Global):**
```css
:root {
  --color-primary: #667eea;
  --color-secondary: #764ba2;
  --color-text: #1f2937;
  --color-error: #ef4444;
  --spacing-sm: 0.5rem;
  --spacing-md: 1rem;
  --spacing-lg: 2rem;
}
```

## Authentication Flow

### Registration Flow
```
1. User fills RegisterForm
2. Client-side validation (username, email, password format)
3. POST /api/auth/register
4. On success, auto-login:
   - POST /api/auth/login
   - Store token in localStorage
   - GET /api/auth/me
   - Update AuthContext state
5. Navigate to home page
```

### Login Flow
```
1. User fills LoginForm
2. POST /api/auth/login
3. Store token in localStorage
4. GET /api/auth/me
5. Update AuthContext state
6. Navigate to home page (or intended destination)
```

### Protected Route Access
```
1. User navigates to protected route
2. ProtectedRoute checks isAuthenticated
3. If not authenticated → Navigate to /login
4. If authenticated → Render children
```

### Token Refresh on Page Load
```
1. App mounts
2. AuthContext checks localStorage for token
3. If token exists:
   - GET /api/auth/me
   - Update user state
4. If request fails (401):
   - Clear token
   - Set isAuthenticated = false
5. Set isLoading = false
```

## Form Validation

### Client-Side Validation Rules

**RegisterForm:**
- Username: 3-50 chars, alphanumeric + underscore only
- Email: Valid email format
- Password: Min 8 chars, must contain uppercase, lowercase, numbers
- Confirm Password: Must match password

**LoginForm:**
- Username: Required
- Password: Min 8 chars

**Error Display:**
- Inline error messages below each field
- Error state styling (red border)
- General error banner for server errors

## Error Handling

### HTTP Error Responses

**401 Unauthorized:**
- Axios interceptor clears token
- Redirects to `/login`
- Shows error message

**400 Bad Request:**
- Display validation errors inline
- Map server errors to form fields
- Show general error message

**403 Forbidden:**
- Show error message (insufficient permissions)

**404 Not Found:**
- Show error message (resource not found)

**500 Internal Server Error:**
- Show generic error message
- Log error for debugging

### Error Display Pattern
```typescript
try {
  await authService.login(credentials)
  navigate({ to: '/' })
} catch (err: any) {
  const errorDetail = err.response?.data?.detail || 'Login failed'
  const serverErrors = err.response?.data?.errors
  
  if (serverErrors) {
    // Map server validation errors to form fields
    setErrors(mapServerErrors(serverErrors))
  } else {
    setError(errorDetail)
  }
}
```

## TypeScript Configuration

**Strict Mode Enabled:**
```json
{
  "compilerOptions": {
    "strict": true,
    "verbatimModuleSyntax": true,
    "noUncheckedIndexedAccess": true,
    "noImplicitReturns": true,
    "noFallthroughCasesInSwitch": true
  }
}
```

**Import Patterns:**
```typescript
// Value imports
import { useState, useEffect } from 'react'

// Type-only imports
import type { ReactNode, FormEvent } from 'react'
import type { User, AuthResponse } from '../api/authService'
```

## Performance Optimizations

### Code Splitting
- Vite automatically splits code by routes
- Lazy loading for heavy components (Puck editor - Phase 2)

### React Compiler
- Enabled via `babel-plugin-react-compiler`
- Automatic optimization of component re-renders

### Axios Interceptors
- Centralized request/response handling
- Reduces boilerplate in components

## Development Workflow

### Run Development Server
```bash
npm run dev
# Server runs on http://localhost:5173
```

### Build for Production
```bash
npm run build
# Output in dist/ directory
```

### Lint Code
```bash
npm run lint
```

### Preview Production Build
```bash
npm run preview
```

## Environment Variables

**`.env` file:**
```env
VITE_API_BASE_URL=http://localhost:5241
```

**Access in code:**
```typescript
const apiUrl = import.meta.env.VITE_API_BASE_URL
```

## Adding New Features

### Example: Add a new protected page

1. **Create page component** (`src/pages/PoCsListPage/PoCsListPage.tsx`):
```typescript
import { Navigate } from '@tanstack/react-router'
import { useAuth } from '../../contexts/AuthContext'
import { PoCCard } from './components/PoCCard/PoCCard'

export function PoCsListPage() {
  const { isAuthenticated, isLoading } = useAuth()
  const [pocs, setPocs] = useState([])

  if (isLoading) return <div>Loading...</div>
  if (!isAuthenticated) return <Navigate to="/login" />

  useEffect(() => {
    // Fetch PoCs
  }, [])

  return (
    <div>
      {pocs.map(poc => <PoCCard key={poc.id} poc={poc} />)}
    </div>
  )
}
```

2. **Create page-specific component** (`src/pages/PoCsListPage/components/PoCCard/PoCCard.tsx`):
```typescript
interface PoCCardProps {
  poc: PoC
}

export function PoCCard({ poc }: PoCCardProps) {
  return <div className="poc-card">...</div>
}
```

3. **Create route file** (`src/routes/pocs/index.tsx`):
```typescript
import { createFileRoute } from '@tanstack/react-router'
import { PoCsListPage } from '../../pages/PoCsListPage/PoCsListPage'

export const Route = createFileRoute('/pocs/')({
  component: PoCsListPage,
})
```

3. **Create API service** (`src/api/pocService.ts`):
```typescript
export const pocService = {
  listUserPoCs: async (page: number, pageSize: number) => {
    const response = await axiosClient.get('/api/pocs', {
      params: { pageNumber: page, pageSize }
    })
    return response.data
  }
}
```

4. **Add navigation link** in `Sidebar.tsx`:
```typescript
<Link to="/pocs" className="nav-link">
  <span className="nav-icon">📁</span>
  <span className="nav-label">My PoCs</span>
</Link>
```

## Security Considerations

### Current Implementation
- JWT tokens stored in localStorage
- Token attached to all API requests via interceptor
- Auto-logout on 401 errors
- Client-side validation for user inputs

### Production Recommendations
- Consider httpOnly cookies for token storage (prevents XSS)
- Implement CSRF protection if using cookies
- Add rate limiting on login attempts
- Implement refresh token mechanism
- Use Content Security Policy (CSP) headers

## Browser Support

- Chrome/Edge (latest 2 versions)
- Firefox (latest 2 versions)
- Safari (latest 2 versions)
- Modern ES2015+ features required

## Accessibility

### Current Implementation
- Semantic HTML elements
- Proper `<label>` associations with inputs
- `aria-label` for icons
- Keyboard navigation support
- Focus management

### Future Improvements
- Screen reader testing
- ARIA live regions for dynamic content
- Skip navigation links
- Color contrast compliance (WCAG 2.1 AA)

## Phase 4 Implementation (✅ Complete)

### Common UI Components
Built reusable component library for consistent design:

**Button Component** (`src/components/Button/`):
- Variants: primary, secondary, danger, ghost
- Sizes: small, medium, large
- Loading state with spinner animation
- Full-width option
- Accessible with focus states and ARIA attributes

**Input Component** (`src/components/Input/`):
- Label, error message, and helper text support
- Full-width option
- Accessible with ARIA attributes
- Focus and error states
- Box-sizing fix for consistent widths

**Textarea Component** (`src/components/Textarea/`):
- Similar API to Input component
- Resizable with min-height
- Multi-line text input support

**Modal Component** (`src/components/Modal/`):
- Backdrop with click-to-close
- Escape key support
- Sizes: small, medium, large
- Header with optional close button
- Prevents body scroll when open
- Smooth animations (fadeIn, slideUp)

**Loading Component** (`src/components/Loading/`):
- Spinner variant (small, medium, large sizes)
- Skeleton loader variant
- Full-screen option
- Optional loading text

**Card Component** (`src/components/Card/`):
- Padding options: none, small, medium, large
- Hoverable state with transform animation
- Clickable variant (renders as button)

**Badge Component** (`src/components/Badge/`):
- Variants: default, success, warning, danger, info
- Pill-shaped design
- Consistent typography

### Toast Notification System
**Sonner Integration:**
- Installed and configured in root layout
- Position: bottom-right
- Rich colors enabled
- Close button on all toasts
- Used throughout application:
  - Login/Register success and error notifications
  - PoC duplicate/delete operation feedback
  - Loading states for async operations
  - Logout confirmation

### Page Refactoring
Refactored existing pages to use new components:

**LoginForm & RegisterForm:**
- Replaced native inputs with Input component
- Replaced native buttons with Button component
- Added toast notifications for all user actions
- Improved error display with inline validation

**PoCsListPage:**
- Uses Button component for actions
- Uses Loading component for loading states
- Uses Modal component for delete confirmations
- Toast notifications for duplicate/delete operations

**PoCDetailPage:**
- Uses Button component for all actions
- Uses Loading component for async operations
- Uses Modal component for delete confirmation
- Toast notifications with loading/success/error states

**EmptyState:**
- Uses Button component for CTAs

**Sidebar:**
- Uses Button component for logout
- Toast notification on logout

### CSS Cleanup
Removed all unused styles from previous implementation:
- Old button styles (`.auth-button`, `.create-btn`, `.action-button`, etc.)
- Old input styles (`.auth-input`, form field styles)
- Old loading styles (`.spinner`, `.loading-state`)
- Old error/retry button styles
- Kept only structural and layout styles

### Component Export Pattern
Created centralized export file (`src/components/index.ts`):
```typescript
export { Button } from './Button/Button'
export type { ButtonProps, ButtonVariant, ButtonSize } from './Button/Button'
// ... all other components
```

## Phase 2 Implementation (✅ Complete)

### PoC Management Features
- ✅ PoC list page with pagination (12 items per page)
- ✅ PoC detail/preview page with actions
- ✅ Search functionality (by title/description)
- ✅ CRUD operations (Create/Update via API, Read, Delete)
- ✅ Duplicate PoC functionality
- ✅ Responsive grid layout (3+ columns desktop, 1 mobile)
- ✅ Empty states and loading indicators
- ✅ Error handling with retry functionality

### Components Implemented (Phase 2)
**PoCs List Page:**
- `PoCsListPage` - Main list container with state management
- `SearchBar` - Search input with clear button
- `PoCCard` - Individual card with hover actions (Edit, Duplicate, Delete)
- `PocsGrid` - Responsive grid layout
- `Pagination` - Smart pagination with page numbers and navigation
- `EmptyState` - Conditional empty state messaging

**PoC Detail Page:**
- `PoCDetailPage` - Full detail view with metadata
- `PoCPreview` - Renders PoC content using Puck's Render component (Phase 5)

### API Integration (Phase 2)
All backend endpoints integrated:
- `GET /api/pocs` - List with pagination
- `GET /api/pocs/{id}` - Get single PoC with content
- `POST /api/pocs` - Create (ready for Phase 3 editor)
- `PUT /api/pocs/{id}` - Update (ready for Phase 3 editor)
- `DELETE /api/pocs/{id}` - Delete with confirmation
- `GET /api/pocs/search?q=...` - Search with pagination
- `POST /api/pocs/{id}/duplicate` - Duplicate with optional title

## Phase 5 Implementation (✅ Complete)

### Puck Editor Integration
Fully functional visual editor with @measured/puck:

**EditorContext** (`src/contexts/EditorContext.tsx`):
- Centralized state management for editor
- Auto-save every 30 seconds (configurable)
- Dirty state tracking with beforeunload warnings
- Save status indicators (unsaved, saving, saved, error)
- Methods: `setContent`, `setTitle`, `setDescription`, `loadData`, `save`, `markClean`
- Toast notifications for save operations

**PoCEditorPage** (`src/pages/PoCEditorPage/`):
- Supports both create and edit modes
- Loads existing PoC data in edit mode
- Creates new PoC on first save
- Auto-navigation to edit mode after creation
- Title validation (prevents save with empty title)
- Loading states with spinner

**Editor Components** (`src/pages/PoCEditorPage/components/`):

1. **EditorContent** - Core editor logic
   - Loads PoC data via API
   - Configures save handler
   - Handles publish (save + navigate)
   - Title validation before save

2. **PuckCanvas** - Puck editor wrapper
   - Wraps `@measured/puck` editor
   - Handles content changes
   - Supports onPublish callback

3. **SavePanel** - Metadata and save controls
   - Title input (required)
   - Description textarea
   - Save status indicator with colors
   - Save button (disabled when title empty)

4. **EditorLayout** - Page layout structure
   - Header with back button
   - Unsaved changes confirmation
   - Grid layout (editor + panel)

5. **puckConfig** - Component library (7 pre-built components)
   - HeadingBlock (H1-H6)
   - TextBlock (with alignment)
   - ButtonBlock (3 variants)
   - ImageBlock
   - DividerBlock
   - ContainerBlock (with nested slot)
   - ColumnsBlock (2 columns with slots)
   - Categories: Typography, Interactive, Media, Layout

**Routes** (`src/routes/`):
- `pocs.new.tsx` - Create mode with empty content
- `pocs.$pocId.edit.tsx` - Edit mode with loaded data

**Preview Integration** (`src/pages/PoCDetailPage/components/PoCPreview/`):
- Uses Puck's `<Render>` component
- Displays saved PoC content
- Error handling for invalid JSON

### Key Features
- ✅ Real-time visual editing with drag-and-drop
- ✅ Auto-save (30s after last change)
- ✅ Manual save with loading state
- ✅ Title validation
- ✅ Publish button (save + navigate to view)
- ✅ Navigation protection for unsaved changes
- ✅ Multi-column layouts with nested components
- ✅ Component library with 7 pre-built blocks
- ✅ Loading states and error handling
- ✅ Toast notifications
- ✅ Responsive layout

### Future Enhancements
- Undo/redo functionality (Puck supports this)
- Component search in library panel
- Keyboard shortcuts
- Responsive design editing (breakpoints)
- More pre-built components
- Component templates
- Export functionality (HTML, React)
- LocalStorage draft recovery
- Version history

## Phase 6 Implementation (✅ Complete)

### 404 Not Found Page
Implemented catch-all route for handling invalid URLs:

**NotFoundPage Component** (`src/pages/NotFoundPage/`):
- Clean, user-friendly 404 error page
- Large "404" heading with gradient text effect
- Clear message: "Page Not Found"
- Helpful description text
- Two action buttons:
  - "Go to Home" (primary) - navigates to root
  - "Go Back" (secondary) - uses browser history
- Consistent styling with app theme
- Fully responsive (mobile and desktop)
- Uses Button component from Phase 4

**Route Configuration** (`src/routes/__root.tsx`):
- TanStack Router's `notFoundComponent` property
- Catches any unmatched routes automatically
- No authentication required (public route)
- Maintains consistent app layout with Sidebar

**Design Features:**
- Renders within main app layout (with Sidebar)
- White content card with subtle shadow and border
- Large, bold 404 number with gradient text
- Clean typography hierarchy
- Responsive button layout (column on mobile)
- Smooth animations and transitions
- Centered content with proper spacing

## Conventions & Best Practices

### File Naming
- Components: PascalCase (`LoginForm.tsx`)
- Component directories: PascalCase matching component name (`LoginForm/`)
- Utilities/hooks: camelCase (`useAuth.ts`)
- CSS files: match component name (`LoginForm.css`)
- Types/interfaces: PascalCase (`User`, `AuthResponse`)
- Pages: PascalCase with "Page" suffix (`LoginPage.tsx`)
- Page directories: PascalCase (`LoginPage/`)

### Component Placement Rules
- **Shared components** → `src/components/` (used by multiple pages)
- **Page-specific components** → `src/pages/[PageName]/components/` (used by single page only)
- This keeps pages self-contained and makes dependencies clear

### Code Style
- Use functional components with hooks
- Prefer named exports for components
- Use TypeScript interfaces for props
- Destructure props in function parameters
- Use early returns for loading/error states
- Keep components focused and small (<200 lines)

### Component Structure Pattern
```typescript
// 1. Imports
import { useState } from 'react'
import type { FormEvent } from 'react'
import { useAuth } from '../../contexts/AuthContext'
import './ComponentName.css'

// 2. Types/Interfaces
interface ComponentProps {
  prop1: string
  prop2?: number
}

// 3. Component
export function ComponentName({ prop1, prop2 }: ComponentProps) {
  // 4. Hooks
  const [state, setState] = useState()
  const { contextValue } = useAuth()

  // 5. Effects
  useEffect(() => {}, [])

  // 6. Handlers
  const handleSubmit = (e: FormEvent) => {}

  // 7. Early returns
  if (loading) return <div>Loading...</div>

  // 8. Main render
  return <div>...</div>
}
```

## Notes

- All components are functional with hooks (no class components)
- React Compiler is enabled for automatic optimizations
- ESLint enforces React hooks rules
- All TypeScript errors must be resolved before committing
- Vite HMR provides instant feedback during development
- TanStack Router auto-generates type-safe route tree
