# PoC Designer - Frontend Implementation Plan

## Project Overview
Frontend for PoC Designer application - a React 19 + TypeScript + Vite application with TanStack Router for navigation. The app enables users to create, manage, and edit proof-of-concept designs using the Puck visual editor.

**Current State**: Basic routing structure with mocked Users page and API service layer setup.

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
Create components in `src/components/Auth/`:

- [x] **LoginForm.tsx**
  - Form fields: Username, Password
  - Validation: username required, password min 8 chars
  - Loading state during submission
  - Error message display
  - Link to register page
  - Success: navigate to PoCs list

- [x] **RegisterForm.tsx**
  - Form fields: Username, Email, Password, Confirm Password
  - Validation:
    - Username: 3-50 chars, alphanumeric/underscore only
    - Email: valid email format
    - Password: min 8 chars, uppercase, lowercase, number
    - Passwords must match
  - Display validation errors inline
  - Loading state during submission
  - Success: auto-login and navigate to PoCs list
  - Link to login page

- [x] **AuthLayout.tsx**
  - Centered layout for auth pages
  - Logo/branding
  - Responsive design

### 1.3 Auth Pages
Create pages in `src/routes/`:

- [x] **login.tsx** (Login page)
  - Route: `/login`
  - Use LoginForm component
  - Redirect to `/` if already authenticated
  - Show "Don't have an account? Register" link

- [x] **register.tsx** (Registration page)
  - Route: `/register`
  - Use RegisterForm component
  - Redirect to `/` if already authenticated
  - Show "Already have an account? Login" link

---

## Phase 2: PoC Management Pages

### 2.1 PoCs List Page
Create `src/routes/pocs/index.tsx` and `src/pages/PoCs/PoCsListPage.tsx`:

- [ ] **PoCsListPage Component**
  - Requires authentication (protected route)
  - Display header: "My PoCs" with create button
  - Implement pagination:
    - Page size: 10 items (configurable)
    - Page number selector
    - Previous/Next buttons
    - Total count display

- [ ] **PoC Card Component** (`src/components/PoCs/PoCCard.tsx`)
  - Display: Title, Description (truncated), Last modified date
  - Quick actions:
    - Edit button → navigate to editor
    - View button → navigate to detail/preview
    - Duplicate button → show confirmation
    - Delete button → show confirmation dialog

- [ ] **Search & Filter Bar**
  - Search input (search by Title/Description)
  - Debounce search input (300ms)
  - Real-time filtering with API call
  - Clear search button

- [ ] **Create PoC Button**
  - Primary action: Navigate to editor with new PoC

- [ ] **Empty State**
  - Show message when no PoCs exist
  - Display link to create first PoC

### 2.2 PoC Detail/Preview Page
Create `src/routes/pocs/$pocId/view.tsx` and component:

- [ ] **PoCDetailPage Component**
  - Requires authentication + ownership check
  - Display: Title, Description, CreatedAt, UpdatedAt
  - Show Puck preview (read-only mode)
  - Actions: Edit, Duplicate, Delete, Back

- [ ] **PoCPreview Component** (`src/components/PoCs/PoCPreview.tsx`)
  - Render Puck content in read-only mode
  - Handle JSON deserialization
  - Error state if content is invalid

---

## Phase 3: PoC Editor Page

### 3.1 Editor Setup & Layout
Create `src/routes/pocs/new.tsx` and `src/routes/pocs/$pocId/edit.tsx`:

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

### 3.2 Puck Editor Integration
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

### 3.3 Auto-Save & State Management
Create `src/contexts/EditorContext.tsx`:

- [ ] **EditorContext**
  - State: `content` (Puck design), `title`, `description`, `saveStatus` (unsaved/saving/saved), `isDirty`
  - Auto-save timer: save every 30 seconds if dirty
  - Methods: `updateContent()`, `updateMetadata()`, `save()`, `reset()`
  - Handle save errors with user notification

- [ ] **useEditor() Hook**
  - Access editor state throughout page
  - Provide save/undo/redo helpers

### 3.4 Save Functionality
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

### 3.5 Editor State Persistence
- [ ] Store editor state in localStorage (draft)
  - Auto-recover on page reload
  - Clear on successful save
  - Show recovery notification

---

## Phase 4: API Service Layer

### 4.1 Authentication Service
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

### 4.2 PoC Service
Create `src/api/pocService.ts`:

- [ ] **PoCService**
  ```typescript
  - createPoC(title, description, content): Promise<PoCResponse>
  - getPoC(pocId): Promise<PoCDetailResponse>
  - listUserPoCs(page, pageSize): Promise<PoCsListResponse>
  - updatePoC(pocId, title, description, content): Promise<PoCResponse>
  - deletePoC(pocId): Promise<void>
  - duplicatePoC(pocId, newTitle?): Promise<PoCResponse>
  - searchPoCs(searchTerm, page, pageSize): Promise<PoCsListResponse>
  ```

