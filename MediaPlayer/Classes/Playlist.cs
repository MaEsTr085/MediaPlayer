using MediaPlayer.Containers;
using MediaPlayer.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing.Printing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using static System.Net.Mime.MediaTypeNames;

namespace MediaPlayer.Classes
{
    public class Playlist : INotifyPropertyChanged
    {
        private bool isSelected = false;

        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public byte[] PlaylistImageData { get; set; }

        [NotMapped]
        public bool IsSelected { get => isSelected; set 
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
                return AudioLists.playlists.Any(p => p.IsSelected);
            }
        }

        [NotMapped]
        public BitmapImage PlaylistImage
        {
            get
            {
                return ImageConverter.ByteArrayToBitmapImage(PlaylistImageData);
            }
            set
            {
                PlaylistImageData = ImageConverter.BitmapImageToByteArray(value);
            }
        }

        [NotMapped]
        public int GetNumberOfTracks
        {
            get
            {
                using (var context = new MediaPlayerContext())
                {
                    return context.TracksInPlaylists.Where(t => t.PlaylistId == Id).Count();
                }
            }
        }

        [NotMapped]
        public string GetNumberOfElements
        {
            get
            {
                string elements = "";
                if (GetNumberOfTracks == 1)
                    elements = "элемент";
                else if (new[] { 2, 3, 4 }.Contains(GetNumberOfTracks) || new[] { 2, 3, 4 }.Contains((int)GetNumberOfTracks.ToString().Last()))
                    elements = "элемента";
                else
                    elements = "элементов";

                return GetNumberOfTracks + " " + elements;
            }
        }

        public Playlist(string name, byte[] imageData)
        {
            Name = name;
            PlaylistImageData = imageData;
        }

        public Playlist(int id, string name, byte[] imageData)
        {
            Id = id;
            Name = name;
            PlaylistImageData = imageData;
        }

        public Playlist() { }

        public event PropertyChangedEventHandler PropertyChanged;

        public virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
