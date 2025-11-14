# AttendanceReport - AI Coding Instructions

## Project Architecture

This is a full-stack attendance reporting application with:
- **Backend**: ASP.NET Core Web API (.NET 10.0) in `backend/`
- **Frontend**: React 19 + TypeScript + Vite in `frontend/`

The project follows a clean separation between frontend and backend, designed for independent development and deployment.

## Development Workflow

### Backend (.NET API)
- **Run development server**: `dotnet run` from `backend/` directory
- **Development URLs**: HTTP `http://localhost:5241`, HTTPS `https://localhost:7204` 
- **Entry point**: `Program.cs` uses minimal API setup
- **Configuration**: Standard ASP.NET Core pattern with `appsettings.json` and `appsettings.Development.json`

### Frontend (React + Vite)
- **Run development server**: `npm run dev` from `frontend/` directory  
- **Build for production**: `npm run build` (TypeScript compilation + Vite build)
- **Lint code**: `npm run lint`
- **Preview production build**: `npm run preview`

## Technology Stack Specifics

### Frontend Configuration
- **React Compiler**: Enabled via `babel-plugin-react-compiler` in Vite config
- **ESLint**: Uses flat config format (`eslint.config.js`) with TypeScript, React hooks, and React refresh rules
- **TypeScript**: Separate configs for app (`tsconfig.app.json`) and Node (`tsconfig.node.json`)
- **Module System**: ES modules (`"type": "module"` in package.json)

### Backend Configuration  
- **Target Framework**: .NET 10.0 with nullable reference types enabled
- **Web API**: Minimal API pattern (no controllers by default)
- **Current endpoint**: Single GET route at root returning "Hello World!"

## Project Conventions

### File Organization
- Keep backend and frontend completely separate - no shared code directories
- Frontend follows standard Vite + React structure with `src/` containing components
- Backend uses standard ASP.NET Core Web API structure

### Development Patterns
- Frontend uses React 19 with latest features and React Compiler optimizations
- ESLint configuration prioritizes TypeScript strict checking and React best practices
- Backend follows minimal API pattern - prefer `app.MapGet/Post()` over controllers for simple endpoints

## Key Integration Points

Currently minimal - the backend serves a simple API and frontend is a standard React app. Future development should consider:
- API communication patterns between React frontend and .NET backend
- CORS configuration for cross-origin requests during development
- Authentication/authorization patterns if user management is needed

## Getting Started for New Features

1. **Backend API endpoints**: Add new routes in `Program.cs` using `app.Map*()` methods
2. **Frontend components**: Create new `.tsx` files in `src/` following the existing React patterns
3. **Styling**: Use CSS modules or the existing CSS structure in `App.css` and `index.css`
4. **Type safety**: Leverage the strict TypeScript configuration for both frontend and any shared type definitions