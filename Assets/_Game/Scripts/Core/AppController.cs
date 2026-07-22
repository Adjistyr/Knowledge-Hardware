using UnityEngine;

namespace KnowledgeHardware
{
    /// <summary>
    /// App owner. Owns the Menu&lt;-&gt;Viewer switch and model spawning. Single scene, panel toggle
    /// (no scene loads) — selected item passed by direct reference, no cross-scene serialization.
    /// </summary>
    public class AppController : MonoBehaviour
    {
        public HardwareCategory category; // single category for the slice

        public MenuPanel menuPanel;
        public ViewerPanel viewerPanel;

        public Transform stageAnchor;     // model spawns here (origin)
        public OrbitCamera orbitCamera;
        public ExplodedView explodedView;
        public HotspotController hotspotController;

        GameObject _currentModel;

        void Start()
        {
            if (menuPanel != null) menuPanel.Populate(category, SelectItem);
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
            }

            if (explodedView != null) explodedView.SetModel(_currentModel);
            if (hotspotController != null) hotspotController.SetModel(_currentModel);
            if (orbitCamera != null) { orbitCamera.enabled = true; orbitCamera.ResetView(); }
            if (viewerPanel != null) viewerPanel.Show(item);

            ShowViewer();
        }

        void ShowViewer()
        {
            if (menuPanel != null) menuPanel.gameObject.SetActive(false);
            if (viewerPanel != null) viewerPanel.gameObject.SetActive(true);
        }
    }
}
