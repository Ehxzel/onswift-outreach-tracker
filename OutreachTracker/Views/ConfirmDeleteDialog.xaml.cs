using System.Windows;

namespace OutreachTracker.Views
{
    public partial class ConfirmDeleteDialog : Window
    {
        public ConfirmDeleteDialog(string leadContact)
        {
            InitializeComponent();
            MessageText.Text = $"Are you sure you want to delete the entry for:\n\"{leadContact}\"?\n\nThis action cannot be undone.";
        }

        private void OnDelete(object sender, RoutedEventArgs e) => DialogResult = true;
        private void OnCancel(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
