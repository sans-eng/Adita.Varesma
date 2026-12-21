# Varesma

### Villa Athaland Resident Management

# Adita.Varesma

Aplikasi web *self-hosted* untuk manajemen lingkungan RT/RW yang mencakup pengelolaan data warga, rumah, kartu keluarga, administrasi persuratan, tagihan/iuran, inventaris aset, siskamling, pengaduan, polling, dan aktivitas komunitas.

## ✨ Fitur Utama

* **Manajemen Warga & Rumah Tangga** — Pendataan warga (*resident*), rumah (*house*), dan hubungan kepala keluarga/rumah tangga (*household*).
* **Administrasi Persuratan** — Pembuatan, pengelolaan, dan pengarsipan surat pengantar/administrasi RT/RW (`Operations.Letters`).
* **Tagihan & Iuran (*Billing*)** — Pencatatan tagihan rutin dan status pembayaran warga.
* **Manajemen Inventaris (*Inventory*)** — Pendataan aset dan barang milik lingkungan RT/RW (seperti tenda, kursi, sound system), pelacakan kondisi, serta pencatatan peminjaman/pengembalian oleh warga.
* **Siskamling / Jadwal Ronda** — Pengaturan jadwal jaga ronda warga, presensi kehadiran, dan catatan keamanan lingkungan.
* **Pengaduan & Aspirasi Warga** — Saluran pelaporan keluhan atau masalah lingkungan (seperti lampu jalan mati, sampah, keamanan) lengkap dengan pelacakan status penanganan.
* **Polling & Voting Lingkungan** — Pembuatan jajak pendapat atau voting secara transparan untuk pengambilan keputusan bersama warga RT/RW.
* **Manajemen Komunitas** — Pengelolaan operasional dan informasi lingkungan RT/RW secara terpusat.
* **Progressive Web App (PWA)** — Dapat diinstal langsung di perangkat *mobile* maupun *desktop* dengan pengalaman seperti aplikasi *native*.
* **Web Push Notification** — Pemberitahuan *real-time* untuk status pengajuan surat, pengingat jatuh tempo iuran, peminjaman inventaris, jadwal siskamling, tindak lanjut pengaduan, polling baru, dan pengumuman penting lingkungan.

## 🛠️ Tech Stack & Arsitektur

* **Runtime:** .NET 11
* **Backend & Web:** ASP.NET Core
* **Arsitektur:** Clean Architecture & CQRS
* **Messaging / Handler:** MediatR
* **Validasi:** FluentValidation
* **ORM:** Entity Framework Core (EF Core)
* **Web Capabilities:** PWA (Service Worker & Web Manifest) & Web Push API (VAPID)
* **Deployment:** Self-hosted

## 📁 Struktur Solusi (Clean Architecture)

```text
Adita.Varesma/
├── src/
│   ├── Adita.Varesma.Domain/          # Entity, Value Objects, Domain Rules (100% Done)
│   ├── Adita.Varesma.Application/     # CQRS (Commands/Queries), Validators, Operations (In Progress)
│   ├── Adita.Varesma.Infrastructure/  # EF Core, Persistence, Push Notification & External Services
│   └── Adita.Varesma                  # ASP.NET Core UI, PWA Manifest/Service Worker & Entry Point
└── README.md
```

## 🚀 Memulai (Local Development)

1. **Clone repository:**
   ```bash
   git clone https://github.com/username/Adita.Varesma.git
   cd Adita.Varesma
   ```

## 🗺️ Roadmap Fitur

### Fase 1 — Fondasi & Data Master
* [x] **Domain Layer** — Entities, Value Objects, dan Domain Rules
* [ ] **Application Layer *(In Progress)*** — CQRS (Commands/Queries), MediatR, FluentValidation, & Operations
* [ ] Setup Infrastructure Layer (EF Core & Persistence)
* [ ] CRUD Data Rumah, Rumah Tangga (KK), dan Warga
* [ ] Autentikasi & otorisasi berbasis peran (Pengurus RT/RW vs Warga)

### Fase 2 — Keuangan & Iuran (*Finance / Billing*)
* [ ] Pembuatan tagihan iuran bulanan otomatis
* [ ] Pencatatan pembayaran & bukti bayar
* [ ] Laporan kas & rekap tunggakan per rumah

### Fase 3 — Administrasi, Operasional & Inventaris
* [ ] Modul Persuratan (`Operations.Letters`): pengajuan, persetujuan, dan generate PDF surat
* [ ] Penomoran surat otomatis
* [ ] **Modul Inventaris (*Inventory*):** pendataan aset/barang RT/RW, status kondisi barang, serta alur peminjaman & pengembalian
* [ ] Audit log aktivitas pengurus

### Fase 4 — Portal Warga, Komunitas, PWA & Notifikasi
* [ ] Dashboard mandiri untuk warga (cek status surat, riwayat iuran, & ketersediaan inventaris)
* [ ] Pengumuman lingkungan & agenda kegiatan
* [ ] **Siskamling:** jadwal ronda bergilir, presensi jaga, & log laporan keamanan
* [ ] **Pengaduan Warga:** tiket laporan keluhan, lampiran foto, & status tindak lanjut oleh pengurus
* [ ] **Polling & Voting:** pembuatan jajak pendapat warga & rekapitulasi hasil secara *real-time*
* [ ] **Dukungan PWA (*Progressive Web App*):** Web App Manifest, Service Worker, *offline fallback*, dan dukungan *install to home screen*
* [ ] **Web Push Notification:** Integrasi Push API (VAPID) untuk notifikasi *real-time* (status surat, jatuh tempo iuran, pengingat pengembalian inventaris, jadwal ronda, update pengaduan, polling baru, & pengumuman RT/RW)