using System;

namespace KnowledgeHardware
{
    /// <summary>
    /// One row of hardware specification (e.g. "DPI" / "16000" / "dpi").
    /// Plain serializable struct — lives inside HardwareItem, not its own asset.
    /// </summary>
    [Serializable]
    public struct SpecEntry
    {
        public string label;
        public string value;
        public string unit; // optional

        public SpecEntry(string label, string value, string unit = "")
        {
            this.label = label;
            this.value = value;
            this.unit = unit;
        }
    }
}
