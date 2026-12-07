# TaskManagementSystem

Aplikasi manajemen pekerjaan yang memungkinkan pengguna membuat, mengatur, memantau, dan menyelesaikan tugas secara terstruktur.

- **Backend**: ASP.NET Core Web API (.NET 8) dengan Clean Architecture
- **Frontend**: React.js + TypeScript (Vite)
- **Database**: PostgreSQL (bisa diganti SQL Server dengan mengganti provider EF Core)

---

## 1. Fitur Utama

| # | Fitur | Keterangan |
|---|-------|------------|
| 1 | Task CRUD | Create, Read, Update, Delete tugas |
| 2 | Task Status | `Todo`, `InProgress`, `Completed` |
| 3 | Task Priority | `Low`, `Medium`, `High` |
| 4 | Due Date & Deadline | Tanggal tenggat + penanda *overdue* |
| 5 | Category Management | CRUD kategori, tugas punya satu kategori |
| 6 | Search & Filtering | Cari judul/deskripsi, filter status, prioritas, kategori, rentang due date |
| 7 | Pagination & Sorting | Server-side paging dan sorting multi-kolom |
| 8 | Dashboard Statistik | Total, per status, per prioritas, overdue, due hari ini, completion rate |
| 9 | Validasi Input | FluentValidation (backend) + Zod (frontend) |
| 10 | Frontend React | SPA dengan React Router, TanStack Query, React Hook Form |

---

## 2. Tech Stack

### Backend
- .NET 8, ASP.NET Core Web API
- Entity Framework Core 8 + Npgsql (PostgreSQL)
- FluentValidation
- AutoMapper (atau mapping manual)
- Serilog (logging)
- Swagger / Swashbuckle (dokumentasi API)
- xUnit + FluentAssertions + Moq (testing)

### Frontend
- React 18 + TypeScript + Vite
- React Router v6
- TanStack Query (data fetching & caching)
- Axios
- React Hook Form + Zod
- Tailwind CSS
- Recharts (grafik dashboard)

---

## 3. Struktur Project

