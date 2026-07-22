namespace KnowledgeHardware
{
    /// <summary>The four viewer tabs. Enum order == content panel index.</summary>
    public enum Tab
    {
        Info = 0,
        Rotate = 1,
        Exploded = 2,
        Hotspot = 3
    }

    /// <summary>Pure tab state helpers. No Unity engine deps → EditMode testable.</summary>
    public static class TabMachine
    {
        public const int TabCount = 4;

        /// <summary>Which content-panel index is active for a tab (1:1 with enum value).</summary>
        public static int ActivePanelIndex(Tab tab) => (int)tab;

        /// <summary>Cycle to the next tab, wrapping Hotspot -> Info.</summary>
        public static Tab Next(Tab tab) => (Tab)(((int)tab + 1) % TabCount);
    }
}
