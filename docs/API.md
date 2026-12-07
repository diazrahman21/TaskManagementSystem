# API Reference

Base URL development: `http://localhost:5080/api`

- Swagger UI: `http://localhost:5080/swagger`
- Health check: `GET http://localhost:5080/health`
- Semua request/response menggunakan `application/json`.
- Nama properti JSON memakai **camelCase**.
- Enum dikirim sebagai **string**: `Todo`, `InProgress`, `Completed`, `Low`, `Medium`, `High`.
- Tanggal memakai **ISO 8601 UTC**, contoh `2026-11-20T00:00:00Z`.
- Error memakai **RFC 7807 ProblemDetails** (`application/problem+json`).

---

## Menguji API melalui Swagger UI

### Menjalankan API

Pastikan PostgreSQL berjalan, database `taskmanagement` sudah dibuat, dan connection string memakai password PostgreSQL yang benar. Jangan menyimpan password asli di repository.

Dari root repository, simpan password PostgreSQL secara lokal di .NET User Secrets. Proyek API sudah memiliki `UserSecretsId`; password dimasukkan melalui prompt tersembunyi dan tidak perlu ditulis ke file repository:

```powershell
$securePassword = Read-Host "Password PostgreSQL untuk user postgres" -AsSecureString
$plainPassword = [System.Net.NetworkCredential]::new("", $securePassword).Password
$connectionString = "Host=localhost;Port=5432;Database=taskmanagement;Username=postgres;Password=$plainPassword"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" $connectionString --project .\backend\src\TaskManagement.Api\TaskManagement.Api.csproj
Remove-Variable securePassword, plainPassword, connectionString

dotnet run --project .\backend\src\TaskManagement.Api\TaskManagement.Api.csproj --launch-profile https
```

Pastikan database `taskmanagement` sudah dibuat di PostgreSQL. Jika belum, buat melalui pgAdmin atau `createdb -h localhost -p 5432 -U postgres -W taskmanagement`. Setelah API berhasil berjalan, buka:

- HTTPS: <https://localhost:5001/swagger>
- HTTP: <http://localhost:5080/swagger>

Jika browser menolak sertifikat development, jalankan `dotnet dev-certs https --trust`. Jika aplikasi gagal saat startup dengan `28P01: password authentication failed`, periksa connection string; Swagger belum bisa digunakan sampai koneksi database berhasil.

### Alur uji yang direkomendasikan

Di Swagger UI, buka endpoint, pilih **Try it out**, isi parameter atau request body, lalu tekan **Execute**. Swagger tidak mengganti placeholder secara otomatis: untuk field `id` atau `categoryId`, salin UUID dari response sebelumnya dan tempelkan sebagai nilai string.

1. **Pastikan API tersedia** — `GET /health`. Hasil sukses: `200`, body `{"status":"ok"}`.
2. **Lihat kategori yang tersedia** — `GET /api/categories`. Hasil sukses: `200`. Jika daftar kosong, lanjutkan membuat kategori.
3. **Buat kategori** — `POST /api/categories`, lalu tekan **Execute**:

   ```json
   {
     "name": "Uji Swagger",
     "color": "#3B82F6"
   }
   ```

   Hasil sukses: `201 Created`. Salin nilai `id` dari response. Jika nama tersebut sudah ada, pakai nama lain karena nama kategori harus unik.

4. **Baca kategori berdasarkan ID (opsional)** — `GET /api/categories/{id}`. Masukkan UUID kategori dari langkah 3; hasil sukses `200 OK`.
5. **Perbarui kategori (opsional)** — `PUT /api/categories/{id}`. Masukkan UUID yang sama dan kirim seluruh body:

   ```json
   {
     "name": "Uji Swagger Diperbarui",
     "color": "#10B981"
   }
   ```

   Hasil sukses: `200 OK`. Gunakan nama yang belum dipakai kategori lain.
