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
    /// One-shot generator for the vertical slice: SO data, placeholder primitive model prefabs,
    /// UI prefabs, and a fully-wired Main.unity. Re-runnable (overwrites). Run via the Tools menu.
    /// onClick handlers are wired at RUNTIME (TabController/ViewerPanel Start) so nothing here
    /// depends on serializing UnityEvents — only object references, which the scene serializes.
    /// </summary>
    public static class SliceBuilder
    {
        const string Root = "Assets/_Game";

        [MenuItem("Tools/Knowledge-Hardware/Build Slice")]
        public static void BuildSlice()
        {
            EnsureFolder($"{Root}/Data/Categories");
            EnsureFolder($"{Root}/Data/Items");
            EnsureFolder($"{Root}/Prefabs/Models/Materials");
            EnsureFolder($"{Root}/Prefabs/UI");
            EnsureFolder($"{Root}/Scenes");

            var btnPrefab = BuildHardwareButtonPrefab();
            var rowPrefab = BuildSpecRowPrefab();

            var mouse = BuildMouseModel();
            var keyboard = BuildKeyboardModel();
            var headset = BuildHeadsetModel();

            var items = BuildItems(mouse, keyboard, headset);
            var category = BuildCategory(items);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            BuildScene(category, btnPrefab, rowPrefab);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Knowledge-Hardware] Slice built. Open Assets/_Game/Scenes/Main.unity and press Play.");
        }

        // ---------- Data (ScriptableObjects) ----------

        static HardwareItem[] BuildItems(GameObject mouse, GameObject keyboard, GameObject headset)
        {
            var mouseItem = Item("Item_Mouse", "Mouse Gaming",
                "Perangkat penunjuk (pointing device) yang mengubah gerakan tangan menjadi gerakan kursor. " +
                "Sensor optik membaca permukaan, tombol mengirim klik, scroll wheel menggulir konten.",
                mouse,
                new[]
                {
                    new SpecEntry("Sensor", "Optical", ""),
                    new SpecEntry("DPI", "16000", "dpi"),
                    new SpecEntry("Tombol", "6", ""),
                    new SpecEntry("Koneksi", "USB 2.0", ""),
                    new SpecEntry("Polling Rate", "1000", "Hz"),
                });

            var keyboardItem = Item("Item_Keyboard", "Keyboard Mekanik",
                "Papan ketik dengan switch mekanik per tombol. Setiap penekanan menutup sirkuit dan " +
                "mengirim scancode ke komputer melalui controller keyboard.",
                keyboard,
                new[]
                {
                    new SpecEntry("Switch", "Mechanical", ""),
                    new SpecEntry("Layout", "TKL", ""),
                    new SpecEntry("Tombol", "87", ""),
                    new SpecEntry("Koneksi", "USB-C", ""),
                });

            var headsetItem = Item("Item_Headset", "Headset",
                "Perangkat audio gabungan headphone dan mikrofon. Driver mengubah sinyal listrik jadi " +
                "suara; mikrofon menangkap suara jadi sinyal listrik.",
                headset,
                new[]
                {
                    new SpecEntry("Driver", "50", "mm"),
                    new SpecEntry("Frekuensi", "20-20000", "Hz"),
                    new SpecEntry("Mikrofon", "Detachable", ""),
                    new SpecEntry("Koneksi", "3.5mm / USB", ""),
                });

            return new[] { mouseItem, keyboardItem, headsetItem };
        }

        static HardwareItem Item(string assetName, string display, string desc, GameObject prefab, SpecEntry[] specs)
        {
            string path = $"{Root}/Data/Items/{assetName}.asset";
            var it = AssetDatabase.LoadAssetAtPath<HardwareItem>(path);
            if (it == null)
            {
                it = ScriptableObject.CreateInstance<HardwareItem>();
                AssetDatabase.CreateAsset(it, path);
            }
            it.displayName = display;
            it.description = desc;
            it.modelPrefab = prefab;
            it.specs = new List<SpecEntry>(specs);
            EditorUtility.SetDirty(it);
            return it;
        }

        static HardwareCategory BuildCategory(HardwareItem[] items)
        {
            string path = $"{Root}/Data/Categories/Cat_Peripherals.asset";
            var cat = AssetDatabase.LoadAssetAtPath<HardwareCategory>(path);
            if (cat == null)
            {
                cat = ScriptableObject.CreateInstance<HardwareCategory>();
                AssetDatabase.CreateAsset(cat, path);
            }
            cat.categoryName = "Peripheral Komputer";
            cat.items = new List<HardwareItem>(items);
            EditorUtility.SetDirty(cat);
            return cat;
        }

        // ---------- Placeholder model prefabs (primitives) ----------

        static GameObject BuildMouseModel()
        {
            var mBody = Mat(new Color(0.25f, 0.25f, 0.28f), "Mat_MouseBody");
            var mBtn = Mat(new Color(0.35f, 0.55f, 0.9f), "Mat_MouseButton");
            var mDark = Mat(new Color(0.1f, 0.1f, 0.1f), "Mat_Dark");

            var root = new GameObject("Model_Mouse");
            var t = root.transform;
            Part(t, PrimitiveType.Cube, "Body", new Vector3(0, 0, 0), new Vector3(0.6f, 0.3f, 1.0f),
                new Vector3(0, -1, 0), "Body", "Cangkang utama yang menampung sensor & PCB.", mBody);
            Part(t, PrimitiveType.Cube, "LeftButton", new Vector3(-0.15f, 0.18f, 0.35f), new Vector3(0.25f, 0.08f, 0.35f),
                new Vector3(-1, 0.5f, 1), "Left Button", "Klik kiri — aksi utama.", mBtn);
            Part(t, PrimitiveType.Cube, "RightButton", new Vector3(0.15f, 0.18f, 0.35f), new Vector3(0.25f, 0.08f, 0.35f),
                new Vector3(1, 0.5f, 1), "Right Button", "Klik kanan — menu konteks.", mBtn);
            Part(t, PrimitiveType.Cylinder, "ScrollWheel", new Vector3(0, 0.22f, 0.32f), new Vector3(0.08f, 0.06f, 0.08f),
                new Vector3(0, 1, 0.5f), "Scroll Wheel", "Menggulir konten & klik tengah.", mDark);
            Part(t, PrimitiveType.Capsule, "Cable", new Vector3(0, 0.05f, 0.7f), new Vector3(0.06f, 0.12f, 0.06f),
                new Vector3(0, 0, 1), "Cable", "Kabel USB penghubung ke komputer.", mDark);
            return SaveModelPrefab(root, "Model_Mouse");
        }

        static GameObject BuildKeyboardModel()
        {
            var mBase = Mat(new Color(0.2f, 0.2f, 0.22f), "Mat_KbBase");
            var mKey = Mat(new Color(0.6f, 0.6f, 0.65f), "Mat_KbKey");
            var mDark = Mat(new Color(0.1f, 0.1f, 0.1f), "Mat_Dark");

            var root = new GameObject("Model_Keyboard");
            var t = root.transform;
            Part(t, PrimitiveType.Cube, "Base", new Vector3(0, 0, 0), new Vector3(1.6f, 0.15f, 0.6f),
                new Vector3(0, -1, 0), "Base", "Casing & plate tempat switch dipasang.", mBase);
            Part(t, PrimitiveType.Cube, "Keycaps", new Vector3(0, 0.14f, 0), new Vector3(1.5f, 0.1f, 0.5f),
                new Vector3(0, 1, 0), "Keycaps", "Deretan tombol yang ditekan pengguna.", mKey);
            Part(t, PrimitiveType.Cube, "Spacebar", new Vector3(0, 0.14f, 0.18f), new Vector3(0.7f, 0.1f, 0.1f),
                new Vector3(0, 1, 1), "Spacebar", "Tombol spasi terpanjang, pakai stabilizer.", mKey);
            Part(t, PrimitiveType.Capsule, "Cable", new Vector3(0, 0.05f, -0.4f), new Vector3(0.05f, 0.12f, 0.05f),
                new Vector3(0, 0, -1), "Cable", "Kabel USB-C ke komputer.", mDark);
            return SaveModelPrefab(root, "Model_Keyboard");
        }

        static GameObject BuildHeadsetModel()
        {
            var mBand = Mat(new Color(0.2f, 0.2f, 0.22f), "Mat_HsBand");
            var mCup = Mat(new Color(0.5f, 0.2f, 0.2f), "Mat_HsCup");
            var mMic = Mat(new Color(0.1f, 0.1f, 0.1f), "Mat_Dark");

            var root = new GameObject("Model_Headset");
            var t = root.transform;
            Part(t, PrimitiveType.Cube, "Headband", new Vector3(0, 0.5f, 0), new Vector3(0.15f, 0.5f, 0.1f),
                new Vector3(0, 1, 0), "Headband", "Rangka penopang di atas kepala.", mBand);
            Part(t, PrimitiveType.Cylinder, "LeftCup", new Vector3(-0.5f, 0, 0), new Vector3(0.4f, 0.15f, 0.4f),
                new Vector3(-1, 0, 0), "Left Ear Cup", "Driver kiri — mengeluarkan suara.", mCup);
            Part(t, PrimitiveType.Cylinder, "RightCup", new Vector3(0.5f, 0, 0), new Vector3(0.4f, 0.15f, 0.4f),
                new Vector3(1, 0, 0), "Right Ear Cup", "Driver kanan — mengeluarkan suara.", mCup);
            Part(t, PrimitiveType.Capsule, "Microphone", new Vector3(-0.55f, -0.35f, 0.3f), new Vector3(0.05f, 0.2f, 0.05f),
                new Vector3(0, -1, 1), "Microphone", "Menangkap suara pengguna jadi sinyal listrik.", mMic);
            return SaveModelPrefab(root, "Model_Headset");
        }

        static void Part(Transform parent, PrimitiveType type, string name, Vector3 localPos, Vector3 localScale,
            Vector3 explodeDir, string label, string desc, Material mat)
        {
            var go = GameObject.CreatePrimitive(type); // keeps its collider — needed for hotspot raycast
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;

            var r = go.GetComponent<Renderer>();
            if (mat != null) r.sharedMaterial = mat;

            var hp = go.AddComponent<HardwarePart>();
            hp.partLabel = label;
            hp.partDescription = desc;
            hp.explodeDirection = explodeDir;
            hp.explodeDistance = 0.5f;
        }

        static GameObject SaveModelPrefab(GameObject root, string name)
        {
            string path = $"{Root}/Prefabs/Models/{name}.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        static Material Mat(Color c, string name)
        {
            string path = $"{Root}/Prefabs/Models/Materials/{name}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
            {
                ApplyColor(existing, c);
                return existing;
            }
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard"); // fallback if URP shader not found
            var m = new Material(shader);
            ApplyColor(m, c);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        static void ApplyColor(Material m, Color c)
        {
            m.color = c;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        }

        // ---------- UI prefabs ----------

        static GameObject BuildHardwareButtonPrefab()
        {
            var go = new GameObject("HardwareButton", typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(440, 72);

            var img = go.AddComponent<Image>();
            img.color = new Color(0.2f, 0.2f, 0.28f, 1f);
            go.AddComponent<Button>();
            var hb = go.AddComponent<HardwareButton>();

            var label = Text("Label", go.transform, "Item", 28, TextAlignmentOptions.Center);
            StretchFull(label.gameObject);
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

        static void BuildScene(HardwareCategory category, GameObject btnPrefab, GameObject rowPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Light
            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            // Stage anchor (model spawns here)
            var stage = new GameObject("StageAnchor");
            stage.transform.position = Vector3.zero;

            // Camera + orbit
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.06f, 0.07f, 0.1f);
            camGo.transform.position = new Vector3(0f, 1f, -4f);
            camGo.transform.LookAt(stage.transform);
            var orbit = camGo.AddComponent<OrbitCamera>();
            orbit.target = stage.transform;

            // EventSystem (new Input System UI module)
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            var uiModule = esGo.AddComponent<InputSystemUIInputModule>();
            uiModule.AssignDefaultActions(); // AddComponent leaves actions unassigned; this wires defaults

            // Canvas
            var canvasGo = new GameObject("Canvas", typeof(RectTransform));
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasGo.AddComponent<GraphicRaycaster>();

            // Systems (HotspotController lives here)
            var systemsGo = new GameObject("Systems");
            var hotspot = systemsGo.AddComponent<HotspotController>();
            hotspot.cam = cam;

            // ----- Menu panel -----
            var menuGo = Panel("MenuPanel", canvas.transform, new Color(0.08f, 0.09f, 0.12f, 1f));
            var menu = menuGo.AddComponent<MenuPanel>();
            var menuTitle = Text("Title", menuGo.transform, "Knowledge Hardware", 56, TextAlignmentOptions.Center);
            AnchorTop(menuTitle.gameObject, 100, 40);
            menu.titleText = menuTitle;

            var itemsGo = new GameObject("Items", typeof(RectTransform));
            itemsGo.transform.SetParent(menuGo.transform, false);
            var itemsRt = (RectTransform)itemsGo.transform;
            itemsRt.anchorMin = new Vector2(0.5f, 0.5f);
            itemsRt.anchorMax = new Vector2(0.5f, 0.5f);
            itemsRt.pivot = new Vector2(0.5f, 0.5f);
            itemsRt.sizeDelta = new Vector2(480, 600);
            itemsRt.anchoredPosition = new Vector2(0, -30);
            var vlg = itemsGo.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 16;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlHeight = false;
            vlg.childControlWidth = false;
            vlg.childForceExpandHeight = false;
            vlg.childForceExpandWidth = false;
            menu.itemContainer = itemsGo.transform;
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
            var topImg = topBar.AddComponent<Image>();
            topImg.color = new Color(0.1f, 0.1f, 0.14f, 0.85f);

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

            // Content area (right side, below top/tab bars)
            var content = new GameObject("ContentArea", typeof(RectTransform));
            content.transform.SetParent(viewerGo.transform, false);
            var contentRt = (RectTransform)content.transform;
            contentRt.anchorMin = new Vector2(1, 0);
            contentRt.anchorMax = new Vector2(1, 1);
            contentRt.pivot = new Vector2(1, 0.5f);
            contentRt.sizeDelta = new Vector2(600, -180);
            contentRt.anchoredPosition = new Vector2(-10, -80);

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
            var specRt = (RectTransform)specContainer.transform;
            specRt.anchorMin = new Vector2(0, 0);
            specRt.anchorMax = new Vector2(1, 1);
            specRt.offsetMin = new Vector2(20, 20);
            specRt.offsetMax = new Vector2(-20, -300);
            var specVlg = specContainer.AddComponent<VerticalLayoutGroup>();
            specVlg.spacing = 6;
            specVlg.childControlHeight = true;
            specVlg.childForceExpandHeight = false;
            specVlg.childControlWidth = true;
            specVlg.childForceExpandWidth = true;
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

            // Tooltip (child of Canvas so it floats over everything)
            var tooltipGo = new GameObject("HotspotTooltip", typeof(RectTransform));
            tooltipGo.transform.SetParent(canvas.transform, false);
            var tooltip = tooltipGo.AddComponent<HotspotTooltip>();
            var ttPanel = Panel("Root", tooltipGo.transform, new Color(0.05f, 0.05f, 0.08f, 0.95f));
            var ttRt = (RectTransform)ttPanel.transform;
            ttRt.anchorMin = new Vector2(0, 0);
            ttRt.anchorMax = new Vector2(0, 0);
            ttRt.pivot = new Vector2(0, 1);
            ttRt.sizeDelta = new Vector2(360, 160);
            var ttLabel = Text("Label", ttPanel.transform, "Label", 26, TextAlignmentOptions.TopLeft);
            AnchorTop(ttLabel.gameObject, 40, 8);
            var ttLabelRt = (RectTransform)ttLabel.transform;
            ttLabelRt.offsetMin = new Vector2(12, ttLabelRt.offsetMin.y);
            var ttBody = Text("Body", ttPanel.transform, "Body", 20, TextAlignmentOptions.TopLeft);
            var ttBodyRt = (RectTransform)ttBody.transform;
            ttBodyRt.anchorMin = new Vector2(0, 0);
            ttBodyRt.anchorMax = new Vector2(1, 1);
            ttBodyRt.offsetMin = new Vector2(12, 12);
            ttBodyRt.offsetMax = new Vector2(-12, -50);
            tooltip.root = ttPanel;
            tooltip.rect = (RectTransform)tooltipGo.transform;
            tooltip.labelText = ttLabel;
            tooltip.bodyText = ttBody;
            hotspot.tooltip = tooltip;

            // ----- Tab controller -----
            var tabController = viewerGo.AddComponent<TabController>();
            tabController.panels = new[] { infoPanel, rotatePanel, explodedPanel, hotspotPanel };
            tabController.tabButtons = tabButtons;
            tabController.hotspot = hotspot;
            viewer.tabController = tabController;

            // ViewerPanel nav refs (onClick wired at runtime in ViewerPanel.Start)
            viewer.backButton = backBtn;
            viewer.resetViewButton = resetBtn;
            viewer.orbitCamera = orbit;

            // ----- App controller (owner) -----
            var appGo = new GameObject("App");
            var app = appGo.AddComponent<AppController>();
            app.category = category;
            app.menuPanel = menu;
            app.viewerPanel = viewer;
            app.stageAnchor = stage.transform;
            app.orbitCamera = orbit;
            app.explodedView = explodedView;
            app.hotspotController = hotspot;
            viewer.appController = app;

            // Start hidden — AppController.Start() will show the menu.
            viewerGo.SetActive(false);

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
            var img = go.AddComponent<Image>();
            img.color = bg;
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
            var bgImg = bg.AddComponent<Image>();
            bgImg.color = new Color(0.3f, 0.3f, 0.34f, 1f);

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
            var fillImg = fill.AddComponent<Image>();
            fillImg.color = new Color(0.4f, 0.7f, 1f, 1f);

            var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(go.transform, false);
            var haRt = (RectTransform)handleArea.transform;
            haRt.anchorMin = new Vector2(0, 0);
            haRt.anchorMax = new Vector2(1, 1);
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
