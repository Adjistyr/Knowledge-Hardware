using System;
using UnityEngine;

namespace KnowledgeHardware
{
    /// <summary>
    /// Slides a model's HardwarePart children apart. Part travel is pure ExplodeMath;
    /// this only caches the parts and assigns positions.
    /// </summary>
    public class ExplodedView : MonoBehaviour
    {
        HardwarePart[] _parts = Array.Empty<HardwarePart>();

        public void SetModel(GameObject model)
        {
            _parts = model != null
                ? model.GetComponentsInChildren<HardwarePart>()
                : Array.Empty<HardwarePart>();

            // Awake already captured rest pose on Instantiate; re-capture defensively in case
            // the model was spawned and repositioned in the same frame.
            foreach (var p in _parts) p.CaptureRestPose();
            SetExplode(0f);
        }

        public void SetExplode(float t)
        {
            foreach (var p in _parts)
                p.transform.localPosition =
                    ExplodeMath.PartPosition(p.assembledLocalPos, p.explodeDirection, p.explodeDistance, t);
        }
    }
}
