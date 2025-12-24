# Task Manager - Full Stack Application

## 📌 Hahn Software Morocco - End of Studies Internship 2026

A modern full-stack task management application with authentication, project management, task tracking, and progress visualization.

**Submission Date:** December 24th, 2025

---

## ✅ Features & Requirements Met

### Core Features
- ✅ **Authentication** - Login with JWT tokens, secure API routes
- ✅ **Projects** - Create, list, view, update, delete projects
- ✅ **Tasks** - CRUD operations (title, description, due date)
- ✅ **Progress** - Track completed tasks and display progress percentage
- ✅ **UI** - Responsive Tailwind CSS interface with progress bars

### Technical Stack
| Layer | Technology | Details |
|-------|-----------|---------|
| **Backend** | .NET 10 | ASP.NET Core Web API, Clean Architecture, JWT Auth |
| **Frontend** | React 19 | Vite, React Router, Tailwind CSS, Axios |
| **Database** | PostgreSQL 15 | Entity Framework Core, auto migrations |
| **DevOps** | Docker Compose | Full containerization, easy deployment |
| **Testing** | xUnit | Unit tests for services |

### All Requirements Fulfilled
- ✅ Clean folder structure
- ✅ Input validation & error handling
- ✅ CRUD operations (Projects & Tasks)
- ✅ Progress calculation endpoint
- ✅ Login form & authentication UI
- ✅ Project dashboard & detail page
- ✅ Progress bar display
- ✅ Data persistence
- ✅ **Bonus:** Docker Compose, Unit tests, Clean Architecture

---

## 🚀 Quick Start

### With Docker (Recommended)
```bash
docker-compose up --build
```
- Backend: http://localhost:5000
- Frontend: http://localhost:3000
- Test Credentials: `test@example.com` / `test123`

### Manual Setup

**Backend:**
```bash
cd backend/TaskManager.Api
dotnet ef database update
dotnet run  # http://localhost:5000
```

**Frontend:**
```bash
cd frontend/task-manager-frontend
npm install && npm run dev  # http://localhost:5173
```

**Database (PostgreSQL):**
- Host: localhost
- Port: 5432
- Username: postgres
- Password: test
- Database: project_manager

---

## 📁 Project Structure

```
├── backend/
│   └── TaskManager.Api/
│       ├── Controllers/          # API endpoints
│       ├── Services/             # Business logic
│       ├── Models/               # DTOs & Entities
│       ├── Data/                 # DbContext
│       └── Middleware/           # Error handling
├── frontend/task-manager-frontend/
│   └── src/
│       ├── components/           # React components
│       ├── pages/                # Page components
│       ├── services/             # API calls
│       └── context/              # Auth state
├── docker-compose.yml
└── README.md
```

---

## 📡 API Endpoints

### Authentication
```
POST   /api/auth/login       - Login user
POST   /api/auth/register    - Register user
```

### Projects
```
GET    /api/projects              - List user projects
POST   /api/projects              - Create project
GET    /api/projects/{id}         - Get project details
PUT    /api/projects/{id}         - Update project
DELETE /api/projects/{id}         - Delete project
GET    /api/projects/{id}/progress - Get progress stats
```

### Tasks
```
GET    /api/projects/{id}/tasks     - List tasks
POST   /api/projects/{id}/tasks     - Create task
PUT    /api/tasks/{id}              - Update task
DELETE /api/tasks/{id}              - Delete task
PATCH  /api/tasks/{id}/complete     - Toggle completion
```

---

## 🔐 Authentication

**Login:**
```json
POST /api/auth/login
{
  "email": "test@example.com",
  "password": "test123"
}
```

**Response:**
```json
{
  "token": "eyJhbGc...",
  "userId": "1",
  "email": "test@example.com"
}
```

Use token in header: `Authorization: Bearer <token>`

---

## 🧪 Running Tests

```bash
cd backend/tests/TaskManager.Api.Tests
dotnet test --verbosity detailed
```

Tests cover:
- Authentication Service
- Project Service
- Task Service

---

## 🎬 Demo Video

**Link:** https://drive.google.com/file/d/1pvT2ZZ1WZGl6zCgpimDIOXp6dmnXCAh8/view?usp=drive_link

Video should show (1-2 minutes):
- Login functionality
- Creating a project
- Adding tasks with due dates
- Marking tasks as completed
- Viewing progress metrics
- Key technical decisions

---

## 🏗️ Architecture

- **Clean Architecture** - Separation of concerns (Controllers → Services → Data)
- **SOLID Principles** - Dependency injection, interface-based design
- **DTO Pattern** - Decoupling API contracts from entities
- **JWT Authentication** - Stateless, secure token-based auth
- **Entity Framework Core** - Type-safe database access
- **React Context API** - State management for auth

---

## 🐛 Troubleshooting

| Issue | Solution |
|-------|----------|
| Database connection fails | Verify PostgreSQL is running and connection string is correct |
| Port already in use | Change port in config or kill conflicting process |
| Cannot connect to backend | Verify API_BASE_URL in `src/services/api.js` |
| CORS errors | Check CORS is enabled in Program.cs |
| JWT token fails | Ensure Jwt:Key in appsettings.json is consistent |

---

## 📦 Production Build

**Backend:**
```bash
cd backend/TaskManager.Api
dotnet publish -c Release -o ./publish
```

**Frontend:**
```bash
cd frontend/task-manager-frontend
npm run build  # Output: dist/
```

---

## 📝 Environment Variables

**Backend** (`appsettings.json`):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=project_manager;Username=postgres;Password=test"
  },
  "Jwt": {
    "Key": "MySecretKeyForJWTTokenGenerationMustBeAtLeast256BitsLongForHS256Algorithm",
    "Issuer": "TaskManagerApi",
    "Audience": "TaskManagerClient",
    "ExpiryInHours": 24
  }
}
```

**Frontend** (`src/services/api.js`):
```javascript
const API_BASE_URL = 'http://localhost:5000/api';
```

---

## 🔄 Workflow Example

1. Open http://localhost:3000
2. Login with `test@example.com` / `test123`
3. Create a project
4. Add tasks with due dates
5. Mark tasks as completed
6. View progress update in real-time

---

## ✨ Key Features

- **Responsive Design** - Works on desktop and mobile
- **Real-time Updates** - Instant UI refresh on data changes
- **Input Validation** - Both frontend and backend
- **Error Handling** - Centralized, user-friendly error messages
- **Progress Tracking** - Visual progress bars and percentages
- **Secure Auth** - JWT tokens, password hashing
- **Database Persistence** - PostgreSQL with migrations

---

## 📄 License

Created for Hahn Software Morocco - End of Studies Internship 2026

---

**Last Updated:** December 22, 2025  