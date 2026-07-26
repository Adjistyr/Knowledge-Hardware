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
        // Pinch delta is in screen pixels → needs a much smaller factor than a mouse scroll notch.
        public float pinchZoomSpeed = 0.005f;

        public float pitchMin = -80f;
        public float pitchMax = 80f;
        public float distMin = 1f;
        public float distMax = 8f;

        public OrbitState state = new OrbitState(30f, 20f, 4f);

        OrbitState _default;
        Vector2 _lastPointer;
        bool _dragging;
        bool _pinching;
        float _lastPinchDist;

        void Awake() => _default = state;

        public void ResetView()
        {
            state = _default;
            ApplyToTransform();
        }

        void LateUpdate()
        {
            if (target == null) return;

            // Two-finger pinch zooms and suppresses rotation (else the primary touch also spins it).
            if (TryPinchZoom()) { ApplyToTransform(); return; }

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

        // Returns true while two fingers are down (caller then skips rotation for this frame).
        bool TryPinchZoom()
        {
            var ts = Touchscreen.current;
            if (ts == null) return false;
            var t0 = ts.touches[0];
            var t1 = ts.touches[1];
            if (!t0.press.isPressed || !t1.press.isPressed) { _pinching = false; return false; }

            float dist = Vector2.Distance(t0.position.ReadValue(), t1.position.ReadValue());
            if (_pinching)
            {
                // Fingers apart (dist grows) → zoom in (negative dZoom, same sign convention as scroll).
                float dZoom = (_lastPinchDist - dist) * pinchZoomSpeed;
                state = OrbitMath.ApplyDelta(state, 0f, 0f, dZoom, pitchMin, pitchMax, distMin, distMax);
            }
            _pinching = true;
            _lastPinchDist = dist;
            _dragging = false; // avoid a rotate jump when a finger lifts and drag resumes
            return true;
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
