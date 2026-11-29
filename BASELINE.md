# BASELINE SPECIFICATION — PROYEK WORKSHOP GEN-AI UNTUK GAME

- **Tanggal Penguncian Baseline:** 12 Oktober 2026 (08:14 WIB)
- **Konsep Awal (Baseline):** *Cyberpunk Glitch Escape* (kemudian mengalami pivot lore & aset visual pada tahap integrasi menjadi *Forest Run: Blade of the Knight*)
- **Genre:** 2D Side-Scrolling Auto-Runner Action Platformer
- **Game Engine:** Unity 2022.3.62f2 (C#)
- **Target Platform:** Windows Executable (Win64)
- **Referensi Sesi Ideasi Awal:** https://share.gemini.google/rNR5V2Az2maA (`https://share.gemini.google/eRrBGhSjNozf`)

---

## 1. Konsep Inti & Core Gameplay Loop
Permainan bergenre *2D side-scrolling auto-runner action platformer* yang menggabungkan mekanik pergerakan otomatis ke kanan ala *Geometry Dash* dengan sistem pertarungan jarak dekat (*melee slash attack*).

1. **Core Loop:** Karakter berlari otomatis ke arah kanan tanpa henti -> melompati rintangan/jurang tepat waktu (`Space` / Klik Kiri) -> menebas musuh yang menghalangi jalur (`K` / Klik Kanan) untuk memperoleh poin skor -> bertahan hidup mencapai titik akhir level.
2. **Tujuan Pemain:** Mencapai objek garis akhir (*Finish*) dengan perolehan skor setinggi mungkin dari jumlah musuh yang berhasil ditebas dalam sesedikit mungkin percobaan (*Attempt*).
3. **Kondisi Menang (Win Condition):** Karakter berhasil menyentuh *trigger collider* ber-tag `Finish` di ujung level.
4. **Kondisi Kalah (Lose Condition):** Karakter menyentuh musuh aktif atau terjatuh ke jurang (*DeathZone*), yang langsung memicu *instant respawn* ke posisi awal level dan me-reset skor ke `0`.

## 2. Daftar Fitur Target (MVP)
- **F1 (Must):** Pergerakan Auto-Runner, Lompat (*Ground Check*), & *Instant Respawn*.
- **F2 (Must):** Mekanik Pertarungan Tebasan (*Slash Attack*) & Sistem Skor (`GameManager`).
- **F3 (Must):** Sistem Musuh Penghalang (*Enemy Hazard*) yang mematikan saat disentuh dan hancur saat ditebas.
- **F4 (Must):** Lingkungan *Parallax Multi-Layer* (*Infinite Horizontal Tiling*) & Level Platformer Modular dengan titik `Finish`.
- **F5 (Should):** Sistem Animasi Karakter Berbasis Kode (`Run`, `Jump`, `Slash`) via `Animator.Play()`.
- **F6 (Should):** Sistem Audio (*BGM Manager* persisten & SFX aksi) serta Antarmuka HUD / *Main Menu*.
