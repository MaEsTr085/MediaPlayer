using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace MediaPlayer.Classes
{
    public class RadioStation : INotifyPropertyChanged
    {
        public string? RadioStationName { get; set; }
        public string? RadioStationUrl { get; set; }
        public string? Genre { get; set; }
        public string? Favicon { get; set; }
        public BitmapImage? FaviconImage { get; set; }

        private bool isPlaying = false;
        public bool IsPlaying
        {
            get => isPlaying;
            set
            {
                if (isPlaying != value)
                {
                    isPlaying = value;
                    OnPropertyChanged(nameof(IsPlaying));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public RadioStation() { }

        public RadioStation(string radioStationName, string radioStationUrl, string genre, string favicon)
        {
            RadioStationName = radioStationName;
            RadioStationUrl = radioStationUrl;
            Genre = genre;
            Favicon = favicon;
            FaviconImage = null;
        }

        public RadioStation(string radioStationName, string radioStationUrl, string genre, string favicon, BitmapImage faviconImage) : this(radioStationName, radioStationUrl, genre, favicon)
        {
            FaviconImage = faviconImage;
        }
    }
}