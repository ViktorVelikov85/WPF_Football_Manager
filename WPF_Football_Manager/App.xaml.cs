using System.Windows;
using WPF_Football_Manager.Themes;

namespace WPF_Football_Manager
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ThemeManager.ApplyTheme(false);
        }
    }
}