using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace MediaPlayer.Classes
{
    public class RadioStation : INotifyPropertyChanged
    {
        [Key]
        public int Id { get; set; }
        public string? RadioStationName { get; set; }
        public string? RadioStationUrl { get; set; }
        public string? Genre { get; set; }
        public string? Favicon { get; set; }

        [NotMapped]
        public BitmapImage? FaviconImage { get; set; }

        [NotMapped]
        private bool isPlaying = false;

        [NotMapped]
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