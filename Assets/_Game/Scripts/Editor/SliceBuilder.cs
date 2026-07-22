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
    /// One-shot generator: SO data (12-item-ready, currently the 7 with .fbx), UI prefabs, and a
    /// fully-wired Main.unity with a scrollable multi-category menu. Re-runnable (overwrites).
    /// Model refs point straight at the imported .fbx assets — no placeholder prefabs.
    /// onClick handlers are wired at RUNTIME (Start), so only object references get serialized.
    /// </summary>
    public static class SliceBuilder
    {
        const string Root = "Assets/_Game";

        // Best available file per hardware (only .fbx-backed items for now).
        const string M_Motherboard = Root + "/Models/Motherboard/x570-prime-motherboard-hq-pbr/source/X570Asus.fbx";
        const string M_Ram = Root + "/Models/Ram/crucial-8-gb-ddr4-2133-ram/source/RAM.fbx";
        const string M_Vga = Root + "/Models/Vga/geforce-rtx-3080-graphics-card/source/model.fbx";
        const string M_Keyboard = Root + "/Models/Keyboard/44-keyboard-by-datsketch/lowprofilemechanicalkeyboard.fbx";
        const string M_Monitor = Root + "/Models/Monitor/m79xm3vymdxc-monitor/monitor.fbx";
        const string M_Speaker = Root + "/Models/Speaker/oogou-a52-speakers-black-and-white/source/OOGOU A52 Speakers B_W.fbx";
        const string M_Router = Root + "/Models/router-20/source/Router/Router.fbx";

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

            var pc = Category("Cat_PC", "Komponen PC", new[] { motherboard, ram, vga });
            var peripheral = Category("Cat_Peripheral", "Peripheral", new[] { keyboard, monitor, speaker });
            var network = Category("Cat_Network", "Jaringan", new[] { router });

            return new List<HardwareCategory> { pc, peripheral, network };
        }

        static HardwareItem Item(string assetName, string display, string modelPath, string desc, SpecEntry[] specs)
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

        static GameObject BuildHardwareButtonPrefab()
        {
            var go = new GameObject("HardwareButton", typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(440, 72);

            var img = go.AddComponent<Image>();
            img.color = new Color(0.2f, 0.2f, 0.28f, 1f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            var hb = go.AddComponent<HardwareButton>();

            var label = Text("Label", go.transform, "Item", 28, TextAlignmentOptions.Left);
            var lrt = StretchFull(label.gameObject);
            lrt.offsetMin = new Vector2(20, 0);
            lrt.offsetMax = new Vector2(-20, 0);
            hb.label = label;

            var le = go.AddComponent<LayoutElement>();
            le.minHeight = 72;
            le.preferredWidth = 440;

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
            canvasGo.AddComponent<GraphicRaycaster>();

            var systemsGo = new GameObject("Systems");
            var hotspot = systemsGo.AddComponent<HotspotController>();
            hotspot.cam = cam;

            // ----- Menu panel (scrollable, multi-category) -----
            var menuGo = Panel("MenuPanel", canvas.transform, new Color(0.08f, 0.09f, 0.12f, 1f));
            var menu = menuGo.AddComponent<MenuPanel>();
            var menuTitle = Text("Title", menuGo.transform, "Knowledge Hardware", 56, TextAlignmentOptions.Center);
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
            vpImg.color = new Color(0.1f, 0.11f, 0.15f, 0.4f);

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
            tabButtons[1] = MakeButton("Tab_Rotate", tabBar.transform, "Rotate");
            tabButtons[2] = MakeButton("Tab_Exploded", tabBar.transform, "Exploded");
            tabButtons[3] = MakeButton("Tab_Hotspot", tabBar.transform, "Hotspot");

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
                "Seret (drag) untuk memutar.\nScroll untuk zoom.", 26, TextAlignmentOptions.Center);
            StretchFull(rotateHint.gameObject);
            var resetBtn = MakeButton("ResetView", rotatePanel.transform, "Reset View");
            var resetRt = (RectTransform)resetBtn.transform;
            resetRt.anchorMin = new Vector2(0.5f, 0);
            resetRt.anchorMax = new Vector2(0.5f, 0);
            resetRt.pivot = new Vector2(0.5f, 0);
            resetRt.sizeDelta = new Vector2(220, 56);
            resetRt.anchoredPosition = new Vector2(0, 30);

            // Exploded panel
            var explodedPanel = Panel("ExplodedPanel", content.transform, new Color(0.08f, 0.09f, 0.12f, 0.9f));
            var explodeLabel = Text("Label", explodedPanel.transform, "Exploded View", 28, TextAlignmentOptions.Center);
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
