using TMPro;
using UnityEngine;

namespace KnowledgeHardware
{
    /// <summary>Small popup showing a part's label + description at a screen point.</summary>
    public class HotspotTooltip : MonoBehaviour
    {
        public GameObject root;      // toggled on/off
        public RectTransform rect;   // moved to the click point
        public TMP_Text labelText;
        public TMP_Text bodyText;

        void Awake() => Hide();

        public void Show(string label, string body, Vector2 screenPos)
        {
            if (root != null) root.SetActive(true);
            if (labelText != null) labelText.text = label;
            if (bodyText != null) bodyText.text = body;
            if (rect != null) rect.position = screenPos;
        }

        public void Hide()
        {
            if (root != null) root.SetActive(false);
        }
    }
}
