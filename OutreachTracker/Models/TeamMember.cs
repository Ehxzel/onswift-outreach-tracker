using System.Collections.Generic;

namespace OutreachTracker.Models
{
    public class TeamMember
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<Outreach> Outreaches { get; set; } = new List<Outreach>();
    }
}