```
TaskManagementSystem/
├── README.md
├── .gitignore
├── docker-compose.yml
├── TaskManagementSystem.sln
│
├── docs/
│   ├── API.md
│   ├── DATABASE.md
│   └── ROADMAP.md
│
├── backend/
│   ├── src/
│   │   ├── TaskManagement.Domain/
│   │   │   ├── Entities/
│   │   │   │   ├── BaseEntity.cs
│   │   │   │   ├── TaskItem.cs
│   │   │   │   └── Category.cs
│   │   │   ├── Enums/
│   │   │   │   ├── TaskItemStatus.cs
│   │   │   │   └── TaskPriority.cs
│   │   │   └── TaskManagement.Domain.csproj
│   │   │
│   │   ├── TaskManagement.Application/
│   │   │   ├── Common/
│   │   │   │   ├── Models/
│   │   │   │   │   ├── PagedResult.cs
│   │   │   │   │   └── Result.cs
│   │   │   │   ├── Exceptions/
│   │   │   │   │   ├── NotFoundException.cs
│   │   │   │   │   └── ValidationException.cs
│   │   │   │   └── Mappings/
│   │   │   │       └── MappingProfile.cs
│   │   │   ├── DTOs/
│   │   │   │   ├── Tasks/
│   │   │   │   │   ├── TaskDto.cs
│   │   │   │   │   ├── CreateTaskRequest.cs
│   │   │   │   │   ├── UpdateTaskRequest.cs
│   │   │   │   │   ├── UpdateTaskStatusRequest.cs
│   │   │   │   │   └── TaskQueryParameters.cs
│   │   │   │   ├── Categories/
│   │   │   │   │   ├── CategoryDto.cs
│   │   │   │   │   ├── CreateCategoryRequest.cs
│   │   │   │   │   └── UpdateCategoryRequest.cs
│   │   │   │   └── Dashboard/
│   │   │   │       └── DashboardStatsDto.cs
│   │   │   ├── Interfaces/
│   │   │   │   ├── ITaskRepository.cs
│   │   │   │   ├── ICategoryRepository.cs
│   │   │   │   ├── ITaskService.cs
│   │   │   │   ├── ICategoryService.cs
│   │   │   │   └── IDashboardService.cs
│   │   │   ├── Services/
│   │   │   │   ├── TaskService.cs
│   │   │   │   ├── CategoryService.cs
│   │   │   │   └── DashboardService.cs
│   │   │   ├── Validators/
│   │   │   │   ├── CreateTaskRequestValidator.cs
│   │   │   │   ├── UpdateTaskRequestValidator.cs
│   │   │   │   ├── TaskQueryParametersValidator.cs
│   │   │   │   └── CategoryRequestValidator.cs
│   │   │   ├── DependencyInjection.cs
│   │   │   └── TaskManagement.Application.csproj
│   │   │
│   │   ├── TaskManagement.Infrastructure/
│   │   │   ├── Persistence/
│   │   │   │   ├── AppDbContext.cs
│   │   │   │   ├── Configurations/
│   │   │   │   │   ├── TaskItemConfiguration.cs
│   │   │   │   │   └── CategoryConfiguration.cs
│   │   │   │   ├── Migrations/
│   │   │   │   └── Seed/
│   │   │   │       └── DbSeeder.cs
│   │   │   ├── Repositories/
│   │   │   │   ├── TaskRepository.cs
│   │   │   │   └── CategoryRepository.cs
│   │   │   ├── DependencyInjection.cs
│   │   │   └── TaskManagement.Infrastructure.csproj
│   │   │
│   │   └── TaskManagement.Api/
│   │       ├── Controllers/
│   │       │   ├── TasksController.cs
│   │       │   ├── CategoriesController.cs
│   │       │   └── DashboardController.cs
│   │       ├── Middlewares/
│   │       │   └── ExceptionHandlingMiddleware.cs
│   │       ├── Extensions/
│   │       │   └── ServiceCollectionExtensions.cs
│   │       ├── Properties/launchSettings.json
│   │       ├── appsettings.json
│   │       ├── appsettings.Development.json
│   │       ├── Program.cs
│   │       └── TaskManagement.Api.csproj
│   │
│   └── tests/
│       ├── TaskManagement.UnitTests/
│       │   ├── Services/
│       │   │   ├── TaskServiceTests.cs
│       │   │   └── DashboardServiceTests.cs
│       │   ├── Validators/
│       │   │   └── CreateTaskRequestValidatorTests.cs
│       │   └── TaskManagement.UnitTests.csproj
│       └── TaskManagement.IntegrationTests/
│           ├── TasksEndpointTests.cs
│           ├── CustomWebApplicationFactory.cs
│           └── TaskManagement.IntegrationTests.csproj
│
└── frontend/
    ├── index.html
    ├── package.json
    ├── tsconfig.json
    ├── vite.config.ts
    ├── tailwind.config.js
    ├── .env.example
    └── src/
        ├── main.tsx
        ├── App.tsx
        ├── api/
        │   ├── axiosClient.ts
        │   ├── tasksApi.ts
        │   ├── categoriesApi.ts
        │   └── dashboardApi.ts
        ├── types/
        │   ├── task.ts
        │   ├── category.ts
        │   ├── dashboard.ts
        │   └── common.ts
        ├── hooks/
        │   ├── useTasks.ts
        │   ├── useCategories.ts
        │   ├── useDashboard.ts
        │   └── useDebounce.ts
        ├── schemas/
        │   ├── taskSchema.ts
        │   └── categorySchema.ts
        ├── components/
        │   ├── layout/
        │   │   ├── AppLayout.tsx
        │   │   ├── Sidebar.tsx
        │   │   └── Navbar.tsx
        │   ├── common/
        │   │   ├── Button.tsx
        │   │   ├── Modal.tsx
        │   │   ├── Pagination.tsx
        │   │   ├── ConfirmDialog.tsx
        │   │   ├── EmptyState.tsx
        │   │   └── Spinner.tsx
        │   ├── tasks/
        │   │   ├── TaskTable.tsx
        │   │   ├── TaskFormModal.tsx
        │   │   ├── TaskFilters.tsx
        │   │   ├── StatusBadge.tsx
        │   │   └── PriorityBadge.tsx
        │   ├── categories/
        │   │   ├── CategoryList.tsx
        │   │   └── CategoryFormModal.tsx
        │   └── dashboard/
        │       ├── StatCard.tsx
        │       ├── StatusChart.tsx
        │       └── PriorityChart.tsx
        ├── pages/
        │   ├── DashboardPage.tsx
        │   ├── TasksPage.tsx
        │   ├── CategoriesPage.tsx
        │   └── NotFoundPage.tsx
        ├── routes/
        │   └── AppRoutes.tsx
        └── utils/
            ├── date.ts
            └── constants.ts
```

