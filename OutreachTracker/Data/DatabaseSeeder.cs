using OutreachTracker.Models;
using System.Linq;

namespace OutreachTracker.Data
{
    public static class DatabaseSeeder
    {
        private static readonly string[] DefaultMembers =
        {
            "Alex", "Jordan", "Morgan", "Taylor", "Casey"
        };

        public static void Seed(AppDbContext context)
        {
            if (!context.TeamMembers.Any())
            {
                foreach (var name in DefaultMembers)
                    context.TeamMembers.Add(new TeamMember { Name = name });

                context.SaveChanges();
            }
        }
    }
}
