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
        public Dictionary<string, string[]> DefaultThemes { get; set; } = new() { { "MainTheme", [] } };
        public Dictionary<string, string[]> CustomThemes { get; set; } = new();
    }
}