- [ ] **Interface Definitions**
  ```typescript
  - PoC (id, userId, title, description, createdAt, updatedAt)
  - PoCDetail extends PoC (content)
  - PoCResponse (standard PoC response)
  - PoCDetailResponse (includes content)
  - PoCsListResponse (items[], totalCount, page, pageSize)
  ```

### 4.3 Axios Interceptors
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

## Phase 5: UI Components & Utilities

### 5.1 Common Components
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

### 5.2 Toast Notification System
Create `src/contexts/ToastContext.tsx`:

- [ ] **ToastProvider & useToast Hook**
  - Methods: `success()`, `error()`, `warning()`, `info()`
  - Auto-dismiss after 5 seconds
  - Manual close option
  - Queue multiple toasts
  - Position: top-right corner

### 5.3 Loading & Error States
- [ ] **Error Boundary Component** (`src/components/ErrorBoundary.tsx`)
  - Catch React errors
  - Display error message
  - Provide reset button

- [ ] **Loading States**
  - Page-level loading skeleton
  - Component-level spinners
  - Avoid layout shift (fixed dimensions)

### 5.4 Utility Hooks
Create `src/hooks/`:

- [ ] **useFetch<T>()** - Generic data fetching with loading/error states
- [ ] **useLocalStorage<T>()** - Persist state to localStorage
- [ ] **useDebounce<T>()** - Debounce values for search, etc.
- [ ] **usePagination()** - Manage pagination state
- [ ] **useConfirmDialog()** - Confirmation dialog state
- [ ] **useAsync<T>()** - Generic async operation handler

---

## Phase 6: Styling & Theming

### 6.1 CSS Organization
- [ ] **Global Styles** (`src/index.css`)
  - CSS variables for colors, spacing, typography
  - Reset styles
  - Base element styles

- [ ] **Component Styles**
  - CSS Modules for each component (Component.module.css)
  - BEM naming convention for classes
  - Mobile-first responsive design

- [ ] **Layout Styles** (`src/routes/root.css`)
  - App grid layout
  - Sidebar styling
  - Main content area

### 6.2 Design System
- [ ] **Color Palette**
  - Primary colors (brand)
  - Neutral colors (grays)
  - Status colors (success, error, warning, info)
  - Semantic colors (background, text, border)

- [ ] **Typography**
  - Font family (system fonts preferred)
  - Font sizes: xs, sm, base, lg, xl, 2xl
  - Font weights: 400, 500, 600, 700

- [ ] **Spacing Scale**
  - 4px, 8px, 12px, 16px, 24px, 32px, 48px

- [ ] **Component Variants**
  - Buttons: primary, secondary, outline, ghost
  - Inputs: default, error, disabled
  - Cards: elevated, outlined

---

## Phase 7: Navigation & Routing

### 7.1 Route Structure
Create route files in `src/routes/`:

- [x] **/__root.tsx** (layout, auth provider)
- [x] **/index.tsx** → redirect or PoCs list
- [x] **/login.tsx** (auth page)
- [x] **/register.tsx** (auth page)
- [ ] **/pocs/index.tsx** (PoCs list page, protected)
- [ ] **/pocs/new.tsx** (new PoC editor, protected)
- [ ] **/pocs/$pocId/edit.tsx** (edit PoC, protected)
- [ ] **/pocs/$pocId/view.tsx** (view PoC details, protected)
- [x] **/about.tsx** (about page, protected)
- [ ] **/_not-found.tsx** (404 page)

### 7.2 Route Guards
Create `src/utils/routeGuards.ts`:

- [x] **requireAuth()** - Redirect to login if not authenticated (via ProtectedRoute)
- [ ] **requireNotAuth()** - Redirect to PoCs if already authenticated
- [ ] **checkPoCOwnership()** - Verify user owns the PoC (on detail/edit pages)

### 7.3 Navigation
Update `src/components/Sidebar.tsx`:

- [ ] **Sidebar Navigation**
  - Logo/branding
  - Nav links:
    - Home / PoCs List
    - Create PoC button
    - About
  - User menu (dropdown with username, logout)
  - Responsive hamburger menu for mobile

---

## Phase 8: Environment & Configuration

### 8.1 Environment Variables
Update `.env` files:

- [x] **.env** (shared)
  ```
  VITE_API_BASE_URL=http://localhost:5241
  VITE_APP_NAME=PoC Designer
  VITE_APP_VERSION=1.0.0
  ```