---

## 4. Desain Domain

### Enum

```csharp
public enum TaskItemStatus { Todo = 0, InProgress = 1, Completed = 2 }
public enum TaskPriority   { Low = 0, Medium = 1, High = 2 }
```

### Entity

```csharp
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public class Category : BaseEntity
{
    public string Name { get; set; } = default!;
    public string? Color { get; set; }            // contoh: "#3B82F6"
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}

public class TaskItem : BaseEntity
{
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Todo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public Guid? CategoryId { get; set; }
    public Category? Category { get; set; }
}
```

> Nama `TaskItem` dipakai agar tidak bentrok dengan `System.Threading.Tasks.Task`.

### Aturan Bisnis
- `Title` wajib, 3-200 karakter.
- `Description` opsional, maksimal 2000 karakter.
- Saat status berubah ke `Completed`, `CompletedAt` diisi `UtcNow`. Jika kembali ke status lain, `CompletedAt` di-null-kan.
- Task dianggap **overdue** bila `DueDate < hari ini` dan status bukan `Completed`.
- `DueDate` pada saat pembuatan tidak boleh di masa lalu.
- Nama kategori unik (case-insensitive).
- Kategori yang masih dipakai tugas **tidak bisa dihapus** (409 Conflict), atau opsi: set `CategoryId` tugas menjadi null.

### Skema Database

**Categories**

| Kolom | Tipe | Constraint |
|-------|------|-----------|
| Id | uuid | PK |
| Name | varchar(100) | NOT NULL, UNIQUE |
| Color | varchar(7) | NULL |
| CreatedAt | timestamptz | NOT NULL |
| UpdatedAt | timestamptz | NULL |

**Tasks**

| Kolom | Tipe | Constraint |
|-------|------|-----------|
| Id | uuid | PK |
| Title | varchar(200) | NOT NULL |
| Description | varchar(2000) | NULL |
| Status | int | NOT NULL, default 0 |
| Priority | int | NOT NULL, default 1 |
| DueDate | timestamptz | NULL |
| CompletedAt | timestamptz | NULL |
| CategoryId | uuid | FK -> Categories(Id), ON DELETE SET NULL |
| CreatedAt | timestamptz | NOT NULL |
| UpdatedAt | timestamptz | NULL |

Index yang disarankan: `(Status)`, `(Priority)`, `(DueDate)`, `(CategoryId)`.

---

## 5. Desain API

Base URL: `https://localhost:5001/api`

### Tasks

| Method | Endpoint | Deskripsi |
|--------|----------|-----------|
| GET | `/tasks` | Daftar tugas (search, filter, sort, paging) |
| GET | `/tasks/{id}` | Detail tugas |
| POST | `/tasks` | Buat tugas |
| PUT | `/tasks/{id}` | Update tugas |
| PATCH | `/tasks/{id}/status` | Ubah status saja |
| DELETE | `/tasks/{id}` | Hapus tugas |

**Query parameters `GET /tasks`**

| Param | Tipe | Default | Keterangan |
|-------|------|---------|-----------|
| `search` | string | - | Cari di Title dan Description |
| `status` | enum | - | `Todo` / `InProgress` / `Completed` |
| `priority` | enum | - | `Low` / `Medium` / `High` |
| `categoryId` | guid | - | Filter kategori |
| `dueFrom` | date | - | Due date >= |
| `dueTo` | date | - | Due date <= |
| `overdueOnly` | bool | false | Hanya tugas overdue |
| `sortBy` | string | `createdAt` | `title`, `status`, `priority`, `dueDate`, `createdAt` |
| `sortDir` | string | `desc` | `asc` / `desc` |
| `page` | int | 1 | Mulai dari 1 |
| `pageSize` | int | 10 | Maksimal 100 |

**Contoh response `GET /tasks`**

```json
{
  "items": [
    {
      "id": "3f2b1c6e-8a4d-4c1f-9d2e-1a2b3c4d5e6f",
      "title": "Siapkan laporan bulanan",
      "description": "Rekap progres semua project",
      "status": "InProgress",
      "priority": "High",
      "dueDate": "2026-11-20T00:00:00Z",
      "completedAt": null,
      "isOverdue": false,
      "category": { "id": "a1b2...", "name": "Kerja", "color": "#3B82F6" },
      "createdAt": "2026-11-13T08:00:00Z",
      "updatedAt": null
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 42,
  "totalPages": 5,
  "hasNext": true,
  "hasPrevious": false
}
```

**Contoh body `POST /tasks`**

```json
{
  "title": "Siapkan laporan bulanan",
  "description": "Rekap progres semua project",
  "priority": "High",
  "dueDate": "2026-11-20T00:00:00Z",
  "categoryId": "a1b2c3d4-..."
}
```

**Contoh body `PATCH /tasks/{id}/status`**

```json
{ "status": "Completed" }
```

### Categories

| Method | Endpoint | Deskripsi |
|--------|----------|-----------|
| GET | `/categories` | Daftar kategori (+ jumlah tugas) |
| GET | `/categories/{id}` | Detail kategori |
| POST | `/categories` | Buat kategori |
| PUT | `/categories/{id}` | Update kategori |
| DELETE | `/categories/{id}` | Hapus kategori |

### Dashboard

| Method | Endpoint | Deskripsi |
|--------|----------|-----------|
| GET | `/dashboard/stats` | Statistik tugas |

**Contoh response**

```json
{
  "totalTasks": 42,
  "byStatus": { "todo": 15, "inProgress": 10, "completed": 17 },
  "byPriority": { "low": 12, "medium": 20, "high": 10 },
  "overdueCount": 4,
  "dueTodayCount": 3,
  "dueThisWeekCount": 8,
  "completionRate": 40.48,
  "byCategory": [
    { "categoryId": "a1b2...", "name": "Kerja", "count": 25 },
    { "categoryId": null, "name": "Tanpa Kategori", "count": 5 }
  ],
  "completedLast7Days": [
    { "date": "2026-11-07", "count": 2 },
    { "date": "2026-11-08", "count": 0 }
  ]
}
```

### Format Error (RFC 7807 ProblemDetails)

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Validation failed",
  "status": 400,
  "errors": {
    "title": ["Title wajib diisi."],
    "dueDate": ["Due date tidak boleh di masa lalu."]
  }
}
```

| Status | Penggunaan |
|--------|-----------|
| 200 | OK |
| 201 | Created (+ header `Location`) |
| 204 | No Content (delete sukses) |
| 400 | Validasi gagal |
| 404 | Data tidak ditemukan |
| 409 | Konflik (nama kategori duplikat, kategori masih dipakai) |
| 500 | Error tidak terduga |

---

## 6. Validasi Input

### Backend (FluentValidation)

```csharp
public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title wajib diisi.")
            .Length(3, 200).WithMessage("Title harus 3-200 karakter.");

        RuleFor(x => x.Description)
            .MaximumLength(2000);

        RuleFor(x => x.Priority).IsInEnum();

        RuleFor(x => x.DueDate)
            .Must(d => d is null || d.Value.Date >= DateTime.UtcNow.Date)
            .WithMessage("Due date tidak boleh di masa lalu.");
    }
}

public class TaskQueryParametersValidator : AbstractValidator<TaskQueryParameters>
{
    private static readonly string[] SortFields =
        { "title", "status", "priority", "duedate", "createdat" };

    public TaskQueryParametersValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.SortBy)
            .Must(s => SortFields.Contains(s.ToLower()))
            .WithMessage("sortBy tidak valid.");
        RuleFor(x => x.DueTo)
            .GreaterThanOrEqualTo(x => x.DueFrom)
            .When(x => x.DueFrom.HasValue && x.DueTo.HasValue);
    }
}
```

### Frontend (Zod)

```ts
import { z } from "zod";

export const taskSchema = z.object({
  title: z.string().min(3, "Minimal 3 karakter").max(200, "Maksimal 200 karakter"),
  description: z.string().max(2000).optional(),
  priority: z.enum(["Low", "Medium", "High"]),
  status: z.enum(["Todo", "InProgress", "Completed"]).optional(),
  dueDate: z.string().optional().nullable(),
  categoryId: z.string().uuid().optional().nullable(),
});

export type TaskFormValues = z.infer<typeof taskSchema>;
```

---

## 7. Contoh Query Filtering, Sorting, Paging (EF Core)

```csharp
public async Task<PagedResult<TaskItem>> GetPagedAsync(TaskQueryParameters p, CancellationToken ct)
{
    var query = _context.Tasks.AsNoTracking().Include(t => t.Category).AsQueryable();

    if (!string.IsNullOrWhiteSpace(p.Search))
    {
        var s = p.Search.Trim().ToLower();
        query = query.Where(t => t.Title.ToLower().Contains(s) ||
                                 (t.Description != null && t.Description.ToLower().Contains(s)));
    }

    if (p.Status.HasValue)     query = query.Where(t => t.Status == p.Status);
    if (p.Priority.HasValue)   query = query.Where(t => t.Priority == p.Priority);
    if (p.CategoryId.HasValue) query = query.Where(t => t.CategoryId == p.CategoryId);
    if (p.DueFrom.HasValue)    query = query.Where(t => t.DueDate >= p.DueFrom);
    if (p.DueTo.HasValue)      query = query.Where(t => t.DueDate <= p.DueTo);
    if (p.OverdueOnly)
        query = query.Where(t => t.DueDate < DateTime.UtcNow && t.Status != TaskItemStatus.Completed);

    query = (p.SortBy.ToLower(), p.SortDir.ToLower()) switch
    {
        ("title", "asc")     => query.OrderBy(t => t.Title),
        ("title", _)         => query.OrderByDescending(t => t.Title),
        ("status", "asc")    => query.OrderBy(t => t.Status),
        ("status", _)        => query.OrderByDescending(t => t.Status),
        ("priority", "asc")  => query.OrderBy(t => t.Priority),
        ("priority", _)      => query.OrderByDescending(t => t.Priority),
        ("duedate", "asc")   => query.OrderBy(t => t.DueDate),
        ("duedate", _)       => query.OrderByDescending(t => t.DueDate),
        (_, "asc")           => query.OrderBy(t => t.CreatedAt),
        _                    => query.OrderByDescending(t => t.CreatedAt),
    };

    var total = await query.CountAsync(ct);
    var items = await query.Skip((p.Page - 1) * p.PageSize).Take(p.PageSize).ToListAsync(ct);

    return new PagedResult<TaskItem>(items, p.Page, p.PageSize, total);
}
```

---

## 8. Setup & Menjalankan

### Prasyarat
- .NET SDK 8.0+
- Node.js 20+
- PostgreSQL 15+ (atau jalankan via Docker)
- (Opsional) Docker Desktop

### Membuat Solution dari Nol

```bash
mkdir TaskManagementSystem && cd TaskManagementSystem
dotnet new sln -n TaskManagementSystem
mkdir backend && cd backend && mkdir src tests

# Projects
dotnet new classlib -n TaskManagement.Domain         -o src/TaskManagement.Domain
dotnet new classlib -n TaskManagement.Application    -o src/TaskManagement.Application
dotnet new classlib -n TaskManagement.Infrastructure -o src/TaskManagement.Infrastructure
dotnet new webapi   -n TaskManagement.Api            -o src/TaskManagement.Api --use-controllers
dotnet new xunit    -n TaskManagement.UnitTests        -o tests/TaskManagement.UnitTests
dotnet new xunit    -n TaskManagement.IntegrationTests -o tests/TaskManagement.IntegrationTests

# Add ke solution
cd ..
dotnet sln add backend/src/**/*.csproj backend/tests/**/*.csproj

# Referensi antar project
cd backend/src
dotnet add TaskManagement.Application    reference TaskManagement.Domain
dotnet add TaskManagement.Infrastructure reference TaskManagement.Application
dotnet add TaskManagement.Api            reference TaskManagement.Application TaskManagement.Infrastructure
cd ../tests
dotnet add TaskManagement.UnitTests        reference ../src/TaskManagement.Application ../src/TaskManagement.Domain
dotnet add TaskManagement.IntegrationTests reference ../src/TaskManagement.Api
```

### Package NuGet

```bash
# Application
dotnet add backend/src/TaskManagement.Application package FluentValidation.DependencyInjectionExtensions
dotnet add backend/src/TaskManagement.Application package AutoMapper

# Infrastructure
dotnet add backend/src/TaskManagement.Infrastructure package Microsoft.EntityFrameworkCore
dotnet add backend/src/TaskManagement.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add backend/src/TaskManagement.Infrastructure package Microsoft.EntityFrameworkCore.Design

# Api
dotnet add backend/src/TaskManagement.Api package Swashbuckle.AspNetCore
dotnet add backend/src/TaskManagement.Api package Serilog.AspNetCore

# Tests
dotnet add backend/tests/TaskManagement.UnitTests package Moq
dotnet add backend/tests/TaskManagement.UnitTests package FluentAssertions
dotnet add backend/tests/TaskManagement.IntegrationTests package Microsoft.AspNetCore.Mvc.Testing
```

### Database & Migration

`appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=taskmanagement;Username=postgres;Password=postgres"
  },
  "Cors": { "AllowedOrigins": [ "http://localhost:5173" ] }
}
```

```bash
dotnet tool install --global dotnet-ef

dotnet ef migrations add InitialCreate \
  --project backend/src/TaskManagement.Infrastructure \
  --startup-project backend/src/TaskManagement.Api

dotnet ef database update \
  --project backend/src/TaskManagement.Infrastructure \
  --startup-project backend/src/TaskManagement.Api
```

### Jalankan Backend

```bash
dotnet run --project backend/src/TaskManagement.Api
# Swagger: https://localhost:5001/swagger
```

### Frontend

```bash
npm create vite@latest frontend -- --template react-ts
cd frontend
npm install axios react-router-dom @tanstack/react-query react-hook-form zod @hookform/resolvers recharts
npm install -D tailwindcss postcss autoprefixer
npx tailwindcss init -p

cp .env.example .env
npm run dev
# http://localhost:5173
```

`.env.example`:

```
VITE_API_BASE_URL=https://localhost:5001/api
```

### Docker Compose (PostgreSQL)

```yaml
services:
  db:
    image: postgres:16
    container_name: taskmanagement-db
    restart: unless-stopped
    environment:
      POSTGRES_DB: taskmanagement
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: postgres
    ports:
      - "5432:5432"
    volumes:
      - pgdata:/var/lib/postgresql/data

volumes:
  pgdata:
```

---

## 9. Konfigurasi Penting di `Program.cs`

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration).WriteTo.Console());

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(o => o.AddPolicy("Frontend", p =>
    p.WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()!)
     .AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }

app.UseHttpsRedirection();
app.UseCors("Frontend");
app.MapControllers();

await DbSeeder.SeedAsync(app.Services); // opsional: kategori & tugas contoh
app.Run();
```

---

## 10. Halaman Frontend