6. **Buat tugas** — `POST /api/tasks`. Request berikut valid tanpa kategori:

   ```json
   {
     "title": "Coba API dari Swagger",
     "description": "Tugas uji integrasi",
     "priority": "High"
   }
   ```

   Hasil sukses: `201 Created`. Salin `id` tugas dari response. Jika tugas harus masuk kategori dari langkah 3, tambahkan `"categoryId": "UUID_DARI_RESPONSE_KATEGORI"` dan ganti nilainya dengan UUID sebenarnya. `dueDate` boleh tidak disertakan; jika diisi, gunakan tanggal hari ini atau tanggal mendatang dalam format ISO 8601, misalnya `2030-01-15T00:00:00Z`.

7. **Periksa hasil**:
   - `GET /api/tasks` — `200 OK`, daftar tugas berpaginasi.
   - `GET /api/tasks/{id}` — masukkan ID tugas dari langkah 6; hasil `200 OK`.
   - `GET /api/dashboard/stats` — `200 OK`, statistik ikut mencerminkan tugas yang baru dibuat.
8. **Perbarui tugas** — `PUT /api/tasks/{id}`. Gunakan UUID task dari langkah 6. Kirim seluruh data yang ingin dipertahankan, bukan hanya field yang berubah:

   ```json
   {
     "title": "Coba API dari Swagger - diperbarui",
     "description": "Detail tugas setelah update",
     "priority": "Medium",
     "categoryId": null,
     "status": "InProgress"
   }
   ```

   Hasil sukses: `200 OK`. Jika task memakai kategori, kirim kembali `categoryId` yang sama. API memvalidasi kategori tersebut dan mengembalikan task dengan kategori terkait.
9. **Ubah status tugas** — `PATCH /api/tasks/{id}/status`, masukkan ID tugas dan body:

   ```json
   {
     "status": "Completed"
   }
   ```

   Hasil sukses: `200 OK`. Enum harus memakai ejaan yang tersedia, seperti `Todo`, `InProgress`, `Completed`, `Low`, `Medium`, atau `High`.
10. **Hapus data uji (opsional)** — hapus tugas dengan `DELETE /api/tasks/{id}` (hasil `204`). Setelah tugas dihapus, kategori uji bisa dihapus dengan `DELETE /api/categories/{id}` (hasil `204`). Kategori yang masih digunakan tugas memang menolak penghapusan dengan `409 Conflict`.

### Hasil hit langsung

Alur Swagger/API sudah diuji langsung pada `http://localhost:5080` dengan database InMemory berisi data contoh. Swagger UI dan health check merespons `200`. Request kategori berhasil (`POST 201`, `GET 200`, `PUT 200`); request task berkategori berhasil (`POST 201`, `GET 200`, pencarian `200`, `PUT 200`, `PATCH 200`); dashboard merespons `200`; penghapusan task dan kategori masing-masing merespons `204`.

Contoh hasil dari hit tersebut:

- Kategori dibuat: `201 Created`, ID `d3d1d489-732c-4348-b0df-4a1998d9ae39`; dibaca dan diperbarui dengan `200 OK`.
- Task dibuat: `201 Created`, ID `7d06f032-96a9-4526-b6e7-ac272dd5c9a9`; response menunjukkan status awal `Todo`, prioritas `High`, dan kategori `Swagger-Guide-100229-Updated`.
- `PUT` task merespons `200 OK` dengan status `InProgress` dan kategori tetap terhubung. `PATCH` berikutnya merespons `200 OK` dengan status `Completed` dan `completedAt` terisi.
- Dashboard merespons `200 OK`; selama task uji masih ada, `totalTasks` menjadi `13`.
- Data uji kemudian dihapus: task `204 No Content`, kategori `204 No Content`.

Pengujian update task memastikan kategori tetap terhubung setelah `PUT`. ID di atas hanya mencatat hasil run; data uji sudah dihapus, jadi jangan gunakan ID tersebut lagi. Gunakan ID baru dari response Anda sendiri. Pengujian ini memakai InMemory, sehingga tidak mengubah atau menyimpan data ke PostgreSQL.

### Membaca hasil request

Swagger menampilkan **Server response** setelah tombol **Execute** ditekan. Kode sukses yang umum:

