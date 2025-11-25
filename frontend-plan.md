# PoC Designer - Frontend Implementation Plan

## Project Overview
Frontend for PoC Designer application - a React 19 + TypeScript + Vite application with TanStack Router for navigation. The app enables users to create, manage, and edit proof-of-concept designs using the Puck visual editor.

**Key Stack**:
- React 19 with React Compiler enabled
- TypeScript 5.9
- Vite 7 with auto code-splitting
- TanStack Router v1 with file-based routing
- Axios for HTTP client
- CSS (modular approach)

---

## Phase 1: Authentication & State Management

### 1.1 Authentication Context & Hooks
Create `src/contexts/AuthContext.tsx`:

- [x] **AuthContext** using React Context API
  - State: `user` (current user), `token` (JWT), `isAuthenticated` (boolean), `isLoading`
  - Methods: `login()`, `logout()`, `register()`, `getCurrentUser()`
  - Persist token to localStorage with encryption wrapper (optional)
  - Auto-refresh user on app mount if token exists

- [x] **useAuth() Hook**
  - Access authentication state throughout app
  - Throw error if used outside AuthProvider

- [x] **ProtectedRoute Component**
  - Redirect to login if not authenticated
  - Show loading state while verifying auth
  - Preserve intended route for post-login redirect

### 1.2 Authentication UI Components

- [x] **LoginPage.tsx** (`src/pages/LoginPage/LoginPage.tsx`)
  - Uses AuthLayout for consistent design
  - Redirects authenticated users to home
  - Contains LoginForm component

- [x] **LoginForm.tsx** (`src/pages/LoginPage/components/LoginForm/`)
  - Form fields: Username, Password
  - Validation: username required, password min 8 chars
  - Loading state during submission
  - Error message display
  - Link to register page
  - Success: navigate to home page

- [x] **RegisterPage.tsx** (`src/pages/RegisterPage/RegisterPage.tsx`)
  - Uses AuthLayout for consistent design
  - Redirects authenticated users to home
  - Contains RegisterForm component

- [x] **RegisterForm.tsx** (`src/pages/RegisterPage/components/RegisterForm/`)
  - Form fields: Username, Email, Password, Confirm Password
  - Validation:
    - Username: 3-50 chars, alphanumeric/underscore only
    - Email: valid email format
    - Password: min 8 chars, uppercase, lowercase, number
    - Passwords must match
  - Display validation errors inline
  - Loading state during submission
  - Success: auto-login and navigate to home page
  - Link to login page

- [x] **AuthLayout.tsx** (`src/components/AuthLayout/`)
  - Centered layout for auth pages
  - Logo/branding with gradient background
  - Responsive design

### 1.3 Auth Routes
Create route files in `src/routes/`:

- [x] **login.tsx** (`src/routes/login.tsx`)
  - Route: `/login`
  - Imports and renders LoginPage component
  - Public route (no authentication required)

- [x] **register.tsx** (`src/routes/register.tsx`)
  - Route: `/register`
  - Imports and renders RegisterPage component
  - Public route (no authentication required)

---

## Phase 2: PoC Management Pages

### 2.1 PoCs List Page
Create `src/routes/pocs.index.tsx` and `src/pages/PoCsListPage/PoCsListPage.tsx`:

- [x] **Route: pocs.index.tsx** (`src/routes/pocs.index.tsx`)
  - Route path: `/pocs`
  - Protected route with authentication check
  - Imports and renders PoCsListPage component

- [x] **PoCsListPage Component** (`src/pages/PoCsListPage/`)
  - Requires authentication (protected route)
  - Display header: "My PoCs" with create button
  - Paginated grid display (12 items per page)
  - Loading and error states with retry functionality

- [x] **PoC Card Component** (`src/pages/PoCsListPage/components/PoCCard/`)
  - Display: Title, Description (truncated to 3 lines), Created/Updated dates
  - Hover actions: Edit, Duplicate, Delete buttons
  - Click card to navigate to detail view
  - Responsive layout

- [x] **Search & Filter Bar** (`src/pages/PoCsListPage/components/SearchBar/`)
  - Search input (search by Title/Description)
  - Real-time search with backend API integration
  - Clear search button with visual feedback
  - Disabled state when query is empty

- [x] **Create PoC Button**
  - Primary action: Navigate to `/pocs/new` editor (Phase 3 placeholder)
  - Prominent placement in page header

