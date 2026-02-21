using Microsoft.EntityFrameworkCore;
using OutreachTracker.Models;
using System;
using System.IO;

namespace OutreachTracker.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<TeamMember> TeamMembers { get; set; }
        public DbSet<Outreach> Outreaches { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "OutreachTracker");
            Directory.CreateDirectory(folder);
            var dbPath = Path.Combine(folder, "outreach.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Outreach>()
                .HasOne(o => o.Member)
                .WithMany(m => m.Outreaches)
                .HasForeignKey(o => o.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
