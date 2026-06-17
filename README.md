# LMS Monorepo

| Layer | Tech |
|---|---|
| Backend | ASP.NET Core 8, EF Core, PostgreSQL, MediatR, Hangfire, Serilog |
| Frontend | Angular 17 Standalone, Angular Material, SignalR, Chart.js, Video.js |

## Structure
```
LMS/
├── backend/               # ASP.NET Core solution
│   ├── LMS.API            # Web API, Program.cs, Controllers, Middleware
│   ├── LMS.Application    # CQRS (MediatR), DTOs, Interfaces, AutoMapper
│   ├── LMS.Domain         # Entities, Enums, Domain Events
│   ├── LMS.Infrastructure # EF Core, Repositories, Services (JWT, Email, Storage)
│   └── LMS.Shared         # Result<T>, Extensions, Wrappers
└── frontend/
    └── lms-frontend/      # Angular 17 standalone app
        └── src/app/
            ├── core/      # Guards, Interceptors, Services, Models
            ├── features/  # Auth, Courses, Dashboard, Admin, LiveClass
            ├── shared/    # Components (VideoPlayer, Quiz, ProgressBar, Breadcrumb), Pipes
            └── layouts/   # MainLayout (navbar+sidebar), AuthLayout (card)
```

## Quick Start

### Backend
```bash
cd backend
# Update appsettings.json with your PostgreSQL connection string
dotnet ef database update --project LMS.Infrastructure --startup-project LMS.API
dotnet run --project LMS.API
```

### Frontend
```bash
cd frontend/lms-frontend
npm install
ng serve
```

## Default ports
- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger
- Hangfire: http://localhost:5000/hangfire
- Angular: http://localhost:4200
