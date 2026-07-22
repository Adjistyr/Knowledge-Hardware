using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace KnowledgeHardware
{
    /// <summary>
    /// Active only on the Hotspot tab. On click, raycasts into the model; if a HardwarePart
    /// collider is hit, shows its label/description. Colliders drive picking — no per-model cache.
    /// </summary>
    public class HotspotController : MonoBehaviour
    {
        public Camera cam;
        public HotspotTooltip tooltip;
        public float maxDistance = 1000f;

        bool _active;

        public void SetActive(bool on)
        {
            _active = on;
            if (!on && tooltip != null) tooltip.Hide();
        }

        // Kept for symmetry with ExplodedView/AppController wiring; picking uses colliders directly.
        public void SetModel(GameObject model) { }

        void Update()
        {
            if (!_active || cam == null) return;

            var pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame) return;

            // Guard: don't pick through UI panels/buttons.
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

            Vector2 sp = pointer.position.ReadValue();
            Ray ray = cam.ScreenPointToRay(sp);
            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
            {
                var part = hit.collider.GetComponentInParent<HardwarePart>();
                if (part != null)
                {
                    if (tooltip != null) tooltip.Show(part.partLabel, part.partDescription, sp);
                    return;
                }
            }

            if (tooltip != null) tooltip.Hide(); // clicked empty space
        }
    }
}
