using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace MediaPlayer.Classes
{
    public static class ThemeManager
    {
        private static readonly string SettingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "MediaPlayer",
            "settings.json");

        private static AppSettings _settings;

        static ThemeManager()
        {
            LoadSettings();
        }

        public static AppSettings Settings => _settings;

        public static void LoadSettings(bool Recover = false)
        {
            if (Recover)
            {
                _settings = new AppSettings();
                SaveSettings();
            }
            else
            {
                try
                {
                    if (File.Exists(SettingsPath))
                    {
                        var json = File.ReadAllText(SettingsPath);
                        _settings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                    }
                    else
                    {
                        _settings = new AppSettings();
                        SaveSettings();
                    }
                }
                catch
                {
                    _settings = new AppSettings();
                }
            }
        }

        public static List<Theme> GetThemes()
        {
            List<Theme> themes = new();

            if (_settings.DefaultThemes != null && _settings.DefaultThemes.Count != 0)
                foreach (var theme in _settings.DefaultThemes)
                {
                    themes.Add(new Theme(theme.Key, theme.Value[0], theme.Value[1], theme.Value[2]));
                }

            if (_settings.CustomThemes != null && _settings.CustomThemes.Count != 0)
                foreach(var theme in _settings.CustomThemes)
                {
                    themes.Add(new Theme(theme.Key, theme.Value[0], theme.Value[1], theme.Value[2]));
                }

            return themes;
        }

        public static void SaveSettings()
        {
            var dir = Path.GetDirectoryName(SettingsPath);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(_settings, options));
        }

        public static void ApplyTheme(string themeName)
        {
            if (string.IsNullOrEmpty(themeName)) return;

            _settings.Theme = themeName;
            SaveSettings();

            if (_settings.DefaultThemes.Any(t => t.Key == themeName))
            {
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri($"pack://application:,,,/Themes/{themeName}.xaml") });
            }
            else
            {
                // Здесь ваш код применения темы
                var themePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                            "Themes", $"{themeName}.xaml");

                if (File.Exists(themePath))
                {
                    var themeUri = new Uri(themePath, UriKind.Absolute);
                    //Application.Current.Resources.MergedDictionaries[0] = new ResourceDictionary
                    //{
                    //    Source = themeUri
                    //};
                    var themeDict = new ResourceDictionary { Source = themeUri };
                    Application.Current.Resources.MergedDictionaries.Add(themeDict);

                }
            }
        }
    }
}
