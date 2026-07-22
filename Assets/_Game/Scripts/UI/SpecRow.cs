using TMPro;
using UnityEngine;

namespace KnowledgeHardware
{
    /// <summary>One spec row in the Info tab: label on the left, formatted value on the right.</summary>
    public class SpecRow : MonoBehaviour
    {
        public TMP_Text labelText;
        public TMP_Text valueText;

        public void Set(string label, string value)
        {
            if (labelText != null) labelText.text = label;
            if (valueText != null) valueText.text = value;
        }
    }
}
