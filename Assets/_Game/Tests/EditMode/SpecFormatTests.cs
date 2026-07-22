using NUnit.Framework;

namespace KnowledgeHardware.Tests
{
    public class SpecFormatTests
    {
        [Test]
        public void ValueWithUnit_JoinedBySpace()
        {
            Assert.AreEqual("16000 dpi", SpecFormat.Format(new SpecEntry("DPI", "16000", "dpi")));
        }

        [Test]
        public void EmptyUnit_NoTrailingSpace()
        {
            Assert.AreEqual("16000", SpecFormat.Format(new SpecEntry("DPI", "16000", "")));
        }

        [Test]
        public void EmptyValue_ReturnsEmpty()
        {
            Assert.AreEqual("", SpecFormat.Format(new SpecEntry("DPI", "", "dpi")));
        }
    }
}
