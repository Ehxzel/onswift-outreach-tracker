using System;

namespace OutreachTracker.Models
{
    public class Outreach
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public string LeadContact { get; set; } = string.Empty;
        public string Status { get; set; } = OutreachStatus.Untouched;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        // Navigation
        public TeamMember Member { get; set; } = null!;
    }
}
