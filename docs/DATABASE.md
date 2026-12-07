# Database

Database utama: **PostgreSQL 16**. Akses data memakai EF Core 10 + Npgsql.

```text
Categories 1 ────────── * Tasks
                    CategoryId (nullable, ON DELETE SET NULL)
```

---

## Tabel `Categories`

| Kolom | Tipe | Constraint |
|-------|------|-----------|
| `Id` | `uuid` | PK |
| `Name` | `varchar(100)` | NOT NULL, UNIQUE (`IX_Categories_Name`) |
| `Color` | `varchar(7)` | NULL, format `#RRGGBB` divalidasi di application layer |
| `CreatedAt` | `timestamptz` | NOT NULL |
| `UpdatedAt` | `timestamptz` | NULL |

## Tabel `Tasks`

| Kolom | Tipe | Constraint |
|-------|------|-----------|
| `Id` | `uuid` | PK |
| `Title` | `varchar(200)` | NOT NULL |
| `Description` | `varchar(2000)` | NULL |
| `Status` | `integer` | NOT NULL, default `0` (`Todo`) |
| `Priority` | `integer` | NOT NULL, default `1` (`Medium`) |
| `DueDate` | `timestamptz` | NULL |
| `CompletedAt` | `timestamptz` | NULL |
| `CategoryId` | `uuid` | NULL, FK → `Categories(Id)` ON DELETE SET NULL |
| `CreatedAt` | `timestamptz` | NOT NULL |
| `UpdatedAt` | `timestamptz` | NULL |

### Index

| Index | Tabel | Kolom | Keterangan |
|-------|-------|-------|------------|
| `IX_Categories_Name` | Categories | `Name` | UNIQUE |
| `IX_Tasks_Status` | Tasks | `Status` | Filter status |
| `IX_Tasks_Priority` | Tasks | `Priority` | Filter prioritas |
| `IX_Tasks_DueDate` | Tasks | `DueDate` | Filter/sort due date |
| `IX_Tasks_CategoryId` | Tasks | `CategoryId` | Filter kategori + FK |

---

## Aturan Data

- Semua timestamp disimpan dalam **UTC**. Npgsql memetakan `DateTime` ke `timestamp with time zone`.
- `Status` dan `Priority` disimpan sebagai integer enum:
  - Status: `Todo = 0`, `InProgress = 1`, `Completed = 2`
  - Priority: `Low = 0`, `Medium = 1`, `High = 2`
- Saat status diubah menjadi `Completed`, `CompletedAt` diisi waktu sekarang (tidak menimpa nilai lama bila sudah ada). Saat status berubah ke selain `Completed`, `CompletedAt` dikosongkan.
- `UpdatedAt` diisi otomatis oleh `AppDbContext.SaveChanges` saat entity berubah.
- Overdue **tidak disimpan** di database; nilainya dihitung saat mapping DTO (`DueDate < now && Status != Completed`).
- FK memakai `ON DELETE SET NULL`, tetapi service kategori menolak penghapusan (409) bila masih ada tugas. Constraint database menjadi pengaman terakhir.
- Nama kategori unik secara case-insensitive melalui pengecekan service (`ExistsByNameAsync`). Untuk penegakan penuh di database, pertimbangkan functional index `lower("Name")` pada deployment yang membutuhkan jaminan race-condition.

---

## Migration

Migration awal tersedia di:

```text
backend/src/TaskManagement.Infrastructure/Persistence/Migrations/
├── 20261113160000_InitialCreate.cs
├── 20261113160000_InitialCreate.Designer.cs
└── AppDbContextModelSnapshot.cs
```

Perintah umum:

```bash
# Terapkan migration
dotnet ef database update \
  --project backend/src/TaskManagement.Infrastructure \
  --startup-project backend/src/TaskManagement.Api

# Tambah migration baru setelah mengubah entity/configuration
dotnet ef migrations add NamaMigration \
  --project backend/src/TaskManagement.Infrastructure \
  --startup-project backend/src/TaskManagement.Api \
  --output-dir Persistence/Migrations

# Rollback ke migration tertentu
dotnet ef database update NamaMigration \
  --project backend/src/TaskManagement.Infrastructure \
  --startup-project backend/src/TaskManagement.Api

# Hapus migration terakhir yang belum diterapkan
dotnet ef migrations remove \
  --project backend/src/TaskManagement.Infrastructure \
  --startup-project backend/src/TaskManagement.Api
```

`AppDbContext` menerapkan konfigurasi dari assembly Infrastructure (`ApplyConfigurationsFromAssembly`), sehingga entity configuration baru otomatis terbaca.

### Penerapan otomatis

Saat `Seed:Enabled=true`, `DbSeeder.SeedAsync` memanggil `Database.MigrateAsync()` untuk provider relasional sebelum mengisi data contoh. Di production, pertimbangkan menjalankan migration sebagai langkah deployment terpisah dan menonaktifkan seeding.

---

## Seeder

Data contoh dibuat hanya jika tabel `Categories` masih kosong:

- 3 kategori: **Kerja** (`#3B82F6`), **Pribadi** (`#10B981`), **Belajar** (`#F59E0B`).
- 12 tugas dengan variasi status, prioritas, due date, dan kategori (termasuk satu tugas tanpa kategori).

Nonaktifkan:

```bash
export Seed__Enabled=false
```

---

## Provider Lain / In-Memory

`Database:Provider` dibaca saat `DbContext` dibuat:

```bash
# PostgreSQL (default)
export Database__Provider=PostgreSQL
export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=taskmanagement;Username=postgres;Password=<password>"

# InMemory (integration test)
export Database__Provider=InMemory
export Database__InMemoryName=TaskManagementDb
export Seed__Enabled=false
```

Untuk development lokal, simpan connection string di .NET User Secrets, bukan di file konfigurasi yang di-commit. Proyek API sudah memiliki `UserSecretsId`:

```powershell
$securePassword = Read-Host "Password PostgreSQL untuk user postgres" -AsSecureString
$plainPassword = [System.Net.NetworkCredential]::new("", $securePassword).Password
$connectionString = "Host=localhost;Port=5432;Database=taskmanagement;Username=postgres;Password=$plainPassword"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" $connectionString --project .\backend\src\TaskManagement.Api\TaskManagement.Api.csproj
Remove-Variable securePassword, plainPassword, connectionString
```

Database `taskmanagement` harus sudah dibuat di PostgreSQL sebelum aplikasi dijalankan. Saat `Seed:Enabled=true`, aplikasi menerapkan migration dan seed data ketika startup berhasil tersambung.

Integration test memakai InMemory sehingga tidak memerlukan PostgreSQL. Untuk mengganti ke SQL Server, tambahkan package provider dan ubah cabang `UseNpgsql` di `Infrastructure/DependencyInjection.cs`, lalu buat migration baru.

---

## Backup & Reset

```bash
# Backup
docker exec taskmanagement-db pg_dump -U postgres taskmanagement > backup.sql

# Restore
docker exec -i taskmanagement-db psql -U postgres -d taskmanagement < backup.sql

# Reset total (hapus volume)
docker compose down -v
docker compose up -d db
```
