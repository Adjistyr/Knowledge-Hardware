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

        // Light-theme accent for category headers (kept in sync with SliceBuilder.MenuAccent — that's an
        // Editor-only constant this runtime class can't reference, so the value is duplicated here).
        static readonly Color HeaderColor = new Color(0.16f, 0.47f, 0.86f);

        public void Populate(IList<HardwareCategory> categories, Action<HardwareItem> onSelect)
        {
            if (titleText != null) titleText.text = "Ensiklopedia Hardware";

            for (int i = itemContainer.childCount - 1; i >= 0; i--)
                Destroy(itemContainer.GetChild(i).gameObject);

            if (categories == null) return;
            foreach (var cat in categories)
            {
                if (cat == null) continue;
                AddHeader(cat.categoryName);
                var grid = AddGrid();
                foreach (var item in cat.items)
                {
                    if (item == null) continue;
                    var go = Instantiate(hardwareButtonPrefab, grid);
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
            t.fontSize = 32;
            t.fontStyle = FontStyles.Bold;
            t.color = HeaderColor;
            t.alignment = TextAlignmentOptions.Left;
            var le = go.AddComponent<LayoutElement>();
            le.minHeight = 52;
        }

        // A responsive card grid for one category. FixedColumnCount (not Flexible) so the
        // ContentSizeFitter can measure row height reliably — a known GridLayoutGroup gotcha.
        Transform AddGrid()
        {
            var go = new GameObject("Grid", typeof(RectTransform));
            go.transform.SetParent(itemContainer, false);
            var glg = go.AddComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(330, 180);
            glg.spacing = new Vector2(16, 16);
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 2;
            glg.childAlignment = TextAnchor.UpperLeft;
            var fitter = go.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return go.transform;
        }
    }
}
