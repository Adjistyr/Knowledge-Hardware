using System.Collections.Generic;
using UnityEngine;

namespace KnowledgeHardware
{
    /// <summary>
    /// App owner. Owns the Menu&lt;-&gt;Viewer switch and model spawning. Single scene, panel toggle
    /// (no scene loads) — selected item passed by direct reference, no cross-scene serialization.
    /// </summary>
    public class AppController : MonoBehaviour
    {
        public List<HardwareCategory> categories = new List<HardwareCategory>();

        public MenuPanel menuPanel;
        public ViewerPanel viewerPanel;

        public Transform stageAnchor;     // model spawns here (origin)
        public OrbitCamera orbitCamera;
        public ExplodedView explodedView;
        public HotspotController hotspotController;

        [Tooltip("Target max-dimension (world units) every spawned model is auto-scaled to fit.")]
        public float targetModelSize = 1.5f;

        GameObject _currentModel;

        void Start()
        {
            // Lock to landscape (both ways) at runtime — reliable regardless of Player Settings, which
            // still control the launch/splash orientation (set Default Orientation = Landscape there too).
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.orientation = ScreenOrientation.AutoRotation;

            if (menuPanel != null) menuPanel.Populate(categories, SelectItem);
            ShowMenu();
        }

        public void ShowMenu()
        {
            if (menuPanel != null) menuPanel.gameObject.SetActive(true);
            if (viewerPanel != null) viewerPanel.gameObject.SetActive(false);
            if (orbitCamera != null) orbitCamera.enabled = false;
            if (hotspotController != null) hotspotController.SetActive(false);

            if (_currentModel != null) { Destroy(_currentModel); _currentModel = null; }
        }

        public void SelectItem(HardwareItem item)
        {
            if (item == null) return;

            if (_currentModel != null) Destroy(_currentModel);
            if (item.modelPrefab != null)
            {
                _currentModel = Instantiate(item.modelPrefab, stageAnchor);
                _currentModel.transform.localPosition = Vector3.zero;
                // Apply the per-item orientation fix BEFORE FitModel so bounds/recenter use the final pose.
                _currentModel.transform.localRotation = Quaternion.Euler(item.modelRotationEuler);
                FitModel(_currentModel); // normalize wildly-different imported scales
            }

            // Explode/Hotspot only make sense when the model is split into HardwarePart children.
            // Imported single-mesh models have none → those tabs auto-hide.
            int partCount = _currentModel != null
                ? _currentModel.GetComponentsInChildren<HardwarePart>().Length
                : 0;
            bool hasParts = partCount > 0;

            if (explodedView != null) explodedView.SetModel(_currentModel);
            if (hotspotController != null) hotspotController.SetModel(_currentModel);
            if (orbitCamera != null) { orbitCamera.enabled = true; orbitCamera.ResetView(); }
            if (viewerPanel != null) viewerPanel.Show(item, hasParts);

            ShowViewer();
        }

        /// <summary>Scale the model so its largest dimension == targetModelSize and center it on the anchor.</summary>
        void FitModel(GameObject model)
        {
            if (model == null || stageAnchor == null) return;
            var renderers = MeshRenderers(model);
            if (renderers.Count == 0) return;

            var b = CombinedBounds(renderers);
            model.transform.localScale *= FitMath.ScaleFactor(FitMath.MaxDimension(b.size), targetModelSize);

            // Recompute after scaling to recenter on the anchor (orbit pivot).
            renderers = MeshRenderers(model);
            b = CombinedBounds(renderers);
            model.transform.position += stageAnchor.position - b.center;
        }

        // Only mesh-backed renderers count toward fit. Skipping particle/line/trail/empty renderers —
        // whose bounds can be huge or off in space — keeps the real mesh from being scaled tiny or
        // recentered onto empty space (which made some models look "too far" or refuse to orbit).
        static List<Renderer> MeshRenderers(GameObject model)
        {
            var valid = new List<Renderer>();
            foreach (var r in model.GetComponentsInChildren<Renderer>())
            {
                if (r is MeshRenderer)
                {
                    var mf = r.GetComponent<MeshFilter>();
                    if (mf != null && mf.sharedMesh != null) valid.Add(r);
                }
                else if (r is SkinnedMeshRenderer smr && smr.sharedMesh != null)
                {
                    valid.Add(r);
                }
            }
            // Fallback: if nothing matched (odd rig), use every renderer rather than fail to fit.
            if (valid.Count == 0) valid.AddRange(model.GetComponentsInChildren<Renderer>());
            return valid;
        }

        static Bounds CombinedBounds(List<Renderer> renderers)
        {
            var b = renderers[0].bounds;
            for (int i = 1; i < renderers.Count; i++) b.Encapsulate(renderers[i].bounds);
            return b;
        }

        void ShowViewer()
        {
            if (menuPanel != null) menuPanel.gameObject.SetActive(false);
            if (viewerPanel != null) viewerPanel.gameObject.SetActive(true);
        }
    }
}
