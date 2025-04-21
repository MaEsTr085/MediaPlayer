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
        public byte[]? RadioStationFaviconData { get; set; }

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

        [NotMapped]
        public BitmapImage RadioStationFavicon
        {
            get
            {
                return ImageConverter.ByteArrayToBitmapImage(RadioStationFaviconData);
            }
            set
            {
                RadioStationFaviconData = ImageConverter.BitmapImageToByteArray(value);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public RadioStation() { }

        public RadioStation(string radioStationName, string radioStationUrl, string genre, string favicon, byte[] radioStationFaviconData)
        {
            RadioStationName = radioStationName;
            RadioStationUrl = radioStationUrl;
            Genre = genre;
            Favicon = favicon;
            RadioStationFaviconData = radioStationFaviconData;
        }

        public RadioStation(string radioStationName, string radioStationUrl, string genre, string favicon, BitmapImage bitmapImage)
        {
            RadioStationName = radioStationName;
            RadioStationUrl = radioStationUrl;
            Genre = genre;
            Favicon = favicon;
            RadioStationFavicon = bitmapImage;
        }

        public RadioStation(string radioStationName, string radioStationUrl, string genre, string favicon, byte[] radioStationFaviconData, BitmapImage bitmapImage)
        {
            RadioStationName = radioStationName;
            RadioStationUrl = radioStationUrl;
            Genre = genre;
            Favicon = favicon;
            RadioStationFaviconData = radioStationFaviconData;
            RadioStationFavicon = bitmapImage;
        }
    }
}