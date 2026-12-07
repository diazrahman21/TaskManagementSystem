# TaskManagementSystem

Aplikasi manajemen pekerjaan untuk membuat, mengatur, memantau, dan menyelesaikan tugas secara terstruktur.

- **Backend**: ASP.NET Core Web API dengan Clean Architecture
- **Frontend**: React 18 + TypeScript (Vite)
- **Database**: PostgreSQL 16 (dapat diganti provider EF Core lain)
- **Testing**: xUnit, FluentAssertions, Moq, `WebApplicationFactory`

> Proyek ini menargetkan **.NET 10** (`net10.0`) dengan EF Core 10 dan Npgsql 10. Struktur, fitur, dan kontrak API tetap mengikuti spesifikasi `TaskManagementSystem.md`.

---

## Fitur

| Fitur | Keterangan |
|-------|------------|
| Task CRUD | Create, read, update, delete tugas |
| Status | `Todo`, `InProgress`, `Completed` + `CompletedAt` otomatis |
| Prioritas | `Low`, `Medium`, `High` |
| Due date | Tenggat + penanda **overdue** yang dihitung saat dibaca |
| Kategori | CRUD kategori, satu tugas punya satu kategori |
| Search & filter | Cari judul/deskripsi, status, prioritas, kategori, rentang due date, overdue |
| Sorting & paging | Server-side, multi-kolom, maksimal 100 data per halaman |
| Dashboard | Total, per status/prioritas, overdue, due hari ini/minggu ini, completion rate, tren 7 hari |
| Validasi | FluentValidation di backend, Zod di frontend |
| UX | React Router, TanStack Query, React Hook Form, Tailwind CSS, Recharts, toast, konfirmasi hapus |
| Observability | Serilog, Swagger, endpoint `/health`, error RFC 7807 |

---

## Struktur Repository

```text
TaskManagementSystem/
├── backend/
│   ├── src/
│   │   ├── TaskManagement.Domain/          # Entity & enum, tanpa dependency
│   │   ├── TaskManagement.Application/     # DTO, service, validator, interface
│   │   ├── TaskManagement.Infrastructure/  # EF Core, repository, migration, seeder
│   │   └── TaskManagement.Api/             # Controller, middleware, Program.cs
│   ├── tests/
│   │   ├── TaskManagement.UnitTests/
│   │   └── TaskManagement.IntegrationTests/
│   └── Dockerfile
├── frontend/
│   ├── src/
│   │   ├── api/ components/ hooks/ pages/ routes/ schemas/ types/ utils/
│   ├── Dockerfile
│   └── nginx.conf
├── docs/
│   ├── API.md
│   ├── DATABASE.md
│   └── ROADMAP.md
├── docker-compose.yml
└── TaskManagementSystem.sln
```

---

## Prasyarat

- [.NET SDK 10.0+](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org/) dan npm
- PostgreSQL 15+ **atau** Docker Desktop
- (Opsional) `dotnet-ef` untuk mengelola migration

```bash
dotnet tool install --global dotnet-ef
```

---

## Menjalankan Secara Lokal

### 1. Siapkan database

Cara termudah, jalankan PostgreSQL saja lewat Docker:

```bash
docker compose up -d db
```

Atau gunakan PostgreSQL lokal. Buat database `taskmanagement` (contoh jika `createdb` tersedia di `PATH`):

```powershell
createdb -h localhost -p 5432 -U postgres -W taskmanagement
```

Jika database sudah ada, lewati langkah ini. Proyek sudah mengaktifkan .NET User Secrets untuk menyimpan connection string tanpa menaruh password di source control. Dari root repository, masukkan password secara lokal saat diminta:

```powershell
$securePassword = Read-Host "Password PostgreSQL untuk user postgres" -AsSecureString
$plainPassword = [System.Net.NetworkCredential]::new("", $securePassword).Password
$connectionString = "Host=localhost;Port=5432;Database=taskmanagement;Username=postgres;Password=$plainPassword"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" $connectionString --project .\backend\src\TaskManagement.Api\TaskManagement.Api.csproj
Remove-Variable securePassword, plainPassword, connectionString
```

Di Windows, jika `createdb` tidak dikenali, jalankan executable dari folder instalasi PostgreSQL, misalnya `C:\Program Files\PostgreSQL\17\bin\createdb.exe`.

### 2. Jalankan backend

```bash
dotnet restore
dotnet run --project backend/src/TaskManagement.Api --launch-profile http
```

- API: <http://localhost:5080>
- Swagger UI: <http://localhost:5080/swagger>
- Health check: <http://localhost:5080/health>

Saat startup, aplikasi otomatis menjalankan migration dan seeder (3 kategori + 12 tugas contoh) jika `Seed:Enabled` bernilai `true`. Untuk menerapkan migration secara manual:

```bash
dotnet ef database update \
  --project backend/src/TaskManagement.Infrastructure \
  --startup-project backend/src/TaskManagement.Api
```

### 3. Jalankan frontend

```bash
cd frontend
npm install
npm run dev
```

Buka <http://localhost:5173>. Vite mem-proxy `/api` ke `http://localhost:5080`, jadi CORS tidak diperlukan saat development.

### 4. Build production frontend

```bash
cd frontend
npm run build
npm run preview
```

---

## Konfigurasi

| Key | Default | Keterangan |
|-----|---------|------------|
| `ConnectionStrings:DefaultConnection` | User Secrets / environment variable | Connection string Npgsql; jangan simpan password di repository |
| `Database:Provider` | `PostgreSQL` | `PostgreSQL` atau `InMemory` |
| `Database:InMemoryName` | `TaskManagementDb` | Nama database in-memory (testing) |
| `Seed:Enabled` | `true` | Jalankan migration + data contoh saat startup |
| `HttpsRedirection:Enabled` | `true` (Production) | Matikan saat development HTTP-only |
| `Cors:AllowedOrigins` | `http://localhost:5173` | Origin frontend yang diizinkan |

Konfigurasi dapat dioverride dengan environment variable, misalnya:

```bash
export Database__Provider=InMemory
export Seed__Enabled=false
```

---

## Testing

```bash
# Semua unit + integration test (InMemory, tanpa PostgreSQL)
dotnet test

# Build backend
dotnet build TaskManagementSystem.sln -c Release

# Frontend
cd frontend
npm run typecheck
npm run build
```

Cakupan:

- **Unit test** — `TaskService` (status & `CompletedAt`), `DashboardService` (statistik), validator FluentValidation.
- **Integration test** — endpoint tasks, categories, dan dashboard menggunakan `WebApplicationFactory` + EF Core InMemory.

---

## Docker (Full Stack)

```bash
docker compose up --build
```

| Service | URL |
|---------|-----|
| Frontend (nginx) | <http://localhost:3000> |
| API | <http://localhost:5080> |
| PostgreSQL | `localhost:5432` |

Nginx menyajikan SPA dan mem-proxy `/api` ke container `api`, sehingga frontend dan backend berjalan pada origin yang sama. Data PostgreSQL disimpan pada volume `pgdata`.

Hentikan dan hapus volume:

```bash
docker compose down -v
```

---

## Keputusan Arsitektur

- **Clean Architecture** — Domain tidak bergantung pada layer lain; Application mendefinisikan interface repository yang diimplementasikan Infrastructure; API hanya berisi controller tipis.
- **Mapping manual** — `MappingProfile` menggantikan AutoMapper agar dependency ringan dan alur mapping mudah ditelusuri.
- **`TimeProvider`** — service menerima `TimeProvider` agar logika waktu (overdue, `CompletedAt`, statistik) dapat diuji secara deterministik.
- **Provider database runtime** — `AddDbContext` memilih PostgreSQL/InMemory saat context dibuat, sehingga integration test dapat mengganti provider lewat environment variable.
- **Error konsisten** — `ExceptionHandlingMiddleware` memetakan exception domain ke `application/problem+json`; `ValidationFilter` mengubah kegagalan FluentValidation menjadi `400` dengan `errors` per field.
- **UTC** — semua timestamp disimpan/dikirim dalam UTC ISO 8601; frontend memformatnya untuk tampilan.
- **Enum sebagai string** — JSON memakai `JsonStringEnumConverter`; angka enum tidak pernah dikirim ke client.

Detail kontrak API ada di [docs/API.md](docs/API.md), skema database di [docs/DATABASE.md](docs/DATABASE.md), dan progres pengembangan di [docs/ROADMAP.md](docs/ROADMAP.md).

---

## Lisensi

MIT
