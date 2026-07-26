using NUnit.Framework;
using UnityEngine;

namespace KnowledgeHardware.Tests
{
    public class FitMathTests
    {
        [Test]
        public void MaxDimension_PicksLargestAxis()
        {
            Assert.AreEqual(5f, FitMath.MaxDimension(new Vector3(2, 5, 3)));
            Assert.AreEqual(9f, FitMath.MaxDimension(new Vector3(9, 1, 4)));
        }

        [Test]
        public void ScaleFactor_NormalizesToTarget()
        {
            // 4-unit model into 1.5 target -> 0.375x
            Assert.That(FitMath.ScaleFactor(4f, 1.5f), Is.EqualTo(0.375f).Within(1e-5f));
        }

        [Test]
        public void ScaleFactor_ScalesUpSmallModel()
        {
            Assert.That(FitMath.ScaleFactor(0.5f, 1.5f), Is.EqualTo(3f).Within(1e-5f));
        }

        [Test]
        public void ScaleFactor_ZeroExtent_ReturnsOne()
        {
            // degenerate bounds must not divide-by-zero into Infinity
            Assert.AreEqual(1f, FitMath.ScaleFactor(0f, 1.5f));
        }

        [Test]
        public void ScaleFactor_NonPositiveTarget_ReturnsOne()
        {
            Assert.AreEqual(1f, FitMath.ScaleFactor(4f, 0f));
            Assert.AreEqual(1f, FitMath.ScaleFactor(4f, -2f));
        }
    }
}
