using System.Collections.Generic;

namespace OutreachTracker.Models
{
    public static class OutreachStatus
    {
        public const string Untouched  = "Untouched";
        public const string Rapouring  = "Rapouring";
        public const string SentDm     = "Sent DM";
        public const string RepliedPos = "Replied (+)";
        public const string RepliedNeg = "Replied (-)";
        public const string Ghosted    = "Ghosted";

        public static readonly List<string> All = new()
        {
            Untouched,
            Rapouring,
            SentDm,
            RepliedPos,
            RepliedNeg,
            Ghosted
        };
    }
}
