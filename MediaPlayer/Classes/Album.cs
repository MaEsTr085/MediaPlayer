using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaPlayer.Classes
{
    class Album
    {
        public string Name { get; set; }
        public string Artist { get; set; }

        public Album(string name, string artist)
        {
            Name = name;
            Artist = artist;
        }
    }
}
