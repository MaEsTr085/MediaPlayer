using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaPlayer.Classes
{
    public class Theme
    {
        public int Id { get; set; }
        public string? ThemeName { get; set; }
        public string? MainWindowBackground { get; set; }
        public string? LeftZoneBackground { get; set; }
        public string? PlayerZoneBackground { get; set; }

        public Theme(string? themeName, string? mainWindowBackground, string? leftZoneBackground, string? playerZoneBackground)
        {
            ThemeName = themeName;
            MainWindowBackground = mainWindowBackground;
            LeftZoneBackground = leftZoneBackground;
            PlayerZoneBackground = playerZoneBackground;
        }
    }
}
