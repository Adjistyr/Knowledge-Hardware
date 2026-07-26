using System.Collections.Generic;
using UnityEngine;

namespace KnowledgeHardware
{
    /// <summary>
    /// One hardware device as a catalog entry. Textual/reference data only — spatial data
    /// (explode directions, hotspot labels) lives on HardwarePart components inside modelPrefab.
    /// </summary>
    [CreateAssetMenu(fileName = "Item_", menuName = "Knowledge Hardware/Hardware Item")]
    public class HardwareItem : ScriptableObject
    {
        public string displayName;
        public Sprite thumbnail; // optional, menu button icon
        [TextArea(3, 8)] public string description;
        public List<SpecEntry> specs = new List<SpecEntry>();
        public GameObject modelPrefab; // placeholder now, real model later

        [Tooltip("Per-item orientation fix (degrees) applied on spawn — some imported FBX come in " +
                 "upside-down/sideways (Z-up authoring). Whole-model, so no name-matching; safe to keep " +
                 "on the catalog SO. Leave (0,0,0) for correctly-oriented models.")]
        public Vector3 modelRotationEuler;
    }
}
