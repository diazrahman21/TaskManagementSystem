# Roadmap

Status implementasi proyek berdasarkan fase pada `TaskManagementSystem.md`.

## Fase 1 — Fondasi ✅

- [x] Solution + 4 project source + 2 project test, referensi antar-layer
- [x] Entity (`BaseEntity`, `TaskItem`, `Category`) dan enum status/priority
- [x] `AppDbContext`, EF configuration, index, FK `ON DELETE SET NULL`
- [x] Migration awal `InitialCreate` + model snapshot
- [x] Middleware error handling (ProblemDetails), Swagger, CORS
- [x] Serilog, `/health`, konfigurasi environment

## Fase 2 — Backend Inti ✅

- [x] Category CRUD (repository, service, controller, validator, aturan konflik)
- [x] Task CRUD + `PATCH /tasks/{id}/status`
- [x] `CompletedAt` otomatis mengikuti status
- [x] Search, filter status/priority/kategori/due range/overdue
- [x] Sorting multi-kolom dan pagination server-side
- [x] Endpoint `/dashboard/stats`
- [x] Unit test service, dashboard, validator
- [x] Integration test endpoint tasks, categories, dashboard (InMemory)

## Fase 3 — Frontend ✅

- [x] Vite + TypeScript + Tailwind + React Router + TanStack Query
- [x] Axios client + normalisasi ProblemDetails + toast
- [x] Layout responsif (sidebar + navbar + mobile drawer)
- [x] Halaman Categories: list, tambah, edit, hapus dengan konfirmasi
- [x] Halaman Tasks: tabel, quick status change, form modal create/edit
- [x] Search debounce 400 ms dan filter tersimpan di URL query string
- [x] Sorting kolom, pagination, page size
- [x] Halaman Dashboard: kartu statistik, grafik status & prioritas, tren 7 hari, daftar overdue
- [x] Halaman 404

## Fase 4 — Polishing ✅

- [x] Loading state, empty state, error state, toast notifikasi
- [x] Validasi Zod + pemetaan error API ke field form
- [x] Badge status/prioritas, penanda overdue
- [x] Responsif mobile (drawer, grid adaptif, tabel scroll horizontal)
- [x] Dockerfile backend & frontend + nginx + `docker-compose.yml`
- [x] GitHub Actions CI (build + test backend, typecheck + build frontend)
- [x] Dokumentasi `README.md`, `docs/API.md`, `docs/DATABASE.md`, `docs/ROADMAP.md`

---

## Catatan Teknis

- Target framework memakai **.NET 10** (bukan .NET 8) mengikuti runtime yang tersedia di lingkungan pengembangan; seluruh dependency EF Core/Npgsql juga versi 10.
- Mapping entity → DTO dilakukan manual (`MappingProfile`) tanpa AutoMapper.
- Waktu diinjeksi melalui `TimeProvider` agar test statistik/overdue deterministik.
- Provider database dapat diganti ke InMemory lewat konfigurasi untuk integration test.

---

## Ide Pengembangan Lanjutan

- [ ] Autentikasi JWT + ASP.NET Core Identity (task per user)
- [ ] Subtask/checklist, label/tag, lampiran file
- [ ] Notifikasi deadline (email / SignalR)
- [ ] Tampilan Kanban dengan drag & drop
- [ ] Export CSV/Excel
- [ ] Soft delete dan audit log
- [ ] Rate limiting dan API versioning
- [ ] Frontend test (Vitest + React Testing Library)
- [ ] Functional unique index `lower("Name")` untuk kategori
- [ ] Observability production (OpenTelemetry, health check database)
- [ ] Deployment pipeline (container registry + staging/production)