| Route | Halaman | Isi |
|-------|---------|-----|
| `/` | Dashboard | Kartu statistik, grafik status & prioritas, daftar overdue |
| `/tasks` | Tasks | Tabel tugas, search, filter, sort, pagination, modal create/edit |
| `/categories` | Categories | Daftar kategori, tambah/edit/hapus |
| `*` | NotFound | Halaman 404 |

### Perilaku UI
- Search memakai debounce 400 ms, filter disimpan di URL query string agar bisa di-share/refresh.
- Badge warna status: Todo (abu-abu), InProgress (biru), Completed (hijau).
- Badge prioritas: Low (hijau muda), Medium (kuning), High (merah).
- Tugas overdue diberi penanda merah pada kolom due date.
- Hapus selalu meminta konfirmasi (`ConfirmDialog`).
- Error validasi dari API dipetakan ke field form.
- Ubah status cepat langsung dari tabel (dropdown / tombol) lewat `PATCH /tasks/{id}/status`.

### Contoh Axios Client

```ts
import axios from "axios";

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
  headers: { "Content-Type": "application/json" },
});

api.interceptors.response.use(
  (res) => res,
  (err) => Promise.reject(err.response?.data ?? err)
);
```

### Contoh Hook TanStack Query

```ts
export const useTasks = (params: TaskQuery) =>
  useQuery({
    queryKey: ["tasks", params],
    queryFn: () => tasksApi.getAll(params),
    placeholderData: keepPreviousData,
  });

export const useCreateTask = () => {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: tasksApi.create,
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ["tasks"] });
      qc.invalidateQueries({ queryKey: ["dashboard"] });
    },
  });
};
```

---

## 11. Testing

| Jenis | Cakupan |
|-------|---------|
| Unit test | `TaskService` (set/clear `CompletedAt`), `DashboardService` (perhitungan statistik), validator |
| Integration test | Endpoint `/api/tasks` dengan `WebApplicationFactory` + database in-memory/Testcontainers |
| Frontend (opsional) | Vitest + React Testing Library untuk form dan filter |

```bash
dotnet test
```

---

## 12. Konvensi

- **Commit**: Conventional Commits, contoh `feat(tasks): add pagination and sorting`.
- **Branch**: `main`, `develop`, `feature/<nama>`, `fix/<nama>`.
- **C#**: PascalCase untuk class/method, `_camelCase` untuk field private, async method berakhiran `Async`.
- **API**: JSON camelCase, enum sebagai string, tanggal UTC format ISO 8601.
- Controller tipis, logika bisnis di Service, akses data di Repository.

---

## 13. Roadmap Pengerjaan

### Fase 1 - Fondasi
- [ ] Buat solution dan semua project, atur referensi
- [ ] Entity, enum, `AppDbContext`, konfigurasi EF, migration awal
- [ ] Middleware error handling + Swagger + CORS

### Fase 2 - Backend Inti
- [ ] Category CRUD (service, repository, controller, validator)
- [ ] Task CRUD + endpoint ubah status
- [ ] Search, filter, sorting, pagination
- [ ] Endpoint dashboard stats
- [ ] Unit test dan integration test

### Fase 3 - Frontend
- [ ] Setup Vite, Tailwind, Router, TanStack Query
- [ ] Layout (sidebar + navbar) dan halaman Categories
- [ ] Halaman Tasks: tabel, form modal, filter, pagination, sorting
- [ ] Halaman Dashboard dengan kartu dan grafik

### Fase 4 - Polishing
- [ ] Loading state, empty state, toast notifikasi
- [ ] Responsif mobile
- [ ] Dockerize backend + frontend
- [ ] CI sederhana (GitHub Actions: build + test)

### Ide Pengembangan Lanjutan
- Autentikasi JWT + ASP.NET Core Identity (task per user)
- Subtask / checklist, label/tag, lampiran file
- Notifikasi deadline (email / SignalR)
- Tampilan Kanban (drag & drop)
- Export CSV/Excel
- Soft delete dan audit log

---

## 14. Lisensi

MIT