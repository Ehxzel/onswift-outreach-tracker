using OutreachTracker.ViewModels;
using OutreachTracker.Views;
using System.Windows;

namespace OutreachTracker
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var vm = new MainViewModel();
            var win = new MainWindow(vm);
            win.Show();
        }
    }
}