- [x] **Empty State** (`src/pages/PoCsListPage/components/EmptyState/`)
  - Show message when no PoCs exist
  - Display "Create Your First PoC" button
  - Separate state for search results ("No results found")

- [x] **Pagination Component** (`src/pages/PoCsListPage/components/Pagination/`)
  - Page navigation with Previous/Next buttons
  - Smart page number display with ellipsis
  - "Showing X-Y of Z" information display

- [x] **PocsGrid Component** (`src/pages/PoCsListPage/components/PocsGrid/`)
  - Responsive grid layout (auto-fill, min 320px)
  - 3+ columns on desktop, 1 column on mobile

### 2.2 PoC Detail/Preview Page
Create `src/routes/pocs.$pocId.view.tsx` and `src/pages/PoCDetailPage/PoCDetailPage.tsx`:

- [x] **Route: pocs.$pocId.view.tsx** (`src/routes/pocs.$pocId.view.tsx`)
  - Route path: `/pocs/{pocId}/view`
  - Protected route with authentication check
  - Use route params to get pocId
  - Loading and error states

- [x] **PoCDetailPage Component** (`src/pages/PoCDetailPage/`)
  - Requires authentication + ownership check (backend enforced)
  - Display full PoC metadata (title, description, created/updated dates)
  - Actions: Edit, Duplicate, Delete (with confirmation), Back to list
  - Formatted date/time display
  - Responsive action button layout

- [x] **PoCPreview Component** (`src/pages/PoCDetailPage/components/PoCPreview/`)
  - Placeholder for Phase 3 Puck Render integration
  - Collapsible JSON debug view for development
  - Error state if content is invalid JSON
  - Phase 3: Will render Puck content with `<Render>` component

---

## Phase 3: API Service Layer

### 3.1 Authentication Service
Update `src/api/authService.ts`:

- [x] **AuthService**
  ```typescript
  - register(username, email, password): Promise<AuthResponse>
  - login(username, password): Promise<AuthResponse>
  - logout(): Promise<void>
  - getCurrentUser(): Promise<User>
  - refreshToken(): Promise<string>
  ```

- [x] **AuthResponse Interface**
  ```typescript
  - token: string
  - userId: number
  - username: string
  - email: string
  - expiresIn: number
  ```

### 3.2 PoC Service 
Create `src/api/pocService.ts`:

- [x] **PoCService** (177 lines, fully typed)
  - `listUserPoCs(pageNumber, pageSize)` - Paginated list
  - `getPoCById(id)` - Single PoC with full content
  - `createPoC(data)` - Create new (ready for Phase 3)
  - `updatePoC(id, data)` - Update existing (ready for Phase 3)
  - `deletePoC(id)` - Delete permanently
  - `searchPoCs(searchTerm, pageNumber, pageSize)` - Search with pagination
  - `duplicatePoC(id, newTitle?)` - Duplicate with optional custom title

- [x] **Interface Definitions** (Full TypeScript type safety)
  - `PoC` - Summary with id, title, description, dates
  - `PoCDetail` - Extends PoC with content field
  - `PoCsListResponse` - Paginated list response
  - `SearchPoCsResponse` - Extends list response with searchTerm
  - `CreatePoCRequest`, `UpdatePoCRequest` - Request DTOs
  - `CreatePoCResponse`, `UpdatePoCResponse`, `DuplicatePoCResponse` - Response DTOs

### 3.3 Axios Interceptors
Update `src/api/axiosClient.ts`:

- [x] **Request Interceptor**
  - Attach JWT token to all requests (Authorization: Bearer {token})
  - Add request ID header for tracing

- [x] **Response Interceptor**
  - Handle 401 (Unauthorized): redirect to login, clear token
  - Handle 403 (Forbidden): show error toast
  - Handle 404 (Not Found): show error message
  - Handle 500 (Server Error): show generic error
  - Parse error messages from ProblemDetails response

- [x] **Token Management**
  - Retrieve token from localStorage
  - Update token on login
  - Clear token on logout

---

## Phase 4: UI Components & Utilities

### 4.1 Common Components
Create reusable components in `src/components/`:

- [x] **Button.tsx** (`src/components/Button/Button.tsx`)
  - Variants: primary, secondary, danger, ghost
  - Sizes: small, medium, large
  - Loading state with spinner animation
  - Full-width option
  - Accessible with focus states

