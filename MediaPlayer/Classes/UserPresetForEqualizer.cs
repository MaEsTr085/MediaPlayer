using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaPlayer.Classes
{
    [Keyless]
    public class UserPresetForEqualizer
    {
        public int Band1 { get; set; }
        public int Band2 { get; set; }
        public int Band3 { get; set; }
        public int Band4 { get; set; }
        public int Band5 { get; set; }
        public int Band6 { get; set; }
        public int Band7 { get; set; }
        public int Band8 { get; set; }
        public int Band9 { get; set; }
    }
}
