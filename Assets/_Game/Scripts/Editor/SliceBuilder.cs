using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KnowledgeHardware.EditorTools
{
    /// <summary>
    /// One-shot generator: SO data (28 items across 4 categories), UI prefabs, and a
    /// fully-wired Main.unity with a scrollable multi-category menu. Re-runnable (overwrites).
    /// Model refs point straight at the imported .fbx assets — no placeholder prefabs.
    /// onClick handlers are wired at RUNTIME (Start), so only object references get serialized.
    /// </summary>
    public static class SliceBuilder
    {
        const string Root = "Assets/_Game";

        // Category dirs under Models/. Names deliberately match the UI category display names.
        // Single source of truth: both the M_* paths and OrganizeModels() derive from these, so a
        // rename stays consistent across wiring + the folder-reorg command.
        const string MdlPc = Root + "/Models/Komponen PC";
        const string MdlPeriph = Root + "/Models/Peripheral";
        const string MdlNet = Root + "/Models/Jaringan";
        const string MdlDevice = Root + "/Models/Komputer & Perangkat";

        // Best available file per hardware. Paths assume "Organize Models" has run (folders live under
        // their category dir). Models/ is gitignored (Google Drive) so these resolve only where the
        // files exist locally; Item() logs a warning + still creates the SO otherwise.
        const string M_Motherboard = MdlPc + "/Motherboard/x570-prime-motherboard-hq-pbr/source/X570Asus.fbx";
        const string M_Ram = MdlPc + "/Ram/crucial-8-gb-ddr4-2133-ram/source/RAM.fbx";
        const string M_Vga = MdlPc + "/Vga/geforce-rtx-3080-graphics-card/source/model.fbx";
        const string M_MoboAsus = MdlPc + "/motherboard-asus-gaming/source/uploads_files_2566529_Asus+Rog+Strix+z-390+i-gaming_fbx.fbx";
        const string M_CpuAmd = MdlPc + "/cpu-amd/source/uploads_files_124784_020223_amd_sempron.FBX";
        const string M_Psu = MdlPc + "/Power Supply Corsair SF 600W/source/uploads_files_2510734_Corsair+SF+600+-+Fbx.fbx";
        const string M_Hdd = MdlPc + "/HARDISK SEAGATE/source/uploads_files_4710734_Hardisk.fbx";
        const string M_Ssd = MdlPc + "/NVMe M-2 SSD/source/uploads_files_3122375_cgtrader_optimized_SSD.fbx";
        const string M_CoolingFan = MdlPc + "/cooling-fan-laptop/source/uploads_files_3519487_laptop_cooling_fan_(FBX).fbx";
        const string M_Usb = MdlPc + "/usb-flashdisk/source/USB.fbx";

        const string M_Keyboard = MdlPeriph + "/Keyboard/44-keyboard-by-datsketch/lowprofilemechanicalkeyboard.fbx";
        const string M_Monitor = MdlPeriph + "/Monitor/m79xm3vymdxc-monitor/monitor.fbx";
        const string M_Speaker = MdlPeriph + "/Speaker/oogou-a52-speakers-black-and-white/source/OOGOU A52 Speakers B_W.fbx";
        const string M_MonitorHp = MdlPeriph + "/monitor-hp/source/uploads_files_117150_FBX.fbx";
        const string M_Mouse = MdlPeriph + "/mouse/source/uploads_files_916725_wireless_mouse.fbx";
        const string M_Headphone = MdlPeriph + "/headphone-BEATS STUDIO 3/source/uploads_files_3385874_BeatsStudio3_Smooth.fbx";
        const string M_Printer = MdlPeriph + "/CANON Printer/source/uploads_files_2202676_Printer.FBX";
        const string M_Wacom = MdlPeriph + "/Wacom Intuos Drawing Tablet/source/uploads_files_6251833_cgtrader_optimized_penTablet.fbx";
        const string M_Microphone = MdlPeriph + "/microphone-stand/source/uploads_files_2949597_mikrofon.fbx";
        const string M_LedKeyboard = MdlPeriph + "/LED+keyboard/source/LED+keyboard.fbx";
        const string M_VgaToHdmi = MdlPeriph + "/vgaToHdmi/source/uploads_files_4776632_HDMI.fbx";

        const string M_Router = MdlNet + "/router-20/source/Router/Router.fbx";
        // data-center-rack ships as .obj (no FBX); Unity imports .obj as a model just the same.
        const string M_DataCenterRack = MdlNet + "/data-center-rack/source/single server 3d model.obj";

        const string M_Workstation = MdlDevice + "/Workstation-pc/source/workstatison-pc.fbx";
        const string M_Laptop = MdlDevice + "/laptop/source/Low_Poly_Laptop.fbx";
        const string M_MacMini = MdlDevice + "/mac-mini-apple/source/Mac_Mini.fbx";
        const string M_MacbookPro = MdlDevice + "/macbook-pro/source/MacBookPro.fbx";
        const string M_Ipad = MdlDevice + "/ipad-pro-2020/source/uploads_files_3041413_ipad_pro.fbx";

        // Starting-guess orientation fix for FBX that import upside-down (docs/model-issues.md).
        // 180° about X = flip; tune per model in the Editor, then rerun Build Slice.
        static readonly Vector3 FlipUpsideDown = new Vector3(180f, 0f, 0f);

        // ---- Menu theme (light/educational). Increment 1 covers the menu only; the viewer keeps its
        // dark panels for now (separate screen, never shown together). ----
        static readonly Color MenuBg = new Color(0.94f, 0.96f, 0.98f, 1f);
        static readonly Color MenuText = new Color(0.13f, 0.15f, 0.18f, 1f);
        static readonly Color MenuAccent = new Color(0.16f, 0.47f, 0.86f, 1f);
        static readonly Color CardBg = Color.white;
        static readonly Color CardThumbBg = new Color(0.90f, 0.92f, 0.94f, 1f);

        [MenuItem("Tools/Knowledge-Hardware/Build Slice")]
        public static void BuildSlice()
        {
            EnsureFolder($"{Root}/Data/Categories");
            EnsureFolder($"{Root}/Data/Items");
            EnsureFolder($"{Root}/Prefabs/UI");
            EnsureFolder($"{Root}/Scenes");

            var btnPrefab = BuildHardwareButtonPrefab();
            var rowPrefab = BuildSpecRowPrefab();

            var categories = BuildData();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            BuildScene(categories, btnPrefab, rowPrefab);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Knowledge-Hardware] Slice built. Open Assets/_Game/Scenes/Main.unity and press Play.");
        }

        // ---------- Model folder reorg ----------

        // Move each model folder under its category dir. Uses AssetDatabase.MoveAsset (NOT shell mv)
        // so GUIDs + .meta are preserved and scene refs survive even with the Editor open — a shell
        // move while Unity runs desyncs .meta. Idempotent: a folder already at its destination is
        // skipped, so it's safe to re-run. Run this BEFORE Build Slice (the M_* paths assume it ran).
        [MenuItem("Tools/Knowledge-Hardware/Organize Models")]
        public static void OrganizeModels()
        {
            var map = new (string folder, string categoryDir)[]
            {
                ("Motherboard", MdlPc), ("Ram", MdlPc), ("Vga", MdlPc),
                ("motherboard-asus-gaming", MdlPc), ("cpu-amd", MdlPc),
                ("Power Supply Corsair SF 600W", MdlPc), ("HARDISK SEAGATE", MdlPc),
                ("NVMe M-2 SSD", MdlPc), ("cooling-fan-laptop", MdlPc), ("usb-flashdisk", MdlPc),
                ("Case", MdlPc), ("Processor", MdlPc), ("Storage", MdlPc),

                ("Keyboard", MdlPeriph), ("Monitor", MdlPeriph), ("Speaker", MdlPeriph),
                ("LED+keyboard", MdlPeriph), ("monitor-hp", MdlPeriph), ("mouse", MdlPeriph),
                ("headphone-BEATS STUDIO 3", MdlPeriph), ("Headphone", MdlPeriph),
                ("CANON Printer", MdlPeriph), ("Wacom Intuos Drawing Tablet", MdlPeriph),
                ("microphone-stand", MdlPeriph), ("vgaToHdmi", MdlPeriph),

                ("router-20", MdlNet), ("data-center-rack", MdlNet),

                ("Workstation-pc", MdlDevice), ("laptop", MdlDevice), ("mac-mini-apple", MdlDevice),
                ("macbook-pro", MdlDevice), ("ipad-pro-2020", MdlDevice),
            };

            // Category dirs must exist before MoveAsset; create them outside any batching so
            // IsValidFolder(dst) sees them immediately.
            EnsureFolder(MdlPc);
            EnsureFolder(MdlPeriph);
            EnsureFolder(MdlNet);
            EnsureFolder(MdlDevice);

            int moved = 0, skipped = 0, missing = 0;
            foreach (var (folder, categoryDir) in map)
            {
                string src = $"{Root}/Models/{folder}";
                string dst = $"{categoryDir}/{folder}";
                if (AssetDatabase.IsValidFolder(dst)) { skipped++; continue; } // already organized
                if (!AssetDatabase.IsValidFolder(src))
                {
                    missing++;
                    Debug.LogWarning($"[Knowledge-Hardware] Folder not found, skipped: {src}");
                    continue;
                }
                string err = AssetDatabase.MoveAsset(src, dst);
                if (string.IsNullOrEmpty(err)) moved++;
                else Debug.LogError($"[Knowledge-Hardware] Move failed {src} -> {dst}: {err}");
            }
            AssetDatabase.Refresh();
            Debug.Log($"[Knowledge-Hardware] Organize Models: moved {moved}, skipped {skipped}, missing {missing}. Now run Build Slice.");
        }

        // ---------- Material fix ----------

        // Best-effort bulk fix for the two systemic import issues (see docs/model-issues.md):
        //   (1) textures not linked  -> extract materials (External) + material-description search
        //   (2) pink materials       -> convert non-URP shaders to Universal Render Pipeline/Lit
        // NOT a silver bullet: models whose FBX material description doesn't name-match its texture
        // files still need a manual remap. Idempotent — already-URP materials are skipped. Orientation
        // (upside-down) and pivot/scale (can't-rotate) are per-model and NOT handled here.
        [MenuItem("Tools/Knowledge-Hardware/Fix Model Materials")]
        public static void FixModelMaterials()
        {
            var urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null)
            {
                Debug.LogError("[Knowledge-Hardware] 'Universal Render Pipeline/Lit' not found — URP not active?");
                return;
            }

            // Collect every fbx/obj under Models/ (dynamic — no hardcoded list, covers unwired folders too).
            var modelPaths = new List<string>();
            foreach (var p in AssetDatabase.GetAllAssetPaths())
            {
                if (!p.StartsWith($"{Root}/Models/")) continue;
                var lp = p.ToLowerInvariant();
                if (lp.EndsWith(".fbx") || lp.EndsWith(".obj")) modelPaths.Add(p);
            }

            int extracted = 0, failed = 0;
            try
            {
                for (int i = 0; i < modelPaths.Count; i++)
                {
                    string path = modelPaths[i];
                    EditorUtility.DisplayProgressBar("Fix Model Materials", path, (float)i / Mathf.Max(1, modelPaths.Count));
                    try
                    {
                        // .obj may not map to ModelImporter on every version — guard the cast.
                        if (AssetImporter.GetAtPath(path) is ModelImporter importer)
                        {
                            importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
                            importer.materialLocation = ModelImporterMaterialLocation.External;
                            // Reuse existing .mat if a rerun already extracted one; else extraction creates it.
                            importer.SearchAndRemapMaterials(ModelImporterMaterialName.BasedOnMaterialName,
                                ModelImporterMaterialSearch.Everywhere);
                            importer.SaveAndReimport();
                            extracted++;
                        }
                    }
                    catch (System.Exception e)
                    {
                        failed++;
                        Debug.LogError($"[Knowledge-Hardware] Material extract failed: {path} — {e.Message}");
                    }
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            // Pass 2: scope per hardware folder (Assets/_Game/Models/<cat>/<hw>) so texture search
            // never crosses models. Convert to URP + assign _BaseMap/_BumpMap by name-match, since the
            // FBX material description didn't link the separate PBR texture files.
            var hwRoots = new HashSet<string>();
            foreach (var p in modelPaths)
            {
                var parts = p.Split('/');
                if (parts.Length >= 5) hwRoots.Add(string.Join("/", parts, 0, 5));
            }

            int converted = 0, baseAssigned = 0, normalAssigned = 0;
            foreach (var hw in hwRoots)
            {
                // Classify textures in this folder by map type (from the filename).
                var baseTex = new List<(string norm, string path)>();
                var normalTex = new List<(string norm, string path)>();
                var allTex = new List<(string norm, string path)>();
                bool anyTokened = false;
                foreach (var tg in AssetDatabase.FindAssets("t:Texture2D", new[] { hw }))
                {
                    string tp = AssetDatabase.GUIDToAssetPath(tg);
                    string n = Norm(Path.GetFileNameWithoutExtension(tp));
                    allTex.Add((n, tp));
                    bool isNormal = n.Contains("normal") || n.Contains("_nrm") || n.Contains("_norm") || n.EndsWith("_n");
                    bool isBase = n.Contains("basecolor") || n.Contains("base_color") || n.Contains("albedo") || n.Contains("diffuse");
                    bool isOther = n.Contains("metal") || n.Contains("rough") || n.Contains("height") || n.Contains("_ao")
                                   || n.Contains("occlusion") || n.Contains("emiss") || n.Contains("specular")
                                   || n.Contains("gloss") || n.Contains("mask") || n.Contains("mixed");
                    if (isNormal) { normalTex.Add((n, tp)); anyTokened = true; }
                    else if (isBase) { baseTex.Add((n, tp)); anyTokened = true; }
                    else if (isOther) { anyTokened = true; }
                }
                // No map-type tokens anywhere (plain names like KeyB.jpg) → treat all as base candidates.
                var baseCandidates = anyTokened ? baseTex : allTex;

                var mats = new List<Material>();
                foreach (var mg in AssetDatabase.FindAssets("t:Material", new[] { hw }))
                {
                    var m = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(mg));
                    if (m != null) mats.Add(m);
                }
                // Longest material name first so specific names claim their texture before generic ones.
                mats.Sort((a, b) => Norm(b.name).Length.CompareTo(Norm(a.name).Length));

                var usedBase = new HashSet<string>();
                foreach (var mat in mats)
                {
                    if (mat.shader != null && !mat.shader.name.StartsWith("Universal Render Pipeline/"))
                    {
                        Texture main = mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null;
                        Color col = mat.HasProperty("_Color") ? mat.GetColor("_Color") : Color.white;
                        mat.shader = urpLit;
                        if (main != null) mat.SetTexture("_BaseMap", main);
                        mat.SetColor("_BaseColor", col);
                        converted++;
                    }
                    string nm = Norm(mat.name);

                    if (mat.GetTexture("_BaseMap") == null)
                    {
                        string chosen = PickByName(baseCandidates, nm, usedBase);
                        if (chosen == null && baseCandidates.Count == 1) chosen = baseCandidates[0].path;
                        if (chosen != null)
                        {
                            var t = AssetDatabase.LoadAssetAtPath<Texture>(chosen);
                            if (t != null) { mat.SetTexture("_BaseMap", t); usedBase.Add(chosen); baseAssigned++; }
                        }
                    }
                    if (mat.GetTexture("_BumpMap") == null && normalTex.Count > 0)
                    {
                        string chosenN = PickByName(normalTex, nm, null);
                        if (chosenN != null)
                        {
                            var t = AssetDatabase.LoadAssetAtPath<Texture>(chosenN);
                            if (t != null) { mat.SetTexture("_BumpMap", t); mat.EnableKeyword("_NORMALMAP"); normalAssigned++; }
                        }
                    }
                    EditorUtility.SetDirty(mat);
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[Knowledge-Hardware] Fix Model Materials: extracted {extracted} models ({failed} failed), " +
                      $"converted {converted} materials to URP, assigned {baseAssigned} base + {normalAssigned} normal maps. " +
                      $"Verify per docs/model-issues.md — anything still untextured needs a manual remap.");
        }

        // Normalize a name for matching: lowercase, non-alphanumeric → '_' (so "Metal.1"/"RTX 3080"
        // line up with texture files like "Metal.1_Base_color"/"RTX_3080_Base_Color").
        static string Norm(string s)
        {
            var sb = new System.Text.StringBuilder(s.Length);
            foreach (char ch in s.ToLowerInvariant())
                sb.Append(char.IsLetterOrDigit(ch) ? ch : '_');
            return sb.ToString();
        }

        // Pick the texture whose (normalized) filename contains the material name; skip already-used
        // ones. Returns null if no confident match (material name too short or nothing matches).
        static string PickByName(List<(string norm, string path)> cands, string matName, HashSet<string> used)
        {
            if (matName.Length < 3) return null;
            foreach (var c in cands)
            {
                if (used != null && used.Contains(c.path)) continue;
                if (c.norm.Contains(matName)) return c.path;
            }
            return null;
        }

        // ---------- Thumbnails ----------

        // Render each item's model to a PNG and assign it as the card thumbnail. Uses the Editor's
        // built-in static preview (auto-framed + lit) — no manual images needed. Build Slice preserves
        // thumbnails (Item() never touches the field), so run this after Build Slice in any order.
        // Note: previews render the RAW model, so upside-down FBX get upside-down thumbnails until their
        // orientation is baked (modelRotationEuler is a runtime spawn fix, not an asset change).
        [MenuItem("Tools/Knowledge-Hardware/Generate Thumbnails")]
        public static void GenerateThumbnails()
        {
            string dir = $"{Root}/Data/Thumbnails";
            EnsureFolder(dir);

            int done = 0, skipped = 0;
            foreach (var g in AssetDatabase.FindAssets("t:HardwareItem", new[] { $"{Root}/Data/Items" }))
            {
                var item = AssetDatabase.LoadAssetAtPath<HardwareItem>(AssetDatabase.GUIDToAssetPath(g));
                if (item == null || item.modelPrefab == null) { skipped++; continue; }

                string modelPath = AssetDatabase.GetAssetPath(item.modelPrefab);
                var ed = UnityEditor.Editor.CreateEditor(item.modelPrefab);
                Texture2D preview = null;
                try { preview = ed.RenderStaticPreview(modelPath, null, 256, 256); }
                finally { Object.DestroyImmediate(ed); }
                if (preview == null) { skipped++; Debug.LogWarning($"[Knowledge-Hardware] No preview for {item.name}"); continue; }

                var readable = MakeReadable(preview);
                byte[] png = readable.EncodeToPNG();
                Object.DestroyImmediate(readable);

                string pngPath = $"{dir}/{item.name}.png";
                File.WriteAllBytes(pngPath, png);
                AssetDatabase.ImportAsset(pngPath);

                if (AssetImporter.GetAtPath(pngPath) is TextureImporter ti)
                {
                    ti.textureType = TextureImporterType.Sprite;
                    ti.alphaIsTransparency = true;
                    ti.SaveAndReimport();
                }

                item.thumbnail = AssetDatabase.LoadAssetAtPath<Sprite>(pngPath);
                EditorUtility.SetDirty(item);
                done++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[Knowledge-Hardware] Thumbnails: {done} generated, {skipped} skipped. Press Play — the menu " +
                      $"binds item.thumbnail at runtime (no Build Slice needed).");
        }

        // Preview textures aren't always CPU-readable; blit through a RenderTexture to get one EncodeToPNG can read.
        static Texture2D MakeReadable(Texture2D src)
        {
            var rt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(src, rt);
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var outTex = new Texture2D(src.width, src.height, TextureFormat.RGBA32, false);
            outTex.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0);
            outTex.Apply();
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            return outTex;
        }

        // ---------- Data (ScriptableObjects) ----------

        static List<HardwareCategory> BuildData()
        {
            var motherboard = Item("Item_Motherboard", "Motherboard", M_Motherboard,
                "Papan sirkuit utama yang menghubungkan dan mengatur komunikasi antar semua komponen: " +
                "CPU, RAM, kartu grafis, dan penyimpanan.",
                new[]
                {
                    new SpecEntry("Chipset", "AMD X570", ""),
                    new SpecEntry("Socket", "AM4", ""),
                    new SpecEntry("Form Factor", "ATX", ""),
                    new SpecEntry("Memori", "DDR4", ""),
                    new SpecEntry("PCIe", "4.0", ""),
                });

            var ram = Item("Item_Ram", "RAM (Memori)", M_Ram,
                "Memori kerja sementara (volatile) tempat CPU menyimpan data yang sedang aktif dipakai. " +
                "Isinya hilang saat komputer mati.",
                new[]
                {
                    new SpecEntry("Tipe", "DDR4", ""),
                    new SpecEntry("Kapasitas", "8", "GB"),
                    new SpecEntry("Kecepatan", "2133", "MHz"),
                    new SpecEntry("Form", "DIMM", ""),
                });

            var vga = Item("Item_Vga", "VGA / Kartu Grafis", M_Vga,
                "Prosesor khusus untuk mengolah dan menampilkan grafik. Menangani rendering game, video, " +
                "dan komputasi paralel.",
                new[]
                {
                    new SpecEntry("GPU", "GA102", ""),
                    new SpecEntry("VRAM", "10", "GB GDDR6X"),
                    new SpecEntry("CUDA Cores", "8704", ""),
                    new SpecEntry("TDP", "320", "W"),
                    new SpecEntry("Interface", "PCIe 4.0", ""),
                });

            var keyboard = Item("Item_Keyboard", "Keyboard Mekanik", M_Keyboard,
                "Papan ketik dengan switch mekanik per tombol. Tiap penekanan menutup sirkuit dan " +
                "mengirim scancode ke komputer.",
                new[]
                {
                    new SpecEntry("Switch", "Mechanical low-profile", ""),
                    new SpecEntry("Layout", "Full-size", ""),
                    new SpecEntry("Koneksi", "USB", ""),
                });

            var monitor = Item("Item_Monitor", "Monitor", M_Monitor,
                "Perangkat output visual yang menampilkan gambar dari kartu grafis ke layar.",
                new[]
                {
                    new SpecEntry("Panel", "LCD/LED", ""),
                    new SpecEntry("Refresh Rate", "144", "Hz"),
                    new SpecEntry("Koneksi", "HDMI / DisplayPort", ""),
                });

            var speaker = Item("Item_Speaker", "Speaker", M_Speaker,
                "Pengeras suara yang mengubah sinyal listrik audio menjadi gelombang suara.",
                new[]
                {
                    new SpecEntry("Tipe", "2.0", ""),
                    new SpecEntry("Koneksi", "3.5mm", ""),
                });

            var router = Item("Item_Router", "Router", M_Router,
                "Perangkat jaringan yang meneruskan paket data antar jaringan (mis. LAN ke internet) " +
                "dan menentukan jalur terbaiknya.",
                new[]
                {
                    new SpecEntry("Wi-Fi", "802.11ac", ""),
                    new SpecEntry("Band", "Dual-band", ""),
                    new SpecEntry("Port LAN", "4", ""),
                });

            // ----- Second wave. Specs only where the value is unambiguous from the product name;
            // everything else is description-only (empty specs) so we don't ship invented numbers. -----

            var moboAsus = Item("Item_MoboAsus", "Motherboard ASUS ROG (Z390)", M_MoboAsus,
                "Motherboard gaming ASUS ROG Strix seri Z390. Papan utama yang menghubungkan CPU, RAM, " +
                "kartu grafis, dan penyimpanan.",
                new[]
                {
                    new SpecEntry("Merek", "ASUS ROG Strix", ""),
                    new SpecEntry("Chipset", "Intel Z390", ""),
                });

            var cpuAmd = Item("Item_CpuAmd", "Prosesor AMD Sempron", M_CpuAmd,
                "CPU (prosesor) AMD Sempron — otak komputer yang menjalankan instruksi dan mengatur " +
                "seluruh operasi sistem.",
                new[]
                {
                    new SpecEntry("Merek", "AMD", ""),
                    new SpecEntry("Seri", "Sempron", ""),
                });

            var psu = Item("Item_Psu", "Power Supply Corsair SF 600W", M_Psu,
                "Power Supply Unit (PSU) Corsair SF. Mengubah listrik AC dari stopkontak menjadi tegangan " +
                "DC untuk seluruh komponen komputer.",
                new[]
                {
                    new SpecEntry("Merek", "Corsair", ""),
                    new SpecEntry("Seri", "SF", ""),
                    new SpecEntry("Daya", "600", "W"),
                });

            var hdd = Item("Item_Hdd", "HDD Seagate", M_Hdd,
                "Hard Disk Drive (HDD) Seagate. Media penyimpanan magnetik non-volatil berkapasitas besar " +
                "dan ekonomis.",
                new[]
                {
                    new SpecEntry("Merek", "Seagate", ""),
                    new SpecEntry("Tipe", "HDD", ""),
                });

            var ssd = Item("Item_Ssd", "SSD NVMe M.2", M_Ssd,
                "SSD dengan form factor M.2 dan antarmuka NVMe. Penyimpanan solid-state berkecepatan tinggi " +
                "yang terhubung langsung ke jalur PCIe.",
                new[]
                {
                    new SpecEntry("Tipe", "SSD", ""),
                    new SpecEntry("Interface", "NVMe", ""),
                    new SpecEntry("Form", "M.2", ""),
                });

            var coolingFan = Item("Item_CoolingFan", "Kipas Pendingin Laptop", M_CoolingFan,
                "Kipas pendingin (cooling fan) laptop. Membuang panas dari komponen internal agar suhu " +
                "tetap aman saat beban tinggi.",
                new SpecEntry[0]);

            var usb = Item("Item_Usb", "USB Flashdisk", M_Usb,
                "USB flash drive (flashdisk). Penyimpanan portabel berbasis flash yang terhubung lewat " +
                "port USB.",
                new[]
                {
                    new SpecEntry("Koneksi", "USB", ""),
                });

            var printer = Item("Item_Printer", "Printer Canon", M_Printer,
                "Printer Canon. Perangkat output yang mencetak dokumen atau gambar digital ke media kertas.",
                new[]
                {
                    new SpecEntry("Merek", "Canon", ""),
                    new SpecEntry("Tipe", "Printer", ""),
                });

            var ledKeyboard = Item("Item_LedKeyboard", "Keyboard LED (RGB)", M_LedKeyboard,
                "Keyboard dengan lampu latar LED. Papan ketik untuk input teks dengan pencahayaan tombol.",
                new[]
                {
                    new SpecEntry("Fitur", "LED backlight", ""),
                });

            var wacom = Item("Item_Wacom", "Pen Tablet Wacom Intuos", M_Wacom,
                "Pen tablet Wacom Intuos. Perangkat input grafis untuk menggambar dan mendesain secara " +
                "digital dengan pena stylus.",
                new[]
                {
                    new SpecEntry("Merek", "Wacom", ""),
                    new SpecEntry("Seri", "Intuos", ""),
                });

            var headphone = Item("Item_Headphone", "Headphone Beats Studio 3", M_Headphone,
                "Headphone Beats Studio 3. Perangkat output audio yang dikenakan di kepala untuk " +
                "mendengarkan suara secara personal.",
                new[]
                {
                    new SpecEntry("Merek", "Beats", ""),
                    new SpecEntry("Seri", "Studio 3", ""),
                });

            var microphone = Item("Item_Microphone", "Mikrofon + Stand", M_Microphone,
                "Mikrofon beserta stand. Perangkat input audio yang mengubah gelombang suara menjadi " +
                "sinyal listrik.",
                new SpecEntry[0]);

            var monitorHp = Item("Item_MonitorHp", "Monitor HP", M_MonitorHp,
                "Monitor HP. Layar output visual yang menampilkan gambar dari kartu grafis.",
                new[]
                {
                    new SpecEntry("Merek", "HP", ""),
                    new SpecEntry("Tipe", "Monitor", ""),
                });

            var mouse = Item("Item_Mouse", "Mouse Nirkabel", M_Mouse,
                "Mouse nirkabel (wireless). Perangkat penunjuk untuk menggerakkan kursor dan berinteraksi " +
                "dengan antarmuka.",
                new[]
                {
                    new SpecEntry("Koneksi", "Wireless", ""),
                });

            var vgaToHdmi = Item("Item_VgaToHdmi", "Konektor HDMI", M_VgaToHdmi,
                "Konektor/adapter HDMI. Menghubungkan sumber video ke layar melalui antarmuka HDMI.",
                new[]
                {
                    new SpecEntry("Antarmuka", "HDMI", ""),
                });

            var dataCenterRack = Item("Item_DataCenterRack", "Rak Server (Data Center)", M_DataCenterRack,
                "Rak server data center. Kerangka standar untuk memasang dan menata banyak server serta " +
                "perangkat jaringan dalam satu tempat.",
                new SpecEntry[0]);

            var workstation = Item("Item_Workstation", "Workstation PC", M_Workstation,
                "Workstation PC. Komputer berperforma tinggi untuk pekerjaan berat seperti rendering, " +
                "simulasi, dan komputasi profesional.",
                new SpecEntry[0]);

            var laptop = Item("Item_Laptop", "Laptop", M_Laptop,
                "Laptop. Komputer portabel yang menyatukan layar, keyboard, dan seluruh komponen dalam " +
                "satu unit.",
                new SpecEntry[0]);

            var macMini = Item("Item_MacMini", "Apple Mac mini", M_MacMini,
                "Apple Mac mini. Komputer desktop ringkas tanpa layar dan keyboard bawaan.",
                new[]
                {
                    new SpecEntry("Merek", "Apple", ""),
                });

            var macbookPro = Item("Item_MacbookPro", "Apple MacBook Pro", M_MacbookPro,
                "Apple MacBook Pro. Laptop kelas profesional buatan Apple.",
                new[]
                {
                    new SpecEntry("Merek", "Apple", ""),
                });

            var ipad = Item("Item_Ipad", "Apple iPad Pro (2020)", M_Ipad,
                "Apple iPad Pro. Komputer tablet layar sentuh untuk kreativitas dan produktivitas mobile.",
                new[]
                {
                    new SpecEntry("Merek", "Apple", ""),
                    new SpecEntry("Tahun", "2020", ""),
                });

            // Orientation fixes — flagged as "terbalik" (upside-down) during Play review. Starting guess;
            // adjust each in the Editor / SliceBuilder and rerun Build Slice.
            foreach (var it in new[] { motherboard, moboAsus, cpuAmd, printer, router, laptop })
            {
                it.modelRotationEuler = FlipUpsideDown;
                EditorUtility.SetDirty(it);
            }

            var pc = Category("Cat_PC", "Komponen PC",
                new[] { motherboard, moboAsus, cpuAmd, ram, vga, psu, hdd, ssd, coolingFan, usb });
            var peripheral = Category("Cat_Peripheral", "Peripheral",
                new[] { keyboard, ledKeyboard, monitor, monitorHp, mouse, speaker, headphone, printer, wacom, microphone, vgaToHdmi });
            var network = Category("Cat_Network", "Jaringan",
                new[] { router, dataCenterRack });
            var device = Category("Cat_Device", "Komputer & Perangkat",
                new[] { workstation, laptop, macMini, macbookPro, ipad });

            return new List<HardwareCategory> { pc, peripheral, network, device };
        }

        static HardwareItem Item(string assetName, string display, string modelPath, string desc, SpecEntry[] specs,
            Vector3 rotation = default)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (model == null)
                Debug.LogWarning($"[Knowledge-Hardware] Model not found (item still created, no 3D): {modelPath}");

            string path = $"{Root}/Data/Items/{assetName}.asset";
            var it = AssetDatabase.LoadAssetAtPath<HardwareItem>(path);
            if (it == null)
            {
                it = ScriptableObject.CreateInstance<HardwareItem>();
                AssetDatabase.CreateAsset(it, path);
            }
            it.displayName = display;
            it.description = desc;
            it.modelPrefab = model;
            it.specs = new List<SpecEntry>(specs);
            it.modelRotationEuler = rotation;
            EditorUtility.SetDirty(it);
            return it;
        }

        static HardwareCategory Category(string assetName, string name, HardwareItem[] items)
        {
            string path = $"{Root}/Data/Categories/{assetName}.asset";
            var cat = AssetDatabase.LoadAssetAtPath<HardwareCategory>(path);
            if (cat == null)
            {
                cat = ScriptableObject.CreateInstance<HardwareCategory>();
                AssetDatabase.CreateAsset(cat, path);
            }
            cat.categoryName = name;
            cat.items = new List<HardwareItem>(items);
            EditorUtility.SetDirty(cat);
            return cat;
        }

        // ---------- UI prefabs ----------

        // Card: thumbnail area on top, name below. GridLayoutGroup (in MenuPanel) governs cell size,
        // so the card's own size is just a sensible default; internals anchor so they scale with the cell.
        static GameObject BuildHardwareButtonPrefab()
        {
            var go = new GameObject("HardwareCard", typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(330, 180);

            var img = go.AddComponent<Image>();
            img.color = CardBg;
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            var hb = go.AddComponent<HardwareButton>();

            // Thumbnail (top, leaves room for the name strip at the bottom).
            var iconGo = new GameObject("Icon", typeof(RectTransform));
            iconGo.transform.SetParent(go.transform, false);
            var iconRt = (RectTransform)iconGo.transform;
            iconRt.anchorMin = new Vector2(0, 1);
            iconRt.anchorMax = new Vector2(1, 1);
            iconRt.pivot = new Vector2(0.5f, 1);
            iconRt.sizeDelta = new Vector2(-24, 118);
            iconRt.anchoredPosition = new Vector2(0, -12);
            var icon = iconGo.AddComponent<Image>();
            icon.color = CardThumbBg; // placeholder until a thumbnail is assigned (increment 2)
            icon.preserveAspect = true;
            hb.icon = icon;

            // Name strip (bottom).
            var label = Text("Label", go.transform, "Item", 22, TextAlignmentOptions.Center);
            label.color = MenuText;
            var lrt = (RectTransform)label.transform;
            lrt.anchorMin = new Vector2(0, 0);
            lrt.anchorMax = new Vector2(1, 0);
            lrt.pivot = new Vector2(0.5f, 0);
            lrt.sizeDelta = new Vector2(-20, 50);
            lrt.anchoredPosition = new Vector2(0, 8);
            hb.label = label;

            var le = go.AddComponent<LayoutElement>();
            le.minHeight = 180;
            le.minWidth = 330;

            return SaveUIPrefab(go, "HardwareButton");
        }

        static GameObject BuildSpecRowPrefab()
        {
            var go = new GameObject("SpecRow", typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(520, 40);

            var hlg = go.AddComponent<HorizontalLayoutGroup>();
            hlg.childControlWidth = true;
            hlg.childForceExpandWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandHeight = true;

            var le = go.AddComponent<LayoutElement>();
            le.minHeight = 40;

            var sr = go.AddComponent<SpecRow>();
            var lbl = Text("Label", go.transform, "Label", 24, TextAlignmentOptions.Left);
            var val = Text("Value", go.transform, "Value", 24, TextAlignmentOptions.Right);
            sr.labelText = lbl;
            sr.valueText = val;

            return SaveUIPrefab(go, "SpecRow");
        }

        static GameObject SaveUIPrefab(GameObject go, string name)
        {
            string path = $"{Root}/Prefabs/UI/{name}.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        // ---------- Scene ----------

        static void BuildScene(List<HardwareCategory> categories, GameObject btnPrefab, GameObject rowPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            var stage = new GameObject("StageAnchor");
            stage.transform.position = Vector3.zero;

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.06f, 0.07f, 0.1f);
            camGo.transform.position = new Vector3(0f, 1f, -4f);
            camGo.transform.LookAt(stage.transform);
            var orbit = camGo.AddComponent<OrbitCamera>();
            orbit.target = stage.transform;

            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            var uiModule = esGo.AddComponent<InputSystemUIInputModule>();
            uiModule.AssignDefaultActions();

            var canvasGo = new GameObject("Canvas", typeof(RectTransform));
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            // Match both axes so UI doesn't shrink on tall/narrow phone aspect ratios (default match=0
            // only tracks width → tiny UI in landscape on 20:9 devices).
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            var systemsGo = new GameObject("Systems");
            var hotspot = systemsGo.AddComponent<HotspotController>();
            hotspot.cam = cam;

            // ----- Menu panel (scrollable, multi-category) -----
            var menuGo = Panel("MenuPanel", canvas.transform, MenuBg);
            var menu = menuGo.AddComponent<MenuPanel>();
            var menuTitle = Text("Title", menuGo.transform, "Ensiklopedia Hardware", 56, TextAlignmentOptions.Center);
            menuTitle.color = MenuText;
            menuTitle.fontStyle = FontStyles.Bold;
            AnchorTop(menuTitle.gameObject, 100, 40);
            menu.titleText = menuTitle;

            // ScrollRect
            var scrollGo = new GameObject("ScrollView", typeof(RectTransform));
            scrollGo.transform.SetParent(menuGo.transform, false);
            var scrollRt = (RectTransform)scrollGo.transform;
            scrollRt.anchorMin = new Vector2(0.5f, 0);
            scrollRt.anchorMax = new Vector2(0.5f, 1);
            scrollRt.pivot = new Vector2(0.5f, 0.5f);
            scrollRt.sizeDelta = new Vector2(760, -220);
            scrollRt.anchoredPosition = new Vector2(0, -50);
            var scroll = scrollGo.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Elastic;
            scroll.scrollSensitivity = 30f;

            var viewport = new GameObject("Viewport", typeof(RectTransform));
            viewport.transform.SetParent(scrollGo.transform, false);
            StretchFull(viewport);
            viewport.AddComponent<RectMask2D>();
            var vpImg = viewport.AddComponent<Image>(); // raycast target so drag-to-scroll registers
            vpImg.color = new Color(1f, 1f, 1f, 0.01f); // near-invisible on the light menu, still raycastable

            var contentGo = new GameObject("Content", typeof(RectTransform));
            contentGo.transform.SetParent(viewport.transform, false);
            var contentRt = (RectTransform)contentGo.transform;
            contentRt.anchorMin = new Vector2(0, 1);
            contentRt.anchorMax = new Vector2(1, 1);
            contentRt.pivot = new Vector2(0.5f, 1);
            contentRt.anchoredPosition = Vector2.zero;
            // A fresh RectTransform defaults sizeDelta to (100,100); with stretch-X that makes
            // Content 100px wider than the viewport and the left edge gets masked. Pin width to 0.
            contentRt.sizeDelta = Vector2.zero;
            var cvlg = contentGo.AddComponent<VerticalLayoutGroup>();
            cvlg.spacing = 10;
            cvlg.padding = new RectOffset(20, 20, 20, 20);
            cvlg.childAlignment = TextAnchor.UpperCenter;
            cvlg.childControlWidth = true;
            cvlg.childForceExpandWidth = true;
            cvlg.childControlHeight = true;
            cvlg.childForceExpandHeight = false;
            var fitter = contentGo.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = (RectTransform)viewport.transform;
            scroll.content = contentRt;
            menu.itemContainer = contentGo.transform;
            menu.hardwareButtonPrefab = btnPrefab;

            // ----- Viewer panel (transparent root so 3D shows through) -----
            var viewerGo = new GameObject("ViewerPanel", typeof(RectTransform));
            viewerGo.transform.SetParent(canvas.transform, false);
            StretchFull(viewerGo);
            var viewer = viewerGo.AddComponent<ViewerPanel>();
            var explodedView = viewerGo.AddComponent<ExplodedView>();

            // Top bar
            var topBar = new GameObject("TopBar", typeof(RectTransform));
            topBar.transform.SetParent(viewerGo.transform, false);
            AnchorTop(topBar, 70, 0);
            topBar.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.14f, 0.85f);

            var backBtn = MakeButton("BackButton", topBar.transform, "< Kembali");
            var backRt = (RectTransform)backBtn.transform;
            backRt.anchorMin = new Vector2(0, 0.5f);
            backRt.anchorMax = new Vector2(0, 0.5f);
            backRt.pivot = new Vector2(0, 0.5f);
            backRt.sizeDelta = new Vector2(200, 54);
            backRt.anchoredPosition = new Vector2(20, 0);

            var viewerTitle = Text("Title", topBar.transform, "—", 34, TextAlignmentOptions.Center);
            var vtRt = (RectTransform)viewerTitle.transform;
            vtRt.anchorMin = new Vector2(0.5f, 0.5f);
            vtRt.anchorMax = new Vector2(0.5f, 0.5f);
            vtRt.pivot = new Vector2(0.5f, 0.5f);
            vtRt.sizeDelta = new Vector2(700, 60);
            vtRt.anchoredPosition = Vector2.zero;
            viewer.titleText = viewerTitle;

            // Tab bar
            var tabBar = new GameObject("TabBar", typeof(RectTransform));
            tabBar.transform.SetParent(viewerGo.transform, false);
            var tabRt = (RectTransform)tabBar.transform;
            tabRt.anchorMin = new Vector2(0, 1);
            tabRt.anchorMax = new Vector2(1, 1);
            tabRt.pivot = new Vector2(0.5f, 1);
            tabRt.sizeDelta = new Vector2(0, 56);
            tabRt.anchoredPosition = new Vector2(0, -72);
            var tabHlg = tabBar.AddComponent<HorizontalLayoutGroup>();
            tabHlg.spacing = 8;
            tabHlg.padding = new RectOffset(20, 20, 4, 4);
            tabHlg.childControlWidth = true;
            tabHlg.childForceExpandWidth = true;
            tabHlg.childControlHeight = true;
            tabHlg.childForceExpandHeight = true;

            var tabButtons = new Button[4];
            tabButtons[0] = MakeButton("Tab_Info", tabBar.transform, "Info");
            tabButtons[1] = MakeButton("Tab_Rotate", tabBar.transform, "Putar");
            tabButtons[2] = MakeButton("Tab_Exploded", tabBar.transform, "Bongkar");
            tabButtons[3] = MakeButton("Tab_Hotspot", tabBar.transform, "Titik Info");

            // Content area (right side)
            var content = new GameObject("ContentArea", typeof(RectTransform));
            content.transform.SetParent(viewerGo.transform, false);
            var caRt = (RectTransform)content.transform;
            caRt.anchorMin = new Vector2(1, 0);
            caRt.anchorMax = new Vector2(1, 1);
            caRt.pivot = new Vector2(1, 0.5f);
            caRt.sizeDelta = new Vector2(600, -180);
            caRt.anchoredPosition = new Vector2(-10, -80);

            // Info panel
            var infoPanel = Panel("InfoPanel", content.transform, new Color(0.08f, 0.09f, 0.12f, 0.9f));
            var desc = Text("Description", infoPanel.transform, "", 24, TextAlignmentOptions.TopLeft);
            var descRt = (RectTransform)desc.transform;
            descRt.anchorMin = new Vector2(0, 1);
            descRt.anchorMax = new Vector2(1, 1);
            descRt.pivot = new Vector2(0.5f, 1);
            descRt.sizeDelta = new Vector2(-40, 260);
            descRt.anchoredPosition = new Vector2(0, -20);
            viewer.descriptionText = desc;

            var specContainer = new GameObject("SpecContainer", typeof(RectTransform));
            specContainer.transform.SetParent(infoPanel.transform, false);
            var scRt = (RectTransform)specContainer.transform;
            scRt.anchorMin = new Vector2(0, 0);
            scRt.anchorMax = new Vector2(1, 1);
            scRt.offsetMin = new Vector2(20, 20);
            scRt.offsetMax = new Vector2(-20, -300);
            var svlg = specContainer.AddComponent<VerticalLayoutGroup>();
            svlg.spacing = 6;
            svlg.childControlHeight = true;
            svlg.childForceExpandHeight = false;
            svlg.childControlWidth = true;
            svlg.childForceExpandWidth = true;
            viewer.specContainer = specContainer.transform;
            viewer.specRowPrefab = rowPrefab;

            // Rotate panel
            var rotatePanel = Panel("RotatePanel", content.transform, new Color(0.08f, 0.09f, 0.12f, 0.9f));
            var rotateHint = Text("Hint", rotatePanel.transform,
                "Seret untuk memutar.\nCubit (pinch) atau scroll untuk zoom.", 26, TextAlignmentOptions.Center);
            StretchFull(rotateHint.gameObject);
            var resetBtn = MakeButton("ResetView", rotatePanel.transform, "Atur Ulang");
            var resetRt = (RectTransform)resetBtn.transform;
            resetRt.anchorMin = new Vector2(0.5f, 0);
            resetRt.anchorMax = new Vector2(0.5f, 0);
            resetRt.pivot = new Vector2(0.5f, 0);
            resetRt.sizeDelta = new Vector2(220, 56);
            resetRt.anchoredPosition = new Vector2(0, 30);

            // Exploded panel
            var explodedPanel = Panel("ExplodedPanel", content.transform, new Color(0.08f, 0.09f, 0.12f, 0.9f));
            var explodeLabel = Text("Label", explodedPanel.transform, "Tampilan Bongkar", 28, TextAlignmentOptions.Center);
            AnchorTop(explodeLabel.gameObject, 60, 30);
            var slider = BuildSlider(explodedPanel.transform);
            var sliderRt = (RectTransform)slider.transform;
            sliderRt.anchorMin = new Vector2(0.5f, 0.5f);
            sliderRt.anchorMax = new Vector2(0.5f, 0.5f);
            sliderRt.pivot = new Vector2(0.5f, 0.5f);
            sliderRt.anchoredPosition = Vector2.zero;
            viewer.explodeSlider = slider;
            viewer.explodedView = explodedView;

            // Hotspot panel
            var hotspotPanel = Panel("HotspotPanel", content.transform, new Color(0.08f, 0.09f, 0.12f, 0.9f));
            var hotspotHint = Text("Hint", hotspotPanel.transform,
                "Klik bagian model untuk melihat penjelasannya.", 26, TextAlignmentOptions.Center);
            StretchFull(hotspotHint.gameObject);

            // Tooltip
            var tooltipGo = new GameObject("HotspotTooltip", typeof(RectTransform));
            tooltipGo.transform.SetParent(canvas.transform, false);
            var tooltip = tooltipGo.AddComponent<HotspotTooltip>();
            var ttPanel = Panel("Root", tooltipGo.transform, new Color(0.05f, 0.05f, 0.08f, 0.95f));
            var ttRt = (RectTransform)ttPanel.transform;
            ttRt.anchorMin = Vector2.zero;
            ttRt.anchorMax = Vector2.zero;
            ttRt.pivot = new Vector2(0, 1);
            ttRt.sizeDelta = new Vector2(360, 160);
            var ttLabel = Text("Label", ttPanel.transform, "Label", 26, TextAlignmentOptions.TopLeft);
            AnchorTop(ttLabel.gameObject, 40, 8);
            var ttLabelRt = (RectTransform)ttLabel.transform;
            ttLabelRt.offsetMin = new Vector2(12, ttLabelRt.offsetMin.y);
            var ttBody = Text("Body", ttPanel.transform, "Body", 20, TextAlignmentOptions.TopLeft);
            var ttBodyRt = (RectTransform)ttBody.transform;
            ttBodyRt.anchorMin = Vector2.zero;
            ttBodyRt.anchorMax = Vector2.one;
            ttBodyRt.offsetMin = new Vector2(12, 12);
            ttBodyRt.offsetMax = new Vector2(-12, -50);
            tooltip.root = ttPanel;
            tooltip.rect = (RectTransform)tooltipGo.transform;
            tooltip.labelText = ttLabel;
            tooltip.bodyText = ttBody;
            hotspot.tooltip = tooltip;

            // Tab controller
            var tabController = viewerGo.AddComponent<TabController>();
            tabController.panels = new[] { infoPanel, rotatePanel, explodedPanel, hotspotPanel };
            tabController.tabButtons = tabButtons;
            tabController.hotspot = hotspot;
            viewer.tabController = tabController;

            viewer.backButton = backBtn;
            viewer.resetViewButton = resetBtn;
            viewer.orbitCamera = orbit;

            // App controller
            var appGo = new GameObject("App");
            var app = appGo.AddComponent<AppController>();
            app.categories = categories;
            app.menuPanel = menu;
            app.viewerPanel = viewer;
            app.stageAnchor = stage.transform;
            app.orbitCamera = orbit;
            app.explodedView = explodedView;
            app.hotspotController = hotspot;
            viewer.appController = app;

            viewerGo.SetActive(false); // AppController.Start shows the menu

            string scenePath = $"{Root}/Scenes/Main.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            AddToBuildSettings(scenePath);
        }

        // ---------- UI helpers ----------

        static GameObject Panel(string name, Transform parent, Color bg)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            StretchFull(go);
            go.AddComponent<Image>().color = bg;
            return go;
        }

        static TextMeshProUGUI Text(string name, Transform parent, string content, float size, TextAlignmentOptions align)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            t.text = content;
            t.fontSize = size;
            t.alignment = align;
            t.color = Color.white;
            return t;
        }

        static Button MakeButton(string name, Transform parent, string content)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.22f, 0.24f, 0.32f, 1f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            var label = Text("Label", go.transform, content, 24, TextAlignmentOptions.Center);
            StretchFull(label.gameObject);
            return btn;
        }

        static Slider BuildSlider(Transform parent)
        {
            var go = new GameObject("ExplodeSlider", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            ((RectTransform)go.transform).sizeDelta = new Vector2(440, 30);
            var slider = go.AddComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.wholeNumbers = false;
            slider.direction = Slider.Direction.LeftToRight;

            var bg = new GameObject("Background", typeof(RectTransform));
            bg.transform.SetParent(go.transform, false);
            StretchFull(bg);
            bg.AddComponent<Image>().color = new Color(0.3f, 0.3f, 0.34f, 1f);

            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            var faRt = (RectTransform)fillArea.transform;
            faRt.anchorMin = new Vector2(0, 0.25f);
            faRt.anchorMax = new Vector2(1, 0.75f);
            faRt.offsetMin = new Vector2(5, 0);
            faRt.offsetMax = new Vector2(-15, 0);
            var fill = new GameObject("Fill", typeof(RectTransform));
            fill.transform.SetParent(fillArea.transform, false);
            var fillRt = (RectTransform)fill.transform;
            fillRt.sizeDelta = new Vector2(10, 0);
            fill.AddComponent<Image>().color = new Color(0.4f, 0.7f, 1f, 1f);

            var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(go.transform, false);
            var haRt = (RectTransform)handleArea.transform;
            haRt.anchorMin = Vector2.zero;
            haRt.anchorMax = Vector2.one;
            haRt.offsetMin = new Vector2(10, 0);
            haRt.offsetMax = new Vector2(-10, 0);
            var handle = new GameObject("Handle", typeof(RectTransform));
            handle.transform.SetParent(handleArea.transform, false);
            var handleRt = (RectTransform)handle.transform;
            handleRt.sizeDelta = new Vector2(24, 0);
            var handleImg = handle.AddComponent<Image>();
            handleImg.color = Color.white;

            slider.fillRect = fillRt;
            slider.handleRect = handleRt;
            slider.targetGraphic = handleImg;
            slider.value = 0f;
            return slider;
        }

        static RectTransform StretchFull(GameObject go)
        {
            var rt = go.GetComponent<RectTransform>();
            if (rt == null) rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return rt;
        }

        static void AnchorTop(GameObject go, float height, float topMargin)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.sizeDelta = new Vector2(0, height);
            rt.anchoredPosition = new Vector2(0, -topMargin);
        }

        // ---------- misc ----------

        static void AddToBuildSettings(string scenePath)
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (scenes.Exists(s => s.path == scenePath)) return;
            scenes.Insert(0, new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = Path.GetDirectoryName(path).Replace("\\", "/");
            var leaf = Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }
}
