using UnityEngine;
using UnityEngine.UI;

namespace KnowledgeHardware
{
    /// <summary>
    /// Drives the 4 viewer tabs. Panel/index resolution is pure TabMachine; this toggles the
    /// content panels and enables the hotspot picker only on its tab.
    /// </summary>
    public class TabController : MonoBehaviour
    {
        [Tooltip("Ordered by Tab enum: Info, Rotate, Exploded, Hotspot.")]
        public GameObject[] panels;
        [Tooltip("Same order as panels (optional — for click wiring only).")]
        public Button[] tabButtons;

        public HotspotController hotspot;

        public Tab current = Tab.Info;

        void Start()
        {
            WireButtons();
            SetTab(Tab.Info);
        }

        void WireButtons()
        {
            if (tabButtons == null) return;
            for (int i = 0; i < tabButtons.Length; i++)
            {
                var t = (Tab)i;
                if (tabButtons[i] != null) tabButtons[i].onClick.AddListener(() => SetTab(t));
            }
        }

        public void SetTab(Tab tab)
        {
            current = tab;
            int active = TabMachine.ActivePanelIndex(tab);
            if (panels != null)
                for (int i = 0; i < panels.Length; i++)
                    if (panels[i] != null) panels[i].SetActive(i == active);

            if (hotspot != null) hotspot.SetActive(tab == Tab.Hotspot);
            // Orbit stays enabled across tabs (harmless); "Rotate" is just the focus tab.
        }
    }
}
