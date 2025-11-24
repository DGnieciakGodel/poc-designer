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

- [ ] **Button.tsx** (primary, secondary, danger variants)
- [ ] **Input.tsx** (text input with error state, label, helper text)
- [ ] **Textarea.tsx** (for descriptions)
- [ ] **Modal.tsx** (confirmation dialogs, forms)
- [ ] **Toast/Notification.tsx** (success, error, warning, info)
- [ ] **Loading.tsx** (spinner, skeleton loaders)
- [ ] **Card.tsx** (reusable card component)
- [ ] **Badge.tsx** (status indicators)
- [ ] **Pagination.tsx** (page controls)
- [ ] **SearchInput.tsx** (with debounce)

### 4.2 Toast Notification System
Create `src/contexts/ToastContext.tsx`:

- [ ] **Add sonner package**
  - Set-up toast container
  - Use for alerts and handlig errors
  - Indicate loading

### 4.3 Loading & Error States
- [ ] **Error Boundary Component** (`src/components/ErrorBoundary.tsx`)
  - Catch React errors
  - Display error message

- [ ] **Loading States**
  - Page-level loading skeleton
  - Component-level spinners
  - Avoid layout shift (fixed dimensions)

---

## Phase 5: PoC Editor Page

### 5.1 Editor Setup & Layout
Create `src/routes/pocs.new.tsx` and `src/routes/pocs.$pocId.edit.tsx`:

- [ ] **PoCEditorPage Component**
  - Requires authentication
  - Layout: Header + Sidebar + Canvas + Properties panel
  - Header shows:
    - PoC title input (editable)
    - Save status indicator (unsaved/saving/saved)
    - Auto-save toggle
    - Keyboard shortcut help

- [ ] **EditorLayout Component** (`src/components/Editor/EditorLayout.tsx`)
  - Responsive grid layout
  - Sidebar collapsible for mobile
  - Prevent accidental page closes with unsaved changes

### 5.2 Puck Editor Integration
Create `src/components/Editor/PuckCanvas.tsx`:

- [ ] **PuckCanvas Component**
  - Integrate Puck Editor (@puckeditor/puck)
  - Load component configuration
  - Handle design changes
  - Expose: `getDraftContent()`, `setSavedContent()`

- [ ] **Component Library Panel** (`src/components/Editor/ComponentLibrary.tsx`)
  - Display available components (headings, text, buttons, images, dividers, containers)
  - Organize by category
  - Show component descriptions
  - Allow drag-and-drop or click-to-add

- [ ] **Properties Panel** (`src/components/Editor/PropertiesPanel.tsx`)
  - Display properties for selected component
  - Allow real-time editing
  - Validation feedback
  - Support for:
    - Text properties (color, font size, alignment)
    - Layout properties (margin, padding, width)
    - Interaction properties

### 5.3 Auto-Save & State Management
Create `src/contexts/EditorContext.tsx`:

- [ ] **EditorContext**
  - State: `content` (Puck design), `title`, `description`, `saveStatus` (unsaved/saving/saved), `isDirty`
  - Auto-save timer: save every 30 seconds if dirty
  - Methods: `updateContent()`, `updateMetadata()`, `save()`, `reset()`
  - Handle save errors with user notification

- [ ] **useEditor() Hook**
  - Access editor state throughout page
  - Provide save/undo/redo helpers

### 5.4 Save Functionality
Create `src/components/Editor/SavePanel.tsx`:

- [ ] **Save Panel**
  - Title input (required)
  - Description textarea (optional)
  - Save button (disabled if invalid)
  - Cancel button (warn if unsaved changes)
  - Save status display:
    - "Unsaved changes"
    - "Saving..."
    - "Saved at HH:MM"

- [ ] **Before Unload Protection**
  - Warn user if navigating away with unsaved changes
  - Use `beforeunload` event

### 5.5 Editor State Persistence
- [ ] Store editor state in localStorage (draft)
  - Auto-recover on page reload
  - Clear on successful save
  - Show recovery notification

## Phase 6: Navigation & Routing

### 6.1 Route Structure
Route files in `src/routes/` (flat structure with naming conventions):

- [x] **__root.tsx** - Root layout with AuthProvider, Sidebar, and Outlet
- [x] **index.tsx** - Home page (protected with ProtectedRoute) → `/`
- [x] **login.tsx** - Login page (public route) → `/login`
- [x] **register.tsx** - Registration page (public route) → `/register`
- [x] **about.tsx** - About page (protected with ProtectedRoute) → `/about`
- [x] **pocs.index.tsx** - PoCs list page (protected) → `/pocs`
- [x] **pocs.new.tsx** - New PoC editor placeholder (protected) → `/pocs/new`
- [x] **pocs.$pocId.edit.tsx** - Edit PoC placeholder (protected) → `/pocs/{pocId}/edit`
- [x] **pocs.$pocId.view.tsx** - View PoC details (protected) → `/pocs/{pocId}/view`
- [ ] **_not-found.tsx** - 404 page

**TanStack Router File Naming Convention:**
- Dot notation (`.`) creates nested routes: `pocs.index.tsx` → `/pocs`
- Dollar sign (`$`) indicates route parameters: `pocs.$pocId.edit.tsx` → `/pocs/{pocId}/edit`
- Underscore prefix (`_`) creates pathless/layout routes

### 6.2 Route Guards
Create `src/utils/routeGuards.ts`:

- [x] **requireAuth()** - Redirect to login if not authenticated (via ProtectedRoute)
- [ ] **requireNotAuth()** - Redirect to PoCs if already authenticated
- [ ] **checkPoCOwnership()** - Verify user owns the PoC (on detail/edit pages)

### 6.3 Navigation
`src/components/Sidebar/Sidebar.tsx`:

- [x] **Sidebar Navigation** (Partially Complete)
  - App title/branding: "PoC Designer"
  - Nav links:
    - [x] Home (to: "/")
    - [x] About (to: "/about")
    - [ ] PoCs List (to: "/pocs")
    - [ ] Create PoC button
  - [x] User info display (username when authenticated)
  - [x] Logout button with navigation to login
  - [ ] User menu dropdown
  - [ ] Responsive hamburger menu for mobile

---

## NuGet/NPM Dependencies to Add

```json
{
  "dependencies": {
    "@puckeditor/puck": "^1.0.0",
    "clsx": "^2.0.0",
    "date-fns": "^3.0.0",
    "zustand": "^4.4.0"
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
│  │     ├─ PoCsListPage (TODO)
│  │     │  ├─ SearchBar
│  │     │  ├─ PoCCard (multiple)
│  │     │  └─ Pagination
│  │     ├─ PoCEditorPage (TODO)
│  │     │  ├─ EditorHeader
│  │     │  ├─ EditorLayout
│  │     │  │  ├─ PuckCanvas
│  │     │  │  ├─ ComponentLibrary
│  │     │  │  └─ PropertiesPanel
│  │     │  └─ SavePanel
│  │     ├─ PoCDetailPage (TODO)
│  │     └─ NotFoundPage (TODO)
│
├─ Shared Components (src/components/)
│  ├─ AuthLayout/ (used by LoginPage, RegisterPage)
│  ├─ ProtectedRoute/ (wraps protected routes)
│  └─ Sidebar/ (global navigation)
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
