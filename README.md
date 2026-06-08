# TaskFlow

A full-stack task management application built with Angular and .NET, featuring JWT authentication, MongoDB integration, and a modern user interface.

## Project Structure

```
TaskFlow/
├── TaskFlow-UI/          # Angular 21 frontend application
└── TaskFlow.Api/         # .NET 5.0 Web API backend
```

## Features

- User Authentication & Authorization (JWT-based)
- Task Management (CRUD operations)
- Task Status Tracking (Todo, InProgress, Completed, Cancelled)
- Task Priority Levels (Low, Medium, High, Critical)
- Role-based Access Control (Admin, User)
- MongoDB Database Integration
- RESTful API with Swagger Documentation
- Global Error Handling
- CORS Configuration for Frontend-Backend Communication

## Screenshots

![Screenshot 1](TaskFlow-UI/ScreenShot/Screenshot%202026-06-07%20172137.png)
![Screenshot 2](TaskFlow-UI/ScreenShot/Screenshot%202026-06-07%20172946.png)

## Technology Stack

### Frontend (TaskFlow-UI)
- Angular 21.1.0
- TypeScript 5.9.2
- Angular Router
- Angular Forms
- RxJS

### Backend (TaskFlow.Api)
- .NET 5.0
- ASP.NET Core Web API
- MongoDB Driver 2.19.0
- JWT Authentication
- Entity Framework Core (SQL Server support)
- Swagger/OpenAPI
- BCrypt for password hashing

## Prerequisites

- Node.js (v14 or higher)
- npm (v11.3.0 or higher)
- .NET 5.0 SDK
- MongoDB (running locally or connection string)
- Git

## Getting Started

### Backend Setup

1. Navigate to the API directory:
```bash
cd TaskFlow.Api
```

2. Update `appsettings.json` with your MongoDB connection string:
```json
{
  "ConnectionStrings": {
    "MongoDb": "mongodb://localhost:27017"
  },
  "JwtSettings": {
    "SecretKey": "YourSecretKeyHere_ShouldBeAtLeast32CharactersLong",
    "Issuer": "TaskFlow.Api",
    "Audience": "TaskFlow-UI",
    "ExpirationInMinutes": 60
  }
}
```

3. Restore dependencies and run:
```bash
dotnet restore
dotnet run
```

The API will be available at `https://localhost:5001` or `http://localhost:5000`

4. Access Swagger UI at `http://localhost:5000` (root path)

### Frontend Setup

1. Navigate to the UI directory:
```bash
cd TaskFlow-UI
```

2. Install dependencies:
```bash
npm install
```

3. Start the development server:
```bash
npm start
```

The application will be available at `http://localhost:4200`

## API Endpoints

### Authentication
- `POST /api/auth/register` - Register a new user
- `POST /api/auth/login` - Login and get JWT token

### Tasks (Requires Authentication)
- `GET /api/tasks` - Get all tasks
- `GET /api/tasks/{id}` - Get task by ID
- `POST /api/tasks` - Create a new task
- `PUT /api/tasks/{id}` - Update a task
- `DELETE /api/tasks/{id}` - Delete a task
- `PATCH /api/tasks/{id}/status` - Update task status

## Project Configuration

### Git Configuration
- Email: sakshiadhav2903@gmail.com
- Username: sak-dev-bit

## Development

### Running Tests

Frontend:
```bash
cd TaskFlow-UI
npm test
```

Backend:
```bash
cd TaskFlow.Api
dotnet test
```

### Building for Production

Frontend:
```bash
cd TaskFlow-UI
npm run build
```

Backend:
```bash
cd TaskFlow.Api
dotnet build --configuration Release
```

## Repository

GitHub Repository: [https://github.com/sak-dev-bit/TaskFlow](https://github.com/sak-dev-bit/TaskFlow)

## License

This project is private and proprietary.

## Contact

For questions or support, please contact: sakshiadhav2903@gmail.com
