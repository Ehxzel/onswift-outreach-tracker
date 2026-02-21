using OutreachTracker.ViewModels;
using OutreachTracker.Views;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace OutreachTracker.Views
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _vm;

        public MainWindow(MainViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            DataContext = _vm;
            UpdateEmptyState();
            _vm.Rows.CollectionChanged += (_, _) => UpdateEmptyState();
        }

        private void UpdateEmptyState()
        {
            _vm.HasRows = _vm.Rows.Count > 0;
        }

        private void OnAddEntry(object sender, RoutedEventArgs e)
        {
            var dialog = new AddEditDialog(_vm.GetEditableMembers(), null)
            {
                Owner = this
            };

            if (dialog.ShowDialog() == true)
                _vm.AddOutreach(dialog.SelectedMemberId, dialog.LeadContact, dialog.SelectedStatus);
        }

        private void OnEditEntry(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                var row = _vm.Rows.FirstOrDefault(r => r.Id == id);
                if (row == null) return;

                var dialog = new AddEditDialog(_vm.GetEditableMembers(), row)
                {
                    Owner = this
                };

                if (dialog.ShowDialog() == true)
                    _vm.UpdateOutreach(id, dialog.SelectedMemberId, dialog.LeadContact, dialog.SelectedStatus);
            }
        }

        private void OnDeleteEntry(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                var row = _vm.Rows.FirstOrDefault(r => r.Id == id);
                if (row == null) return;

                var confirm = new ConfirmDeleteDialog(row.LeadContact)
                {
                    Owner = this
                };

                if (confirm.ShowDialog() == true)
                    _vm.DeleteOutreach(id);
            }
        }
    }
}
