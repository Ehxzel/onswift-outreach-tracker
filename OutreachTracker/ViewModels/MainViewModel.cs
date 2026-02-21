using CommunityToolkit.Mvvm.ComponentModel;
using OutreachTracker.Data;
using OutreachTracker.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace OutreachTracker.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly AppDbContext _db;

        [ObservableProperty] private ObservableCollection<OutreachRowViewModel> rows = new();
        [ObservableProperty] private ObservableCollection<TeamMember> teamMembers = new();
        [ObservableProperty] private ObservableCollection<string> statusFilters = new();

        [ObservableProperty] private TeamMember? selectedFilterMember;
        [ObservableProperty] private string selectedFilterStatus = "All Statuses";
        [ObservableProperty] private string searchKeyword = string.Empty;

        // Toast
        [ObservableProperty] private bool hasRows;
        [ObservableProperty] private string toastMessage = string.Empty;
        [ObservableProperty] private bool isToastVisible;

        private System.Windows.Threading.DispatcherTimer? _toastTimer;

        public MainViewModel()
        {
            _db = new AppDbContext();
            _db.Database.EnsureCreated();
            DatabaseSeeder.Seed(_db);

            // Build status filter list
            StatusFilters.Add("All Statuses");
            foreach (var s in OutreachStatus.All) StatusFilters.Add(s);

            LoadTeamMembers();
            LoadRows();
        }

        public void LoadTeamMembers()
        {
            TeamMembers.Clear();
            TeamMembers.Add(new TeamMember { Id = 0, Name = "All Members" });
            foreach (var m in _db.TeamMembers.OrderBy(m => m.Name).ToList())
                TeamMembers.Add(m);

            SelectedFilterMember = TeamMembers.FirstOrDefault();
        }

        public void LoadRows()
        {
            var query = _db.Outreaches
                .Include(o => o.Member)
                .AsQueryable();

            if (SelectedFilterMember?.Id != 0 && SelectedFilterMember != null)
                query = query.Where(o => o.MemberId == SelectedFilterMember.Id);

            if (SelectedFilterStatus != "All Statuses")
                query = query.Where(o => o.Status == SelectedFilterStatus);

            if (!string.IsNullOrWhiteSpace(SearchKeyword))
            {
                var kw = SearchKeyword.ToLower();
                query = query.Where(o =>
                    o.LeadContact.ToLower().Contains(kw) ||
                    o.Member.Name.ToLower().Contains(kw));
            }

            var results = query.OrderByDescending(o => o.CreatedAt).ToList();

            Rows.Clear();
            foreach (var o in results)
                Rows.Add(new OutreachRowViewModel(o));
        }

        partial void OnSelectedFilterMemberChanged(TeamMember? value) => LoadRows();
        partial void OnSelectedFilterStatusChanged(string value) => LoadRows();
        partial void OnSearchKeywordChanged(string value) => LoadRows();

        public void AddOutreach(int memberId, string leadContact, string status)
        {
            var entry = new Outreach
            {
                MemberId = memberId,
                LeadContact = leadContact,
                Status = status,
                CreatedAt = DateTime.Now
            };
            _db.Outreaches.Add(entry);
            _db.SaveChanges();
            LoadRows();
            ShowToast("Entry saved!");
        }

        public void UpdateOutreach(int id, int memberId, string leadContact, string status)
        {
            var entry = _db.Outreaches.Find(id);
            if (entry == null) return;
            entry.MemberId = memberId;
            entry.LeadContact = leadContact;
            entry.Status = status;
            entry.UpdatedAt = DateTime.Now;
            _db.SaveChanges();
            LoadRows();
            ShowToast("Entry updated!");
        }

        public void DeleteOutreach(int id)
        {
            var entry = _db.Outreaches.Find(id);
            if (entry == null) return;
            _db.Outreaches.Remove(entry);
            _db.SaveChanges();
            LoadRows();
            ShowToast("Entry deleted.");
        }

        public ObservableCollection<TeamMember> GetEditableMembers()
        {
            var list = new ObservableCollection<TeamMember>();
            foreach (var m in _db.TeamMembers.OrderBy(m => m.Name).ToList())
                list.Add(m);
            return list;
        }

        public void ShowToast(string message)
        {
            ToastMessage = message;
            IsToastVisible = true;

            _toastTimer?.Stop();
            _toastTimer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(2.5)
            };
            _toastTimer.Tick += (s, e) =>
            {
                IsToastVisible = false;
                _toastTimer?.Stop();
            };
            _toastTimer.Start();
        }
    }
}
