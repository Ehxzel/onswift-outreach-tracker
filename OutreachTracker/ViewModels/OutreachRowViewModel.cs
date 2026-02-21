using OutreachTracker.Models;
using System;

namespace OutreachTracker.ViewModels
{
    public class OutreachRowViewModel
    {
        private readonly Outreach _outreach;

        public int Id => _outreach.Id;
        public string MemberName => _outreach.Member?.Name ?? "Unknown";
        public string LeadContact => _outreach.LeadContact;
        public string Status => _outreach.Status;
        public int MemberId => _outreach.MemberId;

        public string CreatedAt => _outreach.CreatedAt.ToString("MMM d, yyyy");
        public string UpdatedAt => _outreach.UpdatedAt.HasValue
            ? _outreach.UpdatedAt.Value.ToString("MMM d, yyyy")
            : "—";

        public OutreachRowViewModel(Outreach outreach) => _outreach = outreach;
    }
}
