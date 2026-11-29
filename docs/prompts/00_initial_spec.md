# 00 — Initial Specification & Verbatim First Prompts

Dokumen ini merekam instruksi awal (*baseline prompt*) yang diberikan kepada model AI pada awal pengerjaan proyek (11–12 Oktober 2026), baik untuk perancangan mekanik inti di Unity maupun ideasi lore dan aset awal di Gemini.

---

## A. Prompt Awal Ideasi Konsep, Lore, & Aset (Google Gemini — 12 Oktober 2026, 08:14 WIB)
**Tautan Arsip Publik:** https://share.gemini.google/rNR5V2Az2maA (`https://share.gemini.google/eRrBGhSjNozf`)

### Prompt 1 (Ideasi Konsep & Lore Auto-Runner + Attack)
```text
aku lagi bikin game yang mekaniknya mirip dengan geometry dash platform yang selalu ke kanan tapi aku ingin menambahkan attack. jadi obstacle tidak hanya dinding tetapi juga ada enemy. nah aku butuh saran semacam lore atau background tempat atau cerita untuk menjadi environment dan karakternya.
```

### Prompt 2 (Penetapan Gaya Visual Full 2D Pixel Art Side-View)
```text
aku mau game ini full pixel art nah coba kamu generate gambar yang pilihan nomor 1 cyberpunk glitch escape secara environtment dan karakternya yang ada di dalam environment. ingat game ku itu game platform side view.
```

### Prompt 3–11 (Generasi Aset Awal Full AI — Parallax, Tileset Modular, Karakter, & Musuh)
```text
- buatkan gambar background environmentnya untuk parralax di ingame
- oke sekarang aku butuh platformnya tolong buatkan platformnya modular dimana bisa saya jadikan tiles
- buatkan ulang tapi kali ini saya mau kamu bagi buat semua asetnya itu dipotong persegi ukuran atas bawah kiri kanannya sama semua
- sekarang buatkan karakternya untuk saat ini satu gambar idle saja dulu
- sekarang buatkan enemy dengan pixel art dan kontras yang berbeda dengan environment yang sudah kamu buat sebelumnya.
- oke sekarang aku butuh animasi lari untuk main characternya jadi buatkan animasinya di character sheet dengan total frame cukup 6-12
- oke sekarang aku mau kamu generate gambar character tersebut melompat
- sekarang aku butuh animasi slash tolong generate kan gambar
```

---

## B. Prompt Awal Arsitektur Kode Inti di Unity (Google Antigravity — 11 Oktober 2026, 20:29 WIB)
**ID Sesi Lokal:** `0c2fb8f8-7879-47f3-9470-ad8d67c481b2` (terekam pula di `riwayat_chat.txt`)

### Prompt Kode Pertama (F1 — Auto-Runner Movement & Jump)
```text
aku lagi bikin game 2d platforming nah sekarang aku butuh script untuk movement. Movement yang aku inginkan adalah seperti geometry dash yang playernya selalu mengarah ke kanan dan bisa melompat.
```

### Spesifikasi Arsitektur Dasar yang Dikunci dari Sesi Awal
- **Engine:** Unity `2022.3.62f2` (`Rigidbody2D` menggunakan `rb.velocity`, `Gravity Scale = 3`, `Freeze Rotation Z`).
- **Deteksi Tanah:** `Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer)` agar tidak terjadi *double jump* di udara.
- **Kontrol Utama:** `Space` / Klik Kiri untuk melompat; `K` / Klik Kanan untuk *Slash Attack* (`Physics2D.OverlapCircleAll` pada `attackPoint` terhadap `enemyLayer`).
- **Siklus Menang/Kalah:** Sentuh musuh/jurang memanggil `PlayerMovement.Die()` (teleportasi instan ke `spawnPos` + reset skor); sentuh trigger ber-tag `Finish` memanggil `GameManager.Instance.OnGameWin()`.
