using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace KnowledgeHardware
{
    /// <summary>
    /// Orbits + zooms the camera around a target. Reads the new Input System devices directly
    /// (Pointer/Mouse.current) — legacy Input.* throws under activeInputHandler=1. All math is
    /// delegated to the pure OrbitMath so this class stays untested glue.
    /// </summary>
    public class OrbitCamera : MonoBehaviour
    {
        public Transform target;

        public float yawSpeed = 0.2f;
        public float pitchSpeed = 0.2f;
        // Scroll magnitude differs per platform (~120/notch Windows, small on macOS) → keep tiny + clamp distance.
        public float zoomSpeed = 0.01f;

        public float pitchMin = -80f;
        public float pitchMax = 80f;
        public float distMin = 1f;
        public float distMax = 8f;

        public OrbitState state = new OrbitState(30f, 20f, 4f);

        OrbitState _default;
        Vector2 _lastPointer;
        bool _dragging;

        void Awake() => _default = state;

        public void ResetView()
        {
            state = _default;
            ApplyToTransform();
        }

        void LateUpdate()
        {
            if (target == null) return;

            var pointer = Pointer.current; // may be null with no device attached
            if (pointer != null)
            {
                Vector2 pos = pointer.position.ReadValue();
                bool pressed = pointer.press.isPressed;

                float dYaw = 0f, dPitch = 0f;
                if (pressed && _dragging && !PointerOverUI())
                {
                    Vector2 delta = pos - _lastPointer;
                    dYaw = delta.x * yawSpeed;
                    dPitch = -delta.y * pitchSpeed;
                }
                _dragging = pressed; // first press frame only primes _lastPointer (no jump)
                _lastPointer = pos;

                float dZoom = 0f;
                var mouse = Mouse.current;
                if (mouse != null && !PointerOverUI())
                    dZoom = -mouse.scroll.ReadValue().y * zoomSpeed;

                state = OrbitMath.ApplyDelta(state, dYaw, dPitch, dZoom, pitchMin, pitchMax, distMin, distMax);
            }

            ApplyToTransform();
        }

        void ApplyToTransform()
        {
            transform.rotation = OrbitMath.CameraRotation(state.yaw, state.pitch);
            transform.position = OrbitMath.CameraPosition(target.position, state.yaw, state.pitch, state.distance);
        }

        static bool PointerOverUI() =>
            EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
