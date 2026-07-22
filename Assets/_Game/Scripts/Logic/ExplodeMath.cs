using UnityEngine;

namespace KnowledgeHardware
{
    /// <summary>Pure exploded-view math. Only Vector3 math → EditMode testable.</summary>
    public static class ExplodeMath
    {
        /// <summary>
        /// Position of a part along its explode direction.
        /// t=0 -> assembled rest pose; t=1 -> assembled + normalized(dir)*distance.
        /// Direction is normalized so authored magnitude doesn't affect travel distance.
        /// </summary>
        public static Vector3 PartPosition(Vector3 assembled, Vector3 dir, float distance, float t)
        {
            return assembled + dir.normalized * (distance * t);
        }
    }
}
