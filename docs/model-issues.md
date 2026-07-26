# Model Issues — tracking

Daftar 28 item katalog + status masalah per model. Dipakai untuk melacak perbaikan
(tekstur / rotasi / skala) sambil jalan, terutama saat redesign UI.

## Legenda

- ✅ OK
- ❌ bermasalah (perlu diperbaiki)
- ⚠️ perlu dicek saat Play
- _(kosong)_ belum ditinjau

Kolom **Tekstur** sudah di-prefill dari scan file di disk:
- ❌ = **tidak ada file tekstur** di folder model → pasti tampil polos/abu kecuali dicarikan tekstur.
- ⚠️ (N) = ada N file tekstur, tapi **belum tentu ter-link** ke material saat impor FBX → cek saat Play.

Kolom **Rotate** dan **Skala** kosong — isi saat Play (❌ kalau bermasalah, ✅ kalau normal).

## Komponen PC

| Item | Folder | Tekstur | Rotate | Skala | Catatan |
|---|---|---|---|---|---|
| Motherboard | Motherboard | ⚠️ (12) |✅ |Terlalu jauh, default, dan terbalik |texture Tidak ter import |
| RAM (Memori) | Ram | ✅ (13) |✅ |✅ ||
| VGA / Kartu Grafis | Vga | ⚠️ (29) | ✅| |texture Tidak ter import, kondisi sekarang menjadi warna pink |
| Motherboard ASUS ROG (Z390) | motherboard-asus-gaming | ⚠️ (3) | ✅ | | texture Tidak ter import, posisi terbalik|
| Prosesor AMD Sempron | cpu-amd | ⚠️ (3) |✅ | ✅ | texture Tidak ter import, posisi terbalik|
| Power Supply Corsair SF 600W | Power Supply Corsair SF 600W | ⚠️ (10) | ✅ | ✅ | texture Tidak ter import|
| HDD Seagate | HARDISK SEAGATE | ⚠️ (5) |X | |Texture tidak ter import, dan tidak bisa rotate |
| SSD NVMe M.2 | NVMe M-2 SSD | ⚠️ (4) | | | Texture tidak ter import|
| Kipas Pendingin Laptop | cooling-fan-laptop | ⚠️ (28) | | |Aman |
| USB Flashdisk | usb-flashdisk | ⚠️ (5) | | |Aman |

## Peripheral

| Item | Folder | Tekstur | Rotate | Skala | Catatan |
|---|---|---|---|---|---|
| Keyboard Mekanik | Keyboard | ✅  | | | Posisi terlalu jauh dan salah posisi |
| Keyboard LED (RGB) | LED+keyboard | ⚠️ (5) | | | Posisi terlalu jauh , texture tidak ter import |
| Monitor | Monitor | ⚠️ (13) |X | | Tidak bisa rotate dan texture tidak ter import|
| Monitor HP | monitor-hp | ⚠️ (1) | | | texture tidak ter import|
| Mouse Nirkabel | mouse | ❌ | | | tidak ada file tekstur dan source tidak ter render |
| Speaker | Speaker | ⚠️ (7) | | |aman |
| Headphone Beats Studio 3 | headphone-BEATS STUDIO 3 | ⚠️ (9) | | |tidak ada texture |
| Printer Canon | CANON Printer | ⚠️ (1) | | |posisi terbalik |
| Pen Tablet Wacom Intuos | Wacom Intuos Drawing Tablet | ⚠️ (1) | | | tidak ada texture|
| Mikrofon + Stand | microphone-stand | ❌ | | | tidak ada file tekstur |
| Konektor HDMI | vgaToHdmi | ⚠️ (18) | | |tidak ada texture |

## Jaringan

| Item | Folder | Tekstur | Rotate | Skala | Catatan |
|---|---|---|---|---|---|
| Router | router-20 | ⚠️ (7) | | | posisi terbalik |
| Rak Server (Data Center) | data-center-rack | ⚠️ (3) | | | model `.obj` (material via `.mtl`, bukan FBX) |

## Komputer & Perangkat

| Item | Folder | Tekstur | Rotate | Skala | Catatan |
|---|---|---|---|---|---|
| Workstation PC | Workstation-pc | ❌ | | | tidak ada file tekstur |
| Laptop | laptop | ⚠️ (6) | | |posisi terbalik dan texture tidak ter import |
| Apple Mac mini | mac-mini-apple | ⚠️ (3) | | |tidak ada texture |
| Apple MacBook Pro | macbook-pro | ⚠️ (3) | X| | Tidak bisa rotate dan texture tidak terimport|
| Apple iPad Pro (2020) | ipad-pro-2020 | ⚠️ (121) | | | terlalu jauh |

## Temuan scan import (2026-07-27)

Scan `.meta` semua 28 model: `materialImportMode=2`, `externalObjects` kosong (remaps=0) untuk
**semua** file → tekstur tak pernah ter-link saat impor. Ini akar utama "texture tidak ter import"
yang muncul di hampir semua item. Karena seragam, paling efisien diperbaiki **massal** (Editor script)
ketimbang satu-satu.

## Cara perbaikan (ringkas)

Empat akar masalah berbeda — jangan disamakan:

1. **Tekstur tak ter-link (abu polos):** pilih FBX ▸ Inspector ▸ tab **Materials** ▸ *Extract Materials*
   lalu *Extract Textures* (atau remap manual tekstur ke slot). Massal: `ModelImporter.SearchAndRemapMaterials`.
2. **Pink (bukan sekadar polos):** material pakai shader non-URP → URP render pink. Convert ke
   `Universal Render Pipeline/Lit` (menu **Edit ▸ Rendering ▸ Materials ▸ Convert...**, atau via script
   `_MainTex → _BaseMap`). Contoh: VGA.
3. **Posisi terbalik / miring:** rotasi impor FBX (konvensi sumbu berbeda). Fix di ModelImporter
   (rotasi) atau bungkus model dalam parent yang sudah dirotasi. Contoh: Motherboard, Mobo ASUS,
   cpu-amd, Printer, Router, laptop.
4. **Tidak bisa rotate / terlalu jauh / source tak render:** pivot mesh jauh dari pusat geometri
   (OrbitCamera muter mengelilingi titik kosong) atau skala impor ekstrem. Cek `FitModel` di
   `AppController` (normalisasi ke `targetModelSize` + recenter); pivot offset mungkin perlu wrap
   model dalam parent yang di-center. Kasus: HDD/Monitor/MacBook (rotate), Motherboard/Keyboard/
   LED-kb/iPad (jauh), mouse (source tak render — cek mesh/skala).

**Tekstur ❌ (tidak ada file sama sekali):** Keyboard? Mouse, Mikrofon, Workstation — cari tekstur
pengganti, pakai material warna solid, atau terima polos.
