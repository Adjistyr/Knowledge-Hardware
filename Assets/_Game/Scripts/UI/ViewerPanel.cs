using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KnowledgeHardware
{
    /// <summary>3D viewer overlay: title, description, generated spec rows, explode slider, tabs.</summary>
    public class ViewerPanel : MonoBehaviour
    {
        public TMP_Text titleText;
        public TMP_Text descriptionText;
        public Transform specContainer;      // has a VerticalLayoutGroup
        public GameObject specRowPrefab;

        public TabController tabController;
        public Slider explodeSlider;
        public ExplodedView explodedView;

        [Header("Nav (onClick wired at runtime, not serialized)")]
        public Button backButton;
        public AppController appController;
        public Button resetViewButton;
        public OrbitCamera orbitCamera;

        void Start()
        {
            if (explodeSlider != null && explodedView != null)
                explodeSlider.onValueChanged.AddListener(v => explodedView.SetExplode(v));
            if (backButton != null && appController != null)
                backButton.onClick.AddListener(appController.ShowMenu);
            if (resetViewButton != null && orbitCamera != null)
                resetViewButton.onClick.AddListener(orbitCamera.ResetView);
        }

        public void Show(HardwareItem item, bool hasParts)
        {
            if (titleText != null) titleText.text = item.displayName;
            if (descriptionText != null) descriptionText.text = item.description;
            BuildSpecs(item);
            if (explodeSlider != null) explodeSlider.SetValueWithoutNotify(0f);
            if (tabController != null)
            {
                tabController.SetPartFeatures(hasParts); // hide Exploded/Hotspot for part-less models
                tabController.SetTab(Tab.Info);
            }
        }

        void BuildSpecs(HardwareItem item)
        {
            if (specContainer == null || specRowPrefab == null) return;
            for (int i = specContainer.childCount - 1; i >= 0; i--)
                Destroy(specContainer.GetChild(i).gameObject);

            foreach (var spec in item.specs)
            {
                var go = Instantiate(specRowPrefab, specContainer);
                var row = go.GetComponent<SpecRow>();
                if (row != null) row.Set(spec.label, SpecFormat.Format(spec));
            }
        }
    }
}
