using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaPlayer.Classes
{
    public class RadioStationDB
    {
        public int Id { get; set; }
        public string? RadioStationName { get; set; }
        public string? RadioStationUrl { get; set; }
        public string? Genre { get; set; }
        public string? Favicon { get; set; }
    }
}
