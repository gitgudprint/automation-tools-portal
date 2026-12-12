## Automation Tools Portal, Milestone Integrasi Full-Stack
IF133 Pemrograman .NET, kelas B Eksekutif
Tugas 5, Presentasi Milestone Integrasi Full-Stack

Muhammad Elbra Herlambang
1003250036

## Project Overview
Portal untuk mengumpulkan tools otomasi kantor di satu tempat, misalnya upload biaya training, rekap mandays, register dokumen, dan scan boarding pass. Konsepnya diambil dari portal automation tools berbasis Laravel yang pernah saya kerjakan, lalu dibuat ulang dengan ASP.NET Core dan Angular.

Ada dua jenis pengguna:
Admin mendaftarkan tool (nama, kategori, URL, urutan, status aktif) dan mengatur siapa saja yang boleh memakainya.
User biasa login lalu cuma melihat tool aktif yang aksesnya sudah diberikan admin.

Tool-nya sendiri berupa aplikasi terpisah. Portal menyimpan data tool dan hak aksesnya, lalu mengarahkan user ke URL tool tersebut.

Use case end-to-end yang sudah jalan: login, admin menambah tool, admin memberi akses ke user, user melihat tool di dashboard, admin mengubah dan menghapus tool, admin mencabut akses.

## Architecture

    Browser (Angular, localhost:4200)
        |  HTTP + JSON, header Authorization: Bearer <token>
        v
    ASP.NET Core Web API (localhost:5139)
        AuthController, ToolsController -> DTO + validasi -> EF Core
        |
        v
    SQLite (app.db)

Frontend ada di folder frontend, backend di folder backend.

Frontend memanggil API lewat AuthService dan ToolService. authInterceptor menempelkan token ke setiap request. Kalau backend membalas 401, sesi dihapus dan user dibawa ke halaman login. authGuard menahan semua halaman portal sebelum login, adminGuard menahan halaman tambah dan edit tool untuk user biasa.

Backend memvalidasi request lewat DTO, menyimpan data lewat EF Core ke SQLite, dan membalas error dalam format ProblemDetails.

Model data:

    Users:            Id, Username (unik), PasswordHash, Role (Admin/User), CreatedAt
    AutomationTools:  Id, Name, Description, Category, Url, SortOrder, IsActive
    ToolAccesses:     Id, ToolId -> AutomationTools, UserId -> Users, GrantedAt
                      pasangan ToolId dan UserId unik

ToolAccesses menghubungkan user dan tool (many-to-many). Kalau tool atau user dihapus, hak aksesnya ikut terhapus. Tabel ini mirip tabel menus dan role_menu di versi Laravel.

## Prerequisites
.NET SDK 10
Node.js 22.12 atau lebih baru, npm
Angular CLI 21 (sudah ada di devDependencies, cukup pakai npx ng)

## Run Backend
Kunci JWT dan akun admin tidak ditulis di appsettings, jadi diisi dulu lewat user-secrets. Cukup sekali saja.

    cd backend
    dotnet user-secrets set "Jwt:Key" "isi teks acak minimal 32 karakter" --project AutomationPortalApi
    dotnet user-secrets set "SeedAdmin:Username" "admin" --project AutomationPortalApi
    dotnet user-secrets set "SeedAdmin:Password" "isi password admin" --project AutomationPortalApi

Lalu jalankan:

    dotnet run --project AutomationPortalApi --launch-profile http

API jalan di http://localhost:5139, Swagger di http://localhost:5139/swagger. Waktu start di Development, migrasi database, akun admin, dan 5 contoh tool dibuat otomatis.

## Run Frontend
Buka terminal lain. Backend harus sudah jalan.

    cd frontend
    npm install
    npx ng serve

Buka http://localhost:4200

Alamat API ada di frontend/src/environments/environment.ts. Origin http://localhost:4200 sudah masuk Cors:AllowedOrigins di backend/AutomationPortalApi/appsettings.Development.json.

