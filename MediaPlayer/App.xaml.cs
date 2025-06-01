using MediaPlayer.Classes;
using MediaPlayer.Model;
using System.Configuration;
using System.Data;
using System.IO;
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

            var themePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Themes");

            if (!Directory.Exists(themePath))
                Directory.CreateDirectory(themePath);

            ThemeManager.LoadSettings();

            ThemeManager.ApplyTheme(ThemeManager.Settings.Theme);

            var currentTheme = ThemeManager.Settings.Theme;

            using (var context = new MediaPlayerContext())
            {
                if (context.EqualizerCustomPresets.Count() == 0)
                {
                    context.EqualizerCustomPresets.Add(new EqualizerCustomPreset());
                    context.SaveChanges();
                }
            }
        }
    }

}
