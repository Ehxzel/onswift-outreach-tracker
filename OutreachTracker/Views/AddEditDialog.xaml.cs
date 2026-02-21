using OutreachTracker.Models;
using OutreachTracker.ViewModels;
using System.Collections.ObjectModel;
using System.Windows;

namespace OutreachTracker.Views
{
    public partial class AddEditDialog : Window
    {
        public int SelectedMemberId { get; private set; }
        public string LeadContact { get; private set; } = string.Empty;
        public string SelectedStatus { get; private set; } = OutreachStatus.Untouched;

        private readonly OutreachRowViewModel? _editTarget;

        public AddEditDialog(ObservableCollection<TeamMember> members, OutreachRowViewModel? editTarget)
        {
            InitializeComponent();

            _editTarget = editTarget;
            DialogTitle.Text = editTarget == null ? "Add New Entry" : "Edit Entry";

            MemberCombo.ItemsSource = members;
            StatusCombo.ItemsSource = OutreachStatus.All;

            if (editTarget != null)
            {
                // Pre-populate
                LeadTextBox.Text = editTarget.LeadContact;
                StatusCombo.SelectedItem = editTarget.Status;
                foreach (TeamMember m in members)
                {
                    if (m.Id == editTarget.MemberId)
                    {
                        MemberCombo.SelectedItem = m;
                        break;
                    }
                }
            }
            else
            {
                StatusCombo.SelectedIndex = 0;
                if (members.Count > 0) MemberCombo.SelectedIndex = 0;
            }
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            ErrorText.Visibility = Visibility.Collapsed;

            if (MemberCombo.SelectedItem is not TeamMember member)
            {
                ShowError("Please select a team member.");
                return;
            }

            var lead = LeadTextBox.Text.Trim();
            if (string.IsNullOrEmpty(lead))
            {
                ShowError("Lead email or URL cannot be empty.");
                return;
            }

            if (StatusCombo.SelectedItem is not string status)
            {
                ShowError("Please select a status.");
                return;
            }

            SelectedMemberId = member.Id;
            LeadContact     = lead;
            SelectedStatus  = status;
            DialogResult    = true;
        }

        private void OnCancel(object sender, RoutedEventArgs e) => DialogResult = false;

        private void ShowError(string msg)
        {
            ErrorText.Text = msg;
            ErrorText.Visibility = Visibility.Visible;
        }
    }
}
