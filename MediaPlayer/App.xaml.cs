using MediaPlayer.Classes;
using System.Configuration;
using System.Data;
using System.Windows;

namespace MediaPlayer
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ThemeManager.LoadSettings();

            ThemeManager.ApplyTheme(ThemeManager.Settings.Theme);

            var currentTheme = ThemeManager.Settings.Theme;

        }
    }

}
