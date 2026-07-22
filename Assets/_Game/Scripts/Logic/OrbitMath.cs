using UnityEngine;

namespace KnowledgeHardware
{
    /// <summary>Camera orbit state as a value type so math stays pure/testable.</summary>
    public struct OrbitState
    {
        public float yaw;
        public float pitch;
        public float distance;

        public OrbitState(float yaw, float pitch, float distance)
        {
            this.yaw = yaw;
            this.pitch = pitch;
            this.distance = distance;
        }
    }

    /// <summary>
    /// Pure orbit-camera math. Only Mathf/Quaternion/Vector3 → EditMode testable.
    /// MonoBehaviour reads input, calls these, assigns transform. No engine state here.
    /// </summary>
    public static class OrbitMath
    {
        public static float ClampPitch(float pitch, float min, float max) => Mathf.Clamp(pitch, min, max);

        /// <summary>
        /// Apply drag/zoom deltas to an orbit state and clamp pitch + distance.
        /// dYaw/dPitch in degrees, dZoom in world units (already scaled by caller).
        /// </summary>
        public static OrbitState ApplyDelta(
            OrbitState s, float dYaw, float dPitch, float dZoom,
            float pitchMin, float pitchMax, float distMin, float distMax)
        {
            s.yaw += dYaw;
            s.pitch = ClampPitch(s.pitch + dPitch, pitchMin, pitchMax);
            s.distance = Mathf.Clamp(s.distance + dZoom, distMin, distMax);
            return s;
        }

        /// <summary>Camera rotation looking toward the orbit target.</summary>
        public static Quaternion CameraRotation(float yaw, float pitch) => Quaternion.Euler(pitch, yaw, 0f);

        /// <summary>Camera world position given target + orbit state (sits back along -forward).</summary>
        public static Vector3 CameraPosition(Vector3 target, float yaw, float pitch, float distance)
        {
            return target - (CameraRotation(yaw, pitch) * Vector3.forward) * distance;
        }
    }
}
