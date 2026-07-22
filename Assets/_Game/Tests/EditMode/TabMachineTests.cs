using NUnit.Framework;

namespace KnowledgeHardware.Tests
{
    public class TabMachineTests
    {
        [Test]
        public void ActivePanelIndex_MatchesEnumOrder()
        {
            Assert.AreEqual(0, TabMachine.ActivePanelIndex(Tab.Info));
            Assert.AreEqual(1, TabMachine.ActivePanelIndex(Tab.Rotate));
            Assert.AreEqual(2, TabMachine.ActivePanelIndex(Tab.Exploded));
            Assert.AreEqual(3, TabMachine.ActivePanelIndex(Tab.Hotspot));
        }

        [Test]
        public void Next_CyclesForward()
        {
            Assert.AreEqual(Tab.Rotate, TabMachine.Next(Tab.Info));
            Assert.AreEqual(Tab.Exploded, TabMachine.Next(Tab.Rotate));
            Assert.AreEqual(Tab.Hotspot, TabMachine.Next(Tab.Exploded));
        }

        [Test]
        public void Next_WrapsHotspotToInfo()
        {
            Assert.AreEqual(Tab.Info, TabMachine.Next(Tab.Hotspot));
        }
    }
}
