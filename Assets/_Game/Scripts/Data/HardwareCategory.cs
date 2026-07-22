using System.Collections.Generic;
using UnityEngine;

namespace KnowledgeHardware
{
    /// <summary>A grouping of hardware items (e.g. "Peripheral Komputer").</summary>
    [CreateAssetMenu(fileName = "Cat_", menuName = "Knowledge Hardware/Hardware Category")]
    public class HardwareCategory : ScriptableObject
    {
        public string categoryName;
        public List<HardwareItem> items = new List<HardwareItem>();
    }
}
