using MediaPlayer.Containers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MediaPlayer.Classes
{
    public class Album : INotifyPropertyChanged
    {
        private bool isSelected = false;

        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Artist { get; set; }
        public byte[] AlbumImageData { get; set; }

        [NotMapped]
        public BitmapImage AlbumImage
        {
            get
            {
                return ImageConverter.ByteArrayToBitmapImage(AlbumImageData);
            }
            set
            {
                AlbumImageData = ImageConverter.BitmapImageToByteArray(value);
            }
        }

        [NotMapped]
        public bool IsSelected
        {
            get => isSelected; set
            {
                isSelected = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsAnySelected));
            }
        }

        [NotMapped]
        public bool IsAnySelected
        {
            get
            {
                return AudioLists.albums.Any(a => a.IsSelected);
            }
        }

        public Album(string name, string artist, byte[] imageData)
        {
            Name = name;
            Artist = artist;
            AlbumImageData = imageData;
        }

        public Album(int id, string name, string artist, byte[] imageData)
        {
            Id = id;
            Name = name;
            Artist = artist;
            AlbumImageData = imageData;
        }

        public Album() { }

        public event PropertyChangedEventHandler PropertyChanged;

        public virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
