using System;
using TMPro;
using UnityEngine;

namespace KnowledgeHardware
{
    /// <summary>Main menu: generates one HardwareButton per item in the category.</summary>
    public class MenuPanel : MonoBehaviour
    {
        public TMP_Text titleText;
        public Transform itemContainer;      // has a VerticalLayoutGroup
        public GameObject hardwareButtonPrefab;

        public void Populate(HardwareCategory category, Action<HardwareItem> onSelect)
        {
            if (titleText != null && category != null) titleText.text = category.categoryName;

            for (int i = itemContainer.childCount - 1; i >= 0; i--)
                Destroy(itemContainer.GetChild(i).gameObject);

            if (category == null) return;
            foreach (var item in category.items)
            {
                if (item == null) continue;
                var go = Instantiate(hardwareButtonPrefab, itemContainer);
                var hb = go.GetComponent<HardwareButton>();
                if (hb != null) hb.Bind(item, onSelect);
            }
        }
    }
}
