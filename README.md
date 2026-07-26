# Knowledge-Hardware

Ensiklopedia 3D interaktif untuk perangkat keras komputer & jaringan, dibuat dengan Unity.
Alur: **Menu Utama → pilih hardware → tampilan 3D → tab (Info / Putar / Bongkar / Titik Info) → detail perangkat**.

## Tech Stack

- **Unity** `6000.5.4f1` (Unity 6)
- **URP** `17.5.0`
- **UI**: uGUI + TextMeshPro
- **Input**: Input System baru (aktif eksklusif — legacy `Input.*` tidak dipakai)
- **Test**: Unity Test Framework (EditMode)

## Struktur

```
Assets/_Game/
  Scripts/
    Logic/    ExplodeMath, OrbitMath, SpecFormat, TabMachine   (static murni, ter-unit-test)
    Data/     HardwareItem, HardwareCategory (SO), SpecEntry
    Model/    HardwarePart                                     (data spasial per-bagian)
    Core/     AppController, OrbitCamera, TabController, ExplodedView, HotspotController
    UI/       MenuPanel, ViewerPanel, HardwareButton, SpecRow, HotspotTooltip
    Editor/   SliceBuilder                                     (generator SO + prefab + scene)
  Data/       aset ScriptableObject (kategori + item)
  Prefabs/UI/ HardwareButton, SpecRow
  Scenes/     Main.unity
  Tests/EditMode/  unit test untuk folder Logic
  Models/     aset 3D — TIDAK di-git (lihat catatan di bawah)
```

## Menjalankan

1. Buka project di Unity `6000.5.4f1`.
2. Jalankan menu **Tools ▸ Knowledge-Hardware ▸ Build Slice** — men-generate data ScriptableObject,
   prefab UI, dan scene `Main.unity` yang sudah ter-wire penuh.
3. Buka `Assets/_Game/Scenes/Main.unity` → **Play**.
4. Test: **Window ▸ General ▸ Test Runner ▸ EditMode ▸ Run All**.

## Build ke Android (APK)

1. **File ▸ Build Settings ▸ Android ▸ Switch Platform.** Pastikan `Assets/_Game/Scenes/Main.unity`
   ada di *Scenes In Build* (otomatis ditambah oleh Build Slice).
2. **Edit ▸ Project Settings ▸ Player ▸ tab Android:**
   - **Resolution and Presentation ▸ Default Orientation = Landscape Left** — atau **Auto Rotation**
     dengan hanya *Landscape Left* + *Landscape Right* dicentang (*Portrait* di-uncheck). Ini mengunci
     orientasi sejak splash/launch. (Runtime `AppController` juga mengunci landscape setelah app jalan.)
   - **Other Settings ▸ Identification ▸ Package Name** = `com.knowladgehardware.adjistyr.urpblank`.
   - **Other Settings ▸ Configuration:** Scripting Backend = **IL2CPP**, Target Architectures = **ARM64**
     (wajib untuk Play Store).
   - **Minimum API Level** sesuai target perangkat.
3. **Build Settings ▸ Build** → pilih lokasi output `.apk`.

Kontrol di perangkat: **seret** = putar model, **cubit (pinch) 2 jari** = zoom.

## Aset 3D (`Assets/_Game/Models/`) — dikelola di luar git

Folder `Models/` di-`.gitignore` (aset besar dikelola manual via Google Drive), jadi tidak ikut ter-clone.

📦 **Download model:** <https://drive.google.com/drive/folders/1Hw57cFSjyjn0vKl67dYHFLFf5xviDbPA?usp=sharing>

Ekstrak isinya ke `Assets/_Game/Models/` sehingga strukturnya `Assets/_Game/Models/<Kategori>/<model>/...`.

> **Penting:** backup & restore **seluruh folder `Models/` termasuk file `.meta`-nya**. Meng-copy
> `.fbx` tanpa `.meta` asli membuat Unity meng-generate GUID baru → scene kehilangan referensi model.

Setelah menyalin `Models/` ke tempatnya, jalankan **Build Slice** lagi agar `HardwareItem` terhubung ke model.

## Arsitektur singkat

- **Logika murni** (matematika/state) dipisah ke `Logic/` sebagai static method tanpa `MonoBehaviour`,
  sehingga bisa di-unit-test tanpa scene/PlayMode. `MonoBehaviour` hanya jadi glue: baca input → panggil
  Logic → assign ke Transform/UI.
- **Data terpisah**: `ScriptableObject` = katalog (nama, deskripsi, spec, `modelPrefab`);
  `HardwarePart` di child model = data spasial (arah explode + teks hotspot).
- **Auto-fit**: tiap model di-skala & di-tengah otomatis (skala impor beda-beda).
- **Tab adaptif**: **Exploded** & **Hotspot** otomatis disembunyikan bila model tak punya
  `HardwarePart` (mis. model impor satu-mesh) — hanya **Info + Rotate** yang tampil.

## Menambah hardware baru

1. Taruh model di `Assets/_Game/Models/<Kategori>/...`.
2. Tambahkan entri di `SliceBuilder.BuildData()` (nama, deskripsi, spec, path model) lalu jalankan
   **Build Slice** — atau buat `HardwareItem` SO manual via **Create ▸ Knowledge Hardware ▸ Hardware Item**.
3. (Opsional) Untuk mengaktifkan **Exploded/Hotspot**: pastikan model punya child terpisah per-bagian,
   lalu pasang komponen `HardwarePart` (isi `partLabel`, `partDescription`, `explodeDirection`) +
   `Collider` pada tiap bagian.

## Status

Vertical slice fungsional dengan 28 item di 4 kategori (Komponen PC, Peripheral, Jaringan,
Komputer & Perangkat).
Model impor saat ini hanya mendukung Info + Rotate; Exploded/Hotspot menyusul lewat model ber-part.