| Operasi | Hasil |
|---------|-------|
| Membaca daftar/detail atau statistik | `200 OK` |
| Membuat tugas/kategori | `201 Created` |
| Menghapus data | `204 No Content` |

Jika mendapat `400`, periksa validasi request (judul tugas minimal 3 karakter, format enum benar, warna kategori format `#RRGGBB`). `404` berarti ID tidak ditemukan, sedangkan `409` biasanya berarti nama kategori duplikat atau kategori masih dipakai tugas. Error response menyediakan `detail`/`errors` dan `traceId` untuk membantu diagnosis.

---

## Ringkasan Endpoint

| Method | Endpoint | Deskripsi |
|--------|----------|-----------|
| GET | `/tasks` | Daftar tugas (search, filter, sort, paging) |
| GET | `/tasks/{id}` | Detail tugas |
| POST | `/tasks` | Buat tugas |
| PUT | `/tasks/{id}` | Update seluruh data tugas |
| PATCH | `/tasks/{id}/status` | Ubah status saja |
| DELETE | `/tasks/{id}` | Hapus tugas |
| GET | `/categories` | Daftar kategori + jumlah tugas |
| GET | `/categories/{id}` | Detail kategori |
| POST | `/categories` | Buat kategori |
| PUT | `/categories/{id}` | Update kategori |
| DELETE | `/categories/{id}` | Hapus kategori (409 jika masih dipakai) |
| GET | `/dashboard/stats` | Statistik dashboard |
| GET | `/health` | Health check |

---

## Tasks

### `GET /tasks`

Query parameters:

| Param | Tipe | Default | Keterangan |
|-------|------|---------|------------|
| `search` | string | – | Cari pada `title` dan `description` (case-insensitive) |
| `status` | enum | – | `Todo` / `InProgress` / `Completed` |
| `priority` | enum | – | `Low` / `Medium` / `High` |
| `categoryId` | uuid | – | Filter kategori |
| `dueFrom` | date | – | `dueDate >= dueFrom` |
| `dueTo` | date | – | `dueDate <= akhir hari dueTo` |
| `overdueOnly` | bool | `false` | Hanya tugas dengan tanggal due sebelum hari ini (UTC) dan belum selesai |
| `sortBy` | string | `createdAt` | `title`, `status`, `priority`, `dueDate`, `createdAt` |
| `sortDir` | string | `desc` | `asc` / `desc` |
| `page` | int | `1` | Mulai dari 1 |
| `pageSize` | int | `10` | 1–100 |

Contoh:

```http
GET /api/tasks?search=laporan&status=InProgress&priority=High&sortBy=dueDate&sortDir=asc&page=1&pageSize=10
```

Response `200 OK`:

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
      "category": {
        "id": "a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5d",
        "name": "Kerja",
        "color": "#3B82F6",
        "taskCount": 0,
        "createdAt": "2026-11-01T08:00:00Z",
        "updatedAt": null
      },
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

`isOverdue` dihitung server berdasarkan tanggal kalender UTC: tanggal due harus sebelum hari ini dan status bukan `Completed`. Tugas yang due hari ini belum overdue.

### `GET /tasks/{id}`

Response `200 OK` mengembalikan satu objek task. `404 Not Found` jika tidak ada.

### `POST /tasks`

Body:

```json
{
  "title": "Siapkan laporan bulanan",
  "description": "Rekap progres semua project",
  "priority": "High",
  "dueDate": "2026-11-20T00:00:00Z",
  "categoryId": "a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5d"
}
```

Aturan:

- `title` wajib, 3–200 karakter.
- `description` opsional, maksimal 2000 karakter.
- `priority` wajib (default `Medium` bila dihilangkan).
- `dueDate` opsional dan tidak boleh di masa lalu; nilai akan dinormalisasi ke UTC.
- `categoryId` opsional; harus merujuk kategori yang ada.
- Status awal selalu `Todo`.

Response `201 Created` + header `Location: /api/tasks/{id}` berisi task yang dibuat.

### `PUT /tasks/{id}`

Body sama seperti create, ditambah status opsional:

