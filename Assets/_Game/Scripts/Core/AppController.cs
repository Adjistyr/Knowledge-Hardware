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
                _currentModel.transform.localRotation = Quaternion.identity;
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
            var renderers = model.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return;

            var b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            float maxDim = Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
            if (maxDim > 1e-5f) model.transform.localScale *= targetModelSize / maxDim;

            // Recompute after scaling to recenter on the anchor (orbit pivot).
            renderers = model.GetComponentsInChildren<Renderer>();
            b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            model.transform.position += stageAnchor.position - b.center;
        }

        void ShowViewer()
        {
            if (menuPanel != null) menuPanel.gameObject.SetActive(false);
            if (viewerPanel != null) viewerPanel.gameObject.SetActive(true);
        }
    }
}