- [x] **Input.tsx** (`src/components/Input/Input.tsx`)
  - Text input with error state, label, helper text
  - Full-width option
  - Accessible with ARIA attributes
  - Focus and error states

- [x] **Textarea.tsx** (`src/components/Textarea/Textarea.tsx`)
  - Multi-line text input for descriptions
  - Similar props to Input component
  - Resizable with min-height

- [x] **Modal.tsx** (`src/components/Modal/Modal.tsx`)
  - Confirmation dialogs and forms
  - Backdrop with click-to-close
  - Escape key support
  - Sizes: small, medium, large
  - Prevents body scroll when open

- [x] **Loading.tsx** (`src/components/Loading/Loading.tsx`)
  - Spinner variant with sizes (small, medium, large)
  - Skeleton loader variant
  - Full-screen option
  - Optional loading text

- [x] **Card.tsx** (`src/components/Card/Card.tsx`)
  - Reusable card component
  - Padding options: none, small, medium, large
  - Hoverable and clickable variants

- [x] **Badge.tsx** (`src/components/Badge/Badge.tsx`)
  - Status indicators
  - Variants: default, success, warning, danger, info

- [x] **Component Index** (`src/components/index.ts`)
  - Centralized exports for easy imports

### 4.2 Toast Notification System

- [x] **Sonner Integration**
  - Installed sonner package
  - Added `<Toaster>` to root layout
  - Position: bottom-right
  - Rich colors and close button enabled
  - Toast notifications integrated throughout:
    - Login/Register success and error
    - PoC duplicate/delete operations
    - Logout confirmation

### 4.3 Page Refactoring

- [x] **Refactored Pages to Use New Components**
  - LoginForm: Uses Input and Button components
  - RegisterForm: Uses Input and Button components with inline errors
  - PoCsListPage: Uses Button, Loading, Modal components
  - PoCDetailPage: Uses Button, Loading, Modal components
  - EmptyState: Uses Button component
  - Sidebar: Uses Button component for logout

### 4.4 CSS Cleanup

- [x] **Removed Unused Styles**
  - Cleaned up old button, input, and loading styles from all pages
  - Removed duplicate styling after component implementation
  - Kept only structural and layout styles

### 4.5 Loading States

- [x] **Loading States**
  - Page-level loading with Loading component
  - Component-level spinners
  - Toast loading states for async operations

---

## Phase 5: PoC Editor Page

### 5.1 Editor Setup & Layout
Create `src/routes/pocs.new.tsx` and `src/routes/pocs.$pocId.edit.tsx`:

- [x] **PoCEditorPage Component** (`src/pages/PoCEditorPage/`)
  - Requires authentication
  - Supports create and edit modes
  - Loads existing PoC data in edit mode
  - EditorProvider setup with initial values
  - Save handler configuration
  - Auto-navigation after first save

- [x] **EditorLayout Component** (`src/pages/PoCEditorPage/components/EditorLayout/`)
  - Responsive grid layout (editor + save panel)
  - Header with back button and PoC title
  - Prevent accidental page closes with unsaved changes warning
  - Confirmation dialog on navigation

### 5.2 Puck Editor Integration
Create `src/pages/PoCEditorPage/components/PuckCanvas.tsx`:

- [x] **PuckCanvas Component** (`src/pages/PoCEditorPage/components/PuckCanvas/`)
  - Integrate Puck Editor (@measured/puck@0.20.2)
  - Load puckConfig component configuration
  - Handle design changes via onChange callback
  - Support onPublish callback for publish button
  - Import Puck CSS styles

- [x] **Component Library** (`puckConfig.tsx` - built into Puck)
  - 7 pre-built components:
    - HeadingBlock (H1-H6 with level selection)
    - TextBlock (paragraph with alignment)
    - ButtonBlock (3 variants: primary, secondary, outline)
    - ImageBlock (URL, alt text, width)
    - DividerBlock (spacing options)
    - ContainerBlock (padding, background, nested slot)
    - ColumnsBlock (2 columns with gap control, nested slots)
  - Organized by categories: Typography, Interactive, Media, Layout
  - Drag-and-drop support (built into Puck)

- [x] **Properties Panel** (Built into Puck)
  - Automatic property editing for selected component
  - Real-time updates
  - Type-safe property definitions in puckConfig
  - Support for text, color, select, and number inputs

