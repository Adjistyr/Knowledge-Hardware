using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KnowledgeHardware
{
    /// <summary>A menu button bound to one HardwareItem. Raises onClick(item) when pressed.</summary>
    [RequireComponent(typeof(Button))]
    public class HardwareButton : MonoBehaviour
    {
        public TMP_Text label;
        public Image icon;

        HardwareItem _item;
        Action<HardwareItem> _onClick;

        public void Bind(HardwareItem item, Action<HardwareItem> onClick)
        {
            _item = item;
            _onClick = onClick;
            if (label != null) label.text = item.displayName;
            if (icon != null && item.thumbnail != null)
            {
                icon.sprite = item.thumbnail;
                icon.color = Color.white; // drop the placeholder tint so the thumbnail shows true colors
            }
            GetComponent<Button>().onClick.AddListener(() => _onClick?.Invoke(_item));
        }
    }
}
