namespace KnowledgeHardware
{
    /// <summary>Pure formatting for spec values. No Unity engine deps → EditMode testable.</summary>
    public static class SpecFormat
    {
        /// <summary>
        /// "16000" + "dpi" -> "16000 dpi". Empty value -> "" (row hidden by caller).
        /// Empty unit -> value with no trailing space.
        /// </summary>
        public static string Format(SpecEntry entry)
        {
            if (string.IsNullOrEmpty(entry.value)) return string.Empty;
            if (string.IsNullOrEmpty(entry.unit)) return entry.value;
            return entry.value + " " + entry.unit;
        }
    }
}