### 5.3 Auto-Save & State Management
Create `src/contexts/EditorContext.tsx`:

- [x] **EditorContext** (`src/contexts/EditorContext.tsx`)
  - State: `content` (Puck Data), `title`, `description`, `saveStatus` (unsaved/saving/saved/error), `isDirty`
  - Auto-save timer: saves 30 seconds after last change if dirty
  - Methods:
    - `setContent()` - Update content and mark dirty
    - `setTitle()` - Update title and mark dirty
    - `setDescription()` - Update description and mark dirty
    - `loadData()` - Load data without marking dirty (initial load)
    - `save()` - Trigger save handler
    - `setSaveHandler()` - Configure save callback
    - `markClean()` - Reset dirty flag
    - `resetEditor()` - Full reset
  - beforeunload warning for unsaved changes
  - Toast notifications for save errors

- [x] **useEditor() Hook**
  - Access editor state throughout editor components
  - Throws error if used outside EditorProvider
  - Type-safe context access

### 5.4 Save Functionality
Create `src/pages/PoCEditorPage/components/SavePanel.tsx`:

- [x] **Save Panel** (`src/pages/PoCEditorPage/components/SavePanel/`)
  - Title input (required, validates before save)
  - Description textarea (optional)
  - Save button:
    - Disabled when title empty or saving
    - Shows loading state during save
  - Save status display with colored indicators:
    - Unsaved changes (red dot)
    - Saving... (yellow dot with animation)
    - Saved (green dot)
    - Save error (red dot)
  - Uses Input and Textarea components from Phase 4
  - Max-width: 320px with proper box-sizing

- [x] **Before Unload Protection** (in EditorContext)
  - beforeunload event listener
  - Warns user if navigating away with unsaved changes
  - Dialog: "You have unsaved changes. Are you sure you want to leave?"
  - Also on back button click in EditorLayout

### 5.5 Additional Components Implemented

- [x] **EditorContent Component** (`src/pages/PoCEditorPage/components/EditorContent/`)
  - Core editor logic
  - Loads PoC data via pocService in edit mode
  - Configures save handler (create vs update)
  - Title validation (skips save if empty)
  - handlePublish function (save then navigate to view)
  - Error handling with toast notifications

- [x] **PoCPreview Update** (`src/pages/PoCDetailPage/components/PoCPreview/`)
  - Replaced placeholder with Puck's Render component
  - Parses JSON content and renders using puckConfig
  - Error handling for invalid JSON
  - Import Puck CSS for consistent styling

## Phase 6: Navigation & Routing

### 6.1 Route Structure
Route files in `src/routes/` (flat structure with naming conventions):

- [x] **__root.tsx** - Root layout with AuthProvider, Sidebar, and Outlet
- [x] **index.tsx** - Home page (protected with ProtectedRoute) → `/`
- [x] **login.tsx** - Login page (public route) → `/login`
- [x] **register.tsx** - Registration page (public route) → `/register`
- [x] **about.tsx** - About page (protected with ProtectedRoute) → `/about`
- [x] **pocs.index.tsx** - PoCs list page (protected) → `/pocs`
- [x] **pocs.new.tsx** - New PoC editor with Puck (protected) → `/pocs/new`
- [x] **pocs.$pocId.edit.tsx** - Edit PoC editor with Puck (protected) → `/pocs/{pocId}/edit`
- [x] **pocs.$pocId.view.tsx** - View PoC details (protected) → `/pocs/{pocId}/view`
- [x] **__root.tsx** - Updated with `notFoundComponent` to handle 404 errors

**TanStack Router File Naming Convention:**
- Dot notation (`.`) creates nested routes: `pocs.index.tsx` → `/pocs`
- Dollar sign (`$`) indicates route parameters: `pocs.$pocId.edit.tsx` → `/pocs/{pocId}/edit`
- Underscore prefix (`_`) creates pathless/layout routes

### 6.2 Navigation
`src/components/Sidebar/Sidebar.tsx`:

- [x] **Sidebar Navigation**
  - App title/branding: "PoC Designer"
  - Nav links:
    - [x] Home (to: "/")
    - [x] My PoCs (to: "/pocs")
  - [x] User info display (username when authenticated)
  - [x] Logout button with toast notification
  - [x] Conditional display (hidden on auth pages)

