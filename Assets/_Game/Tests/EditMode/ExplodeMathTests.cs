using NUnit.Framework;
using UnityEngine;

namespace KnowledgeHardware.Tests
{
    public class ExplodeMathTests
    {
        [Test]
        public void AtRest_ReturnsAssembled()
        {
            var p = ExplodeMath.PartPosition(Vector3.zero, new Vector3(1, 0, 0), 2f, 0f);
            Assert.AreEqual(Vector3.zero, p);
        }

        [Test]
        public void FullyExploded_MovesByDistanceAlongDir()
        {
            var p = ExplodeMath.PartPosition(Vector3.zero, new Vector3(1, 0, 0), 2f, 1f);
            Assert.AreEqual(new Vector3(2, 0, 0), p);
        }

        [Test]
        public void HalfExploded_MovesHalfDistance()
        {
            var p = ExplodeMath.PartPosition(Vector3.zero, new Vector3(1, 0, 0), 2f, 0.5f);
            Assert.AreEqual(new Vector3(1, 0, 0), p);
        }

        [Test]
        public void NonUnitDir_IsNormalized()
        {
            // dir magnitude 2 must not double the travel — only distance controls it.
            var p = ExplodeMath.PartPosition(Vector3.zero, new Vector3(0, 2, 0), 2f, 1f);
            Assert.That(Vector3.Distance(p, new Vector3(0, 2, 0)), Is.LessThan(1e-4f));
        }

        [Test]
        public void RespectsAssembledOffset()
        {
            var assembled = new Vector3(5, 0, 0);
            var p = ExplodeMath.PartPosition(assembled, new Vector3(0, 1, 0), 3f, 1f);
            Assert.AreEqual(new Vector3(5, 3, 0), p);
        }
    }
}
