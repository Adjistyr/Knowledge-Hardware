using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KnowledgeHardware
{
    /// <summary>
    /// Main menu: renders each category as a header followed by one HardwareButton per item.
    /// itemContainer is the scroll-view content (VerticalLayoutGroup + ContentSizeFitter).
    /// </summary>
    public class MenuPanel : MonoBehaviour
    {
        public TMP_Text titleText;
        public Transform itemContainer;
        public GameObject hardwareButtonPrefab;

        public void Populate(IList<HardwareCategory> categories, Action<HardwareItem> onSelect)
        {
            if (titleText != null) titleText.text = "Knowledge Hardware";

            for (int i = itemContainer.childCount - 1; i >= 0; i--)
                Destroy(itemContainer.GetChild(i).gameObject);

            if (categories == null) return;
            foreach (var cat in categories)
            {
                if (cat == null) continue;
                AddHeader(cat.categoryName);
                foreach (var item in cat.items)
                {
                    if (item == null) continue;
                    var go = Instantiate(hardwareButtonPrefab, itemContainer);
                    var hb = go.GetComponent<HardwareButton>();
                    if (hb != null) hb.Bind(item, onSelect);
                }
            }
        }

        // Built at runtime (no prefab) — a bold section label between item groups.
        void AddHeader(string text)
        {
            var go = new GameObject("Header", typeof(RectTransform));
            go.transform.SetParent(itemContainer, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            t.text = text;
            t.fontSize = 30;
            t.fontStyle = FontStyles.Bold;
            t.color = new Color(0.55f, 0.8f, 1f);
            t.alignment = TextAlignmentOptions.Left;
            var le = go.AddComponent<LayoutElement>();
            le.minHeight = 48;
            le.preferredWidth = 460;
        }
    }
}