---

## NPM Dependencies Added

### Phase 5 (Puck Editor)
```json
{
  "dependencies": {
    "@measured/puck": "^0.20.2"  // ✅ Installed
  }
}
```

### Future Enhancements
```json
{
  "dependencies": {
    "clsx": "^2.0.0",           // For conditional classNames
    "date-fns": "^3.0.0",        // For advanced date formatting
    "zustand": "^4.4.0"          // If complex state management needed
  }
}
```

---

## API Integration Points

### Authentication Endpoints
```
POST /api/auth/register → AuthResponse
POST /api/auth/login → AuthResponse
GET /api/auth/me → UserResponse
```

### PoC Endpoints
```
GET /api/pocs → PoCsListResponse
GET /api/pocs/{id} → PoCDetailResponse
POST /api/pocs → PoCResponse
PUT /api/pocs/{id} → PoCResponse
DELETE /api/pocs/{id} → 204 No Content
GET /api/pocs/search?q=... → PoCsListResponse
POST /api/pocs/{id}/duplicate → PoCResponse
```

---

## Component Hierarchy

```
App (__root.tsx)
├─ AuthProvider (wraps entire app)
│  ├─ RootLayout
│  │  ├─ Sidebar (src/components/Sidebar/)
│  │  └─ Outlet (child routes)
│  │     ├─ HomePage (index.tsx) [Protected]
│  │     ├─ LoginPage (src/pages/LoginPage/)
│  │     │  ├─ AuthLayout (src/components/AuthLayout/)
│  │     │  └─ LoginForm (src/pages/LoginPage/components/LoginForm/)
│  │     ├─ RegisterPage (src/pages/RegisterPage/)
│  │     │  ├─ AuthLayout
│  │     │  └─ RegisterForm (src/pages/RegisterPage/components/RegisterForm/)
│  │     ├─ HomePage (src/pages/HomePage/) [Protected]
│  │     ├─ PoCsListPage (src/pages/PoCsListPage/)
│  │     │  ├─ SearchBar
│  │     │  ├─ PoCCard (multiple)
│  │     │  ├─ PocsGrid
│  │     │  ├─ Pagination
│  │     │  └─ EmptyState
│  │     ├─ PoCEditorPage (src/pages/PoCEditorPage/) [Phase 5 ✅]
│  │     │  ├─ EditorProvider (wraps page)
│  │     │  ├─ EditorLayout
│  │     │  │  ├─ Header (back button, title)
│  │     │  │  ├─ EditorContent
│  │     │  │  │  └─ PuckCanvas (Puck editor)
│  │     │  │  └─ SavePanel (title, description, save button)
│  │     │  └─ puckConfig (7 components)
│  │     ├─ PoCDetailPage (src/pages/PoCDetailPage/)
│  │     │  ├─ Metadata display
│  │     │  ├─ Action buttons
│  │     │  └─ PoCPreview (Puck Render) [Phase 5 ✅]
│  │     └─ NotFoundPage (TODO)
│
├─ Contexts (src/contexts/)
│  ├─ AuthContext (authentication state management)
│  └─ EditorContext (editor state management - Phase 5)
│
├─ Shared Components (src/components/)
│  ├─ AuthLayout/ (used by LoginPage, RegisterPage)
│  ├─ ProtectedRoute/ (wraps protected routes)
│  ├─ Sidebar/ (global navigation)
│  ├─ Button/ (reusable button - Phase 4)
│  ├─ Input/ (reusable input - Phase 4)
│  ├─ Textarea/ (reusable textarea - Phase 4)
│  ├─ Modal/ (dialogs - Phase 4)
│  ├─ Loading/ (spinners - Phase 4)
│  ├─ Card/ (card container - Phase 4)
│  └─ Badge/ (status badges - Phase 4)
│
├─ Page-Specific Components
│  ├─ src/pages/LoginPage/components/LoginForm/
│  └─ src/pages/RegisterPage/components/RegisterForm/
```

**Directory Structure Pattern:**
- **Pages**: `src/pages/[PageName]/[PageName].tsx`
- **Page-specific components**: `src/pages/[PageName]/components/[ComponentName]/`
- **Shared components**: `src/components/[ComponentName]/`
- **Routes**: `src/routes/*.tsx` (import and render page components)
