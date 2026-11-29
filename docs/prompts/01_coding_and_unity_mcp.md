# 01 — Arsip Transkrip Prompt: Implementasi Kode, Unity MCP, Pivot Bandit, & UI/VFX

Dokumen ini merangkum prompt modular beserta pemetaan ID Fitur (`F1`–`F6`) dari sesi pengerjaan di **Google Antigravity** pada repositori proyek Unity `Generatif AI`.

---

## Sesi 1: Pembuatan Skrip Inti C# (`0c2fb8f8-7879-47f3-9470-ad8d67c481b2` | 11 Okt – 9 Nov 2026)
*(Salinan lengkap percakapan tersedia pada berkas `riwayat_chat.txt` di akar proyek)*

1. **[F1] Auto-Runner Movement:**
   > `aku lagi bikin game 2d platforming nah sekarang aku butuh script untuk movement. Movement yang aku inginkan adalah seperti geometry dash yang playernya selalu mengarah ke kanan dan bisa melompat.`
2. **[F1 — Debugging Versi Engine]:**
   > `aku ga bisa nambahin scriptnya kira kira kenapa ya di scriptnya pun masih ada problem`
   *(Perbaikan: migrasi `rb.linearVelocity` Unity 6 menjadi `rb.velocity` Unity 2022.3.62f2)*
3. **[F4] Parallax Camera & Infinite Horizontal Tiling:**
   > `saya ingin menambahkan efek paralaks di kamera saya. saya sudah punya assetnya tolong kamu kasih saya setupnya atau kalau dibutuhkan buatkan scriptnya.`
4. **[F3] Enemy Hazard awal:**
   > `aku sekarang ingin menambahkan enemy nah sekarang aku butuh script untuk enemy tersebut. script yang aku inginkan berisi ketika pemain terkena enemy maka dia akan mati. enemy akan memilikit animasi simple dimana dia melayang dan akan naik turun sedikit seperti terlihat sedang mengambang. (animasi yang saya maksud adalah tidak menggunakan animator hanya transform posisi sederhana yang memodifikasi posisi y`
5. **[F1] Instant Respawn ala Geometry Dash:**
   > `oke sekarang buat ketika Die() dipanggil aku mau kayak geometry dash langsung spawn di awal level`
6. **[F2 & F4] Slash Attack, Sistem Skor, & Finish Collider:**
   > `oke terakhir aku mau kita bisa kill enemy dan itu akan menambahkan skor pemain. untuk mekanik kill enemy nya sendiri itu menggunakan mekanik slash biasa dan butuh tombol lain untuk melakukan slash . dan tambahkan collider yang memiliki tag Finish akan menyelesaikan game.`
7. **[F5] Integrasi Animasi Karakter via Code (`Animator.Play`):**
   > `aku sudah menyiapkan 3 animasi untuk character player yaitu 1. Run 2. Jump 3. Slash dengan fungsi masing-masing sesuai namanya. nah karena aku malas aku mau kamu manggil lewat code aja ga perlu animator dan ngatur2 node tolong ya`
8. **[F6] Background Music Manager:**
   > `saya ingin menambahkan audio bgm`

---

## Sesi 2: Integrasi Unity MCP Server (`fc6ca1b6` di luar project & `86c10e0e` di dalam project | 29 Nov 2026)
1. **[Infrastruktur Integrasi]:**
   > `gimana caranya aku nyambungin unity dengan antigravity yang punya akses penuh ke unity ku`
   > `bisakah kamu yang langsung lakukan hal hal tersebut ?`
   *(Hasil: Pemasangan package `com.coplaydev.unity-mcp` ke `Packages/manifest.json` dan aktivasi endpoint `http://127.0.0.1:8080/mcp`)*

---

## Sesi 3: Level Design, Pivot Lore & Karakter Bandit, SFX/VFX, & Main Menu (`52bab975-5c16-44c3-81c9-6cfa80fccc6a` | 29 Nov 2026)
1. **[F4] Perancangan & Pembangunan Otomatis `Level1.unity` (5-Beat Level Design):**
   > `oke kamu sekarang sudah fix bisa akses unity kan ?`
   > `oke sekarang aku mau kamu bantu aku bikinin level design berdasarkan game ku ini bro bisa ga ?`
   *(Hasil: Pembuatan `DeathZone.cs`, `SpriteFrameAnimator.cs`, terrain Tilemap 5 babak sepanjang 208 unit, 14 titik musuh, obor penanda lompat, Finish Portal, dan UI HUD)*
2. **[F3 & F5 — Pivot Lore ke Medieval Bandit Chase]:**
   > `oke sekarang kalau kamu lihat di folder assets itu ada bandit dan hero knight bisa ga kamu ganti animasinya menjadi mereka`
   *(Hasil: Pembuatan `HeroKnight_Runner.controller` dengan 3-hit combo slash + Fall, serta `LightBandit_Runner.controller` & `HeavyBandit_Runner.controller` dengan stance `CombatIdle`, trigger ayunan `Attack` saat ksatria mendekat, animasi `Death`, dan `Enemy.RespawnAll()`)*
3. **[F1 & F6] Tombol UI Restart & Proteksi Input UI:**
   > `tambahkan tombol restart semisal karakter ku stuck di tengah perjalanan`
4. **[F2 & F6] Integrasi SFX Tebasan Pedang & Tebasan Mengenai Musuh:**
   > `aku barusan menambahkan sound effect bernama sword.mp3 masukkan setiap kali pemain melakukan slash`
   > `aku baru nambahin sound effect lagi got_cut nah aku mau kamu tambahkan itu kalau semisal ketika aku slash itu kena enemy`
5. **[F2 & F3] Efek Partikel Percikan Darah Pixel-Art (`BloodSplatterVFX`):**
   > `bisa ga kasih partikel pada saat enemy nya mati kena slash ada partikel merah semacam darah yang muncrat gitu`
6. **[F1 & F6 — Eksperimen & Revert Fitur Start Overlay]:**
   > `pertama kali memulai game atau saat setelah restart menang melewati finish line tambahkan space to start untuk memulai game`
   > `eh ilangin aja deh bro fitur nya yang barusan revert aja semua`
7. **[F6] Pembuatan Diorama Hidup 2.5D `MainMenu.unity` (`Forest Run: Blade of the Knight`):**
   > `sekarang bikinin aku main menu dari seluruh asset yang ada bikin sekreatif mungkin tapi ga keluar dari tema gamenya`
