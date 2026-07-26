using UnityEngine;

namespace KnowledgeHardware
{
    /// <summary>Pure fit/normalize math. No Renderer/scene dependency → EditMode testable.</summary>
    public static class FitMath
    {
        /// <summary>Largest of a bounds' three dimensions.</summary>
        public static float MaxDimension(Vector3 size)
        {
            return Mathf.Max(size.x, Mathf.Max(size.y, size.z));
        }

        /// <summary>
        /// Scale multiplier that brings <paramref name="maxDimension"/> to <paramref name="targetSize"/>.
        /// Returns 1 for a degenerate/zero extent so a bad model is left untouched instead of exploding
        /// to NaN/Infinity.
        /// </summary>
        public static float ScaleFactor(float maxDimension, float targetSize)
        {
            if (maxDimension <= 1e-5f || targetSize <= 0f) return 1f;
            return targetSize / maxDimension;
        }
    }
}
