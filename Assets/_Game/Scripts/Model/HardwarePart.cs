using UnityEngine;

namespace KnowledgeHardware
{
    /// <summary>
    /// Placed on each named child of a model prefab. Carries the part's spatial/geometry data:
    /// explode direction (local space) + hotspot label text. Co-located with the mesh so it
    /// survives model swaps and needs no name-matching against the ScriptableObject.
    /// </summary>
    public class HardwarePart : MonoBehaviour
    {
        public string partLabel;
        [TextArea(2, 5)] public string partDescription;

        [Tooltip("Local-space direction this part moves when exploded.")]
        public Vector3 explodeDirection = Vector3.up;
        public float explodeDistance = 0.15f;

        // Captured rest pose so explode always lerps from where the part was authored.
        [HideInInspector] public Vector3 assembledLocalPos;

        void Awake()
        {
            assembledLocalPos = transform.localPosition;
        }

        /// <summary>Re-capture rest pose — call if a part is repositioned after Awake.</summary>
        public void CaptureRestPose()
        {
            assembledLocalPos = transform.localPosition;
        }
    }
}
