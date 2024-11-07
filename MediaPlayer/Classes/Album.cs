using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MediaPlayer.Classes
{
    public class Album
    {
        public string Name { get; set; }
        public string Artist { get; set; }
        public byte[] ImageByte { get; set; }
        public BitmapImage AlbumImage { get; set; }

        public Album(string name, string artist, byte[] imageByte)
        {
            Name = name;
            Artist = artist;
            ImageByte = imageByte;
        }

        public Album(string name, string artist, BitmapImage image)
        {
            Name = name;
            Artist = artist;
            AlbumImage = image;
        }
    }
}