```json
{
  "title": "Siapkan laporan bulanan",
  "description": "Rekap progres semua project",
  "priority": "High",
  "dueDate": "2026-11-20T00:00:00Z",
  "categoryId": null,
  "status": "InProgress"
}
```

Bila `status` diisi `Completed`, `completedAt` di-set. Bila diubah ke status lain, `completedAt` dikosongkan.

### `PATCH /tasks/{id}/status`

```json
{ "status": "Completed" }
```

Response `200 OK` berisi task terbaru. Jika status sama dengan sebelumnya, data dikembalikan tanpa perubahan.

### `DELETE /tasks/{id}`

Response `204 No Content`. `404 Not Found` jika task tidak ada.

---

## Categories

### `GET /categories`

Response `200 OK`:

```json
[
  {
    "id": "a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5d",
    "name": "Kerja",
    "color": "#3B82F6",
    "taskCount": 25,
    "createdAt": "2026-11-01T08:00:00Z",
    "updatedAt": null
  }
]
```

### `POST /categories`

```json
{
  "name": "Belajar",
  "color": "#F59E0B"
}
```

Aturan:

- `name` wajib, maksimal 100 karakter, unik **case-insensitive**.
- `color` opsional, harus hex 6 digit (`#RRGGBB`).

Response `201 Created` + `Location`. Nama duplikat menghasilkan `409 Conflict`.

### `PUT /categories/{id}`

Body sama seperti create. Response `200 OK`. `404` jika tidak ada, `409` jika nama bentrok dengan kategori lain.

### `DELETE /categories/{id}`

Response `204 No Content`.

`409 Conflict` bila kategori masih dipakai tugas:

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.8",
  "title": "Konflik data",
  "status": 409,
  "detail": "Kategori 'Kerja' masih digunakan oleh 25 tugas sehingga tidak dapat dihapus.",
  "instance": "/api/categories/a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5d",
  "traceId": "0HN..."
}
```

---

## Dashboard

### `GET /dashboard/stats`

Response `200 OK`:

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

Catatan:

- `dueTodayCount` dan `dueThisWeekCount` hanya menghitung tugas yang **belum Completed**.
- `dueThisWeekCount` = due date dalam 7 hari mulai hari ini (inklusif hari ini).
- `completionRate` = `completed / totalTasks * 100`, dibulatkan 2 desimal; `0` bila belum ada task.
- `completedLast7Days` selalu berisi 7 entri berurutan (UTC), termasuk tanggal dengan count `0`.
- `byCategory` hanya berisi kategori yang memiliki tugas, ditambah entri `"Tanpa Kategori"` (`categoryId: null`) bila ada tugas tanpa kategori.

---

## Format Error

Contoh validasi `400 Bad Request`:

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Validation failed",
  "status": 400,
  "detail": "Satu atau lebih validasi gagal.",
  "instance": "/api/tasks",
  "traceId": "0HN...",
  "errors": {
    "title": ["Title harus 3-200 karakter."],
    "dueDate": ["Due date tidak boleh di masa lalu."]
  }
}
```

| Status | Penggunaan |
|--------|------------|
| `200` | OK |
| `201` | Created (+ header `Location`) |
| `204` | No Content (delete sukses) |
| `400` | Validasi / query tidak valid |
| `404` | Data tidak ditemukan |
| `409` | Nama kategori duplikat atau kategori masih dipakai |
| `500` | Error tidak terduga |

---

## Contoh cURL

```bash
# Daftar tugas
curl "http://localhost:5080/api/tasks?status=Todo&page=1&pageSize=5"

# Buat tugas
curl -X POST http://localhost:5080/api/tasks \
  -H "Content-Type: application/json" \
  -d '{"title":"Review PR","description":"Cek endpoint laporan","priority":"High","dueDate":"2026-11-20T00:00:00Z"}'

# Ubah status
curl -X PATCH http://localhost:5080/api/tasks/3f2b1c6e-8a4d-4c1f-9d2e-1a2b3c4d5e6f/status \
  -H "Content-Type: application/json" \
  -d '{"status":"Completed"}'

# Statistik dashboard
curl http://localhost:5080/api/dashboard/stats
```
