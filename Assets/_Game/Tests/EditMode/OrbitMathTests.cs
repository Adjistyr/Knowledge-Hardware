using NUnit.Framework;
using UnityEngine;

namespace KnowledgeHardware.Tests
{
    public class OrbitMathTests
    {
        [Test]
        public void ClampPitch_AboveMax_ClampsToMax()
        {
            Assert.AreEqual(80f, OrbitMath.ClampPitch(120f, -80f, 80f));
        }

        [Test]
        public void ClampPitch_BelowMin_ClampsToMin()
        {
            Assert.AreEqual(-80f, OrbitMath.ClampPitch(-200f, -80f, 80f));
        }

        [Test]
        public void ApplyDelta_ClampsDistanceWithinRange()
        {
            var s = new OrbitState(0f, 0f, 3f);
            // Big zoom-out delta must clamp to distMax.
            var outState = OrbitMath.ApplyDelta(s, 0f, 0f, 100f, -80f, 80f, 1f, 5f);
            Assert.AreEqual(5f, outState.distance);

            // Big zoom-in delta must clamp to distMin.
            var inState = OrbitMath.ApplyDelta(s, 0f, 0f, -100f, -80f, 80f, 1f, 5f);
            Assert.AreEqual(1f, inState.distance);
        }

        [Test]
        public void ApplyDelta_ClampsPitch_ButAccumulatesYaw()
        {
            var s = new OrbitState(10f, 70f, 3f);
            var outState = OrbitMath.ApplyDelta(s, 30f, 50f, 0f, -80f, 80f, 1f, 5f);
            Assert.AreEqual(40f, outState.yaw);   // yaw unclamped
            Assert.AreEqual(80f, outState.pitch); // pitch clamped at max
        }

        [Test]
        public void CameraPosition_SitsAtDistanceFromTarget()
        {
            var target = new Vector3(2, 1, 0);
            var pos = OrbitMath.CameraPosition(target, 0f, 0f, 4f);
            Assert.That(Vector3.Distance(pos, target), Is.EqualTo(4f).Within(1e-4f));
        }
    }
}
