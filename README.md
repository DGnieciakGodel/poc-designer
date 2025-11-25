# PoC Designer

A fullstack web application demonstrating the capabilities of the **Puck visual editor** for creating proof-of-concept designs. Build landing pages, marketing content, and UI prototypes using an intuitive drag-and-drop interface with zero coding required.

![Editor Screenshot](./images/editor.png)

## 🎯 Idea

PoC Designer empowers designers, product managers, marketers, and developers to rapidly create professional proof-of-concept designs without writing code. The application showcases how visual page builders can enable non-technical users to build complex layouts by composing pre-built React components through a simple drag-and-drop interface.

**Key Features:**
- 🎨 **Visual Page Builder**: Powered by Puck - an open-source React visual editor
- 💾 **Persistent Storage**: Save and manage multiple PoC projects
- 🔍 **Search & Filter**: Quickly find your designs with full-text search
- 🔄 **Duplicate & Edit**: Clone existing designs as starting templates
- 👁️ **Live Preview**: See your changes in real-time
- 🔐 **User Authentication**: Secure, personal workspace for each user
- 💡 **Component Library**: Pre-built components including headings, text, buttons, images, dividers, and containers

## 🛠️ Tech Stack

### Frontend
- **React 19** - Latest React with React Compiler enabled
- **TypeScript 5.9** - Type-safe development with strict mode
- **Vite 7** - Fast build tool with HMR and auto code-splitting
- **TanStack Router** - Type-safe file-based routing
- **Puck Editor** - Open-source visual page builder
- **Axios** - HTTP client for API communication
- **Sonner** - Modern toast notifications

### Backend
- **ASP.NET Core 10.0** - Modern web API framework
- **Entity Framework Core** - ORM with SQLite database
- **MediatR** - CQRS pattern implementation
- **FluentValidation** - Input validation framework
- **JWT Authentication** - Secure token-based authentication

### Architecture
- **Frontend**: Component-based architecture with React Context API for state management
- **Backend**: Vertical Slices Architecture with CQRS pattern
- **Database**: SQLite with Entity Framework Core
- **API**: RESTful API with comprehensive error handling

## 📦 Installation

### Prerequisites
- **Node.js** 18+ and npm/pnpm
- **.NET SDK** 10.0+
- **Git**

### Clone the Repository
```bash
git clone https://github.com/yourusername/poc-designer.git
cd poc-designer
```

### Backend Setup

1. Navigate to the backend directory:
```bash
cd backend
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Run database migrations (automatically applied on startup):
```bash
dotnet run
```

The backend API will be available at:
- HTTP: `http://localhost:5241`
- HTTPS: `https://localhost:7204`

### Frontend Setup

1. Navigate to the frontend directory:
```bash
cd frontend
```

2. Install dependencies:
```bash
npm install
# or
pnpm install
```

3. Start the development server:
```bash
npm run dev
# or
pnpm dev
```

The frontend will be available at `http://localhost:5173`

## 🚀 Quick Start

1. **Register an account**
   
   ![Register Page](./images/register.png)

2. **Login to your workspace**
   
   ![Login Page](./images/login.png)

3. **View your PoCs dashboard**
   
   ![Home Dashboard](./images/home.png)

4. **Manage your PoCs**
   
   ![PoCs List](./images/list.png)

5. **Create a new PoC**
   
   ![PoC Editor](./images/editor.png)

6. **Preview your design**
   
   ![Preview Page](./images/preview.png)



## 📚 Application Overview

### Authentication System
Secure user registration and login with JWT token-based authentication. Each user has their own private workspace where they can manage their PoC designs.

### PoC Management
- **Create**: Start from scratch with the visual editor
- **List**: Browse all your PoCs with pagination and search
- **View**: Preview your designs in a clean, rendered view
- **Edit**: Modify existing designs with the Puck editor
- **Duplicate**: Clone designs to use as starting templates
- **Delete**: Remove unwanted PoCs

### Visual Editor (Puck)
The heart of the application - a powerful drag-and-drop editor with:
- **Component Library**: Pre-built components ready to use
- **Properties Panel**: Configure component options visually
- **Live Preview**: See changes in real-time
- **Auto-Save**: Never lose your work
- **Undo/Redo**: Built-in history management

### Component Library
Available components include:
- **Typography**: Headings (H1-H6), paragraphs, blockquotes
- **Buttons**: Primary, secondary, and outline variants
- **Media**: Images with customizable dimensions
- **Layout**: Containers, vertical/horizontal stacks, dividers
- **Content**: Text blocks with rich formatting options

## 🏗️ Project Structure

```
poc-designer/
├── backend/                # ASP.NET Core API
│   ├── src/
│   │   ├── Features/       # Vertical slices (Auth, PoCs)
│   │   ├── Infrastructure/ # Database and services
│   │   ├── Endpoints/      # API endpoint definitions
│   │   └── Shared/         # Result pattern and validation
│   └── tests/              # Unit tests
├── frontend/               # React + TypeScript app
│   ├── src/
│   │   ├── api/           # API service layer
│   │   ├── components/    # Reusable UI components
│   │   ├── contexts/      # React Context providers
│   │   ├── pages/         # Page components
│   │   └── routes/        # TanStack Router routes
│   └── public/
├── docs/                  # Documentation
└── images/                # Screenshots
```

## 🔒 Security Features

- Password hashing with PBKDF2 algorithm (SHA256, 10,000 iterations)
- JWT token-based authentication
- Protected API endpoints with authorization checks
- User ownership validation for all PoC operations
- HTTPS support for production deployments

## 🧪 Development

### Backend Commands
```bash
# Run development server
dotnet run

# Build project
dotnet build

# Run tests
dotnet test

# Create new migration
dotnet ef migrations add MigrationName
```

### Frontend Commands
```bash
# Run development server
npm run dev

# Build for production
npm run build

# Preview production build
npm run preview

# Run linter
npm run lint
```

## 📖 API Documentation

The backend exposes a RESTful API with the following endpoints:

### Authentication
- `POST /api/auth/register` - Create new user account
- `POST /api/auth/login` - Login and receive JWT token
- `GET /api/auth/me` - Get current user information

### PoC Management
- `GET /api/pocs` - List user's PoCs (paginated)
- `GET /api/pocs/{id}` - Get PoC by ID
- `POST /api/pocs` - Create new PoC
- `PUT /api/pocs/{id}` - Update PoC
- `DELETE /api/pocs/{id}` - Delete PoC
- `GET /api/pocs/search` - Search PoCs by title/description
- `POST /api/pocs/{id}/duplicate` - Duplicate an existing PoC

For detailed API documentation, see [docs/backend/endpoints.md](./docs/backend/endpoints.md).