- [ ] **.env.development** (development overrides)
  ```
  VITE_DEBUG=true
  VITE_MOCK_DELAY=300
  ```

- [ ] **.env.production** (production)
  ```
  VITE_API_BASE_URL=https://api.poc-designer.com
  VITE_DEBUG=false
  ```

### 8.2 Configuration Module
Create `src/config/index.ts`:

- [ ] **Config object** with typed environment variables
- [ ] Validation of required variables on app start

---

## Phase 9: Performance Optimization

### 9.1 Code Splitting
- [ ] Leverage Vite's auto code-splitting
- [ ] Lazy load route components with `React.lazy()`
- [ ] Lazy load heavy components (Puck Editor)

### 9.2 Image & Asset Optimization
- [ ] Optimize images (JPEG, WebP)
- [ ] Use SVGs for icons
- [ ] Serve responsive images

### 9.3 State & Re-render Optimization
- [ ] Use React.memo for components that don't need frequent updates
- [ ] Memoize callbacks with useCallback
- [ ] Memoize expensive computations with useMemo
- [ ] Avoid prop drilling (use context)

### 9.4 Bundle Analysis
- [ ] Use `vite-plugin-visualizer` to analyze bundle size
- [ ] Identify and reduce large dependencies

---

## Phase 10: Accessibility & UX

### 11.1 Accessibility
- [ ] Semantic HTML (nav, main, article, etc.)
- [ ] ARIA labels for interactive elements
- [ ] Keyboard navigation (Tab, Enter, Escape)
- [ ] Focus management
- [ ] Color contrast ratios (WCAG AA)
- [ ] Alt text for images

### 11.2 UX Improvements
- [ ] Form error messages (inline validation)
- [ ] Loading states with spinners
- [ ] Success/error notifications (toasts)
- [ ] Confirmation dialogs for destructive actions
- [ ] Skeleton loaders for better perceived performance
- [ ] Responsive design (mobile-first)

---

## Phase 11: Documentation & Deployment

### 12.1 Documentation
- [ ] Update README with setup instructions
- [ ] Document API service methods
- [ ] Document custom hooks
- [ ] Create COMPONENT.md for component library
- [ ] Add JSDoc comments to functions
- [ ] Document routing structure

### 12.2 Build & Deployment
- [ ] Configure build command in package.json
- [ ] Setup environment variables for production
- [ ] Optimize production build
- [ ] Test production build locally
- [ ] Document deployment process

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
App
├─ AuthProvider
│  ├─ ToastProvider
│  │  ├─ RootLayout
│  │  │  ├─ Sidebar
│  │  │  └─ main
│  │  │     ├─ LoginPage (LoginForm)
│  │  │     ├─ RegisterPage (RegisterForm)
│  │  │     ├─ PoCsListPage
│  │  │     │  ├─ SearchBar
│  │  │     │  ├─ PoCCard (multiple)
│  │  │     │  └─ Pagination
│  │  │     ├─ PoCEditorPage
│  │  │     │  ├─ EditorHeader
│  │  │     │  ├─ EditorLayout
│  │  │     │  │  ├─ PuckCanvas
│  │  │     │  │  ├─ ComponentLibrary
│  │  │     │  │  └─ PropertiesPanel
│  │  │     │  └─ SavePanel
│  │  │     ├─ PoCDetailPage
│  │  │     └─ NotFoundPage
```

---

## Implementation Priority (Recommended Order)

### Must Have (MVP)
1. Authentication (Login, Register, Auth Context)
2. PoC List Page (fetch, display, paginate)
3. PoC Editor (Puck integration, basic save)
4. API Service Layer (auth + PoC endpoints)
5. Basic styling and navigation

### Nice to Have (Phase 2)
1. PoC Search & Filter
2. PoC Detail/Preview Page
3. Duplicate PoC functionality
4. Auto-save with visual feedback
5. Toast notifications
6. Component library

### Future (Phase 3+)
1. Performance optimization
2. Advanced Puck features
3. Export functionality
4. Advanced accessibility
5. E2E testing (optional)

---

## Success Criteria

- [ ] User can register and login successfully
- [ ] User can create, read, update, delete PoCs
- [ ] User can only see their own PoCs
- [ ] Editor integrates Puck for visual design
- [ ] Auto-save works without blocking UI
- [ ] All validation errors are displayed clearly
- [ ] Loading states shown during API calls
- [ ] 401 errors redirect to login
- [ ] 404 errors show proper message
- [ ] App is responsive on mobile/tablet
- [ ] Navigation works smoothly
- [ ] No console errors or warnings
- [ ] TypeScript strict mode enabled
- [ ] ESLint passes all checks
