using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaPlayer.Classes
{
    public class AppSettings
    {
        public string Theme { get; set; } = "MainTheme";
        public Dictionary<string, string[]> DefaultThemes { get; set; } = new() { { "MainTheme", ["#2b2b2b", "#222222", "#383838"] }, { "DarkBlue", ["#3D3C44", "#28272D", "#484652"] } };
        public Dictionary<string, string[]> CustomThemes { get; set; } = new();
    }
}