## API / Auth

    POST   /api/auth/register                 201 400 409
    POST   /api/auth/login                    200 400 401
    GET    /api/tools                         200 401        admin: semua, user: tool aktif yang boleh dia pakai
    GET    /api/tools/{id}                    200 401 403 404
    POST   /api/tools                         201 400 401 403      admin
    PUT    /api/tools/{id}                    200 400 401 403 404  admin
    DELETE /api/tools/{id}                    204 401 403 404      admin
    GET    /api/tools/{id}/access             200 401 403 404      admin
    POST   /api/tools/{id}/access             201 400 401 403 404 409  admin
    DELETE /api/tools/{id}/access/{userId}    204 401 403 404      admin

Body tool:

    {
      "name": "Generate Sertifikat",
      "description": "Membuat sertifikat PDF dari daftar peserta.",
      "category": "Training",
      "url": "https://example.com/tools/sertifikat",
      "sortOrder": 3,
      "isActive": true
    }

Body beri akses:

    { "username": "usertest1" }

Aturan validasi: name 3 sampai 100 karakter, category wajib, url wajib dan harus diawali http:// atau https://, sortOrder 0 sampai 999.

Login mengembalikan accessToken (JWT, berlaku 60 menit), username, dan role. Frontend menyimpannya di localStorage dan mengirim token di header Authorization. Id user dan role ada di dalam token. Dengan itu backend menolak aksi admin dari user biasa (403) dan menyaring daftar tool sesuai hak akses.

Daftar akun lewat register selalu mendapat role User. Akun admin cuma dibuat dari SeedAdmin di user-secrets.

## Testing
Uji API pakai docs/uji-api.sh (bash + curl, butuh node untuk membaca JSON). Jalankan di database baru supaya register usertest1 belum ada:

    ADMIN_PASSWORD=<password admin> bash docs/uji-api.sh

Hasil 12 Desember 2026: 25 skenario lulus, 0 gagal. Yang dicek antara lain 401 tanpa token dan token rusak, 403 waktu user biasa menambah atau menghapus tool, 403 waktu membuka tool yang belum diberi akses, 400 untuk data tidak valid, 404, 409 untuk akses ganda dan username kembar, juga alur beri akses lalu cabut akses.

Uji manual lewat UI di browser, tanggal yang sama:

    buka portal tanpa login                       diarahkan ke /login
    login usertest1 (belum punya akses)           dashboard kosong, ada pesan minta akses ke admin
    usertest1 buka /tools/1                       403, "Kamu belum diberi akses ke tool ini"
    usertest1 buka /tools/new                     dikembalikan ke /tools (adminGuard)
    login admin                                   semua tool tampil per kategori, yang nonaktif diberi label
    tambah tool dengan URL "sertifikat"           400, pesan URL tampil di bawah field
    tambah tool Generate Sertifikat               tersimpan, muncul di kategori Training
    beri akses ke username yang tidak ada         404, "Username 'tidakada' belum terdaftar."
    beri akses ke usertest1                       tersimpan, muncul di daftar hak akses
    ubah urutan tool lalu simpan                  urutan di dashboard berubah
    login usertest1                               tool Generate Sertifikat tampil dan bisa dibuka
    token di localStorage dirusak                 401, sesi dihapus, diarahkan ke login

Build:

    cd frontend
    npx ng build

    cd backend
    dotnet build

Dua-duanya berhasil tanpa warning. dotnet list package --vulnerable juga bersih setelah Microsoft.Bcl.Cryptography dinaikkan ke 10.0.16.

## Known Issues
Belum ada unit test otomatis. Pengujian masih lewat skrip curl dan manual di UI.
URL tool di data contoh masih example.com karena aplikasi tool-nya belum dideploy.
Token disimpan di localStorage. Untuk tugas ini cukup, tapi kalau ada celah XSS token bisa terbaca.
Hak akses diberikan per user satu per satu, belum bisa per grup atau per role.
Belum ada refresh token, jadi setelah 60 menit user harus login lagi.

## Next Milestone
Unit test untuk ToolsController dan komponen Angular.
Pemberian akses per grup supaya admin tidak perlu memberi akses satu per satu.
Pencarian tool dan pencatatan riwayat pemakaian tool.
Menyambungkan portal ke tool yang sebenarnya dan deploy.


# README INI DIBUAT DENGAN BANTUAN CLAUDE ULTRA 4jt