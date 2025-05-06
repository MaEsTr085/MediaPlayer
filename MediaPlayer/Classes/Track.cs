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

namespace MediaPlayer.Classes
{
    public class Track : INotifyPropertyChanged
    {
        private bool isSelected = false;

        [Key]
        public int Id { get; set; }
        public string TrackPath { get; set; }
        public string TrackName { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public string ReleaseYear { get; set; }
        public string Genre { get; set; }
        public string Duration { get; set; }
        public uint TrackPosition { get; set; }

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
                return AudioLists.tracks.Any(t => t.IsSelected);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public Track(string trackName, string artist, string album, string releaseYear, string genre, string duration, uint trackPosition)
        {
            TrackName = trackName;
            Artist = artist;
            Album = album;
            ReleaseYear = releaseYear;
            Genre = genre;
            Duration = duration;
            TrackPosition = trackPosition;
            TrackPath = "";
        }

        public Track(string trackName, string artist, string album, string releaseYear, string genre, string duration, uint trackPosition, string trackPath)
        {
            TrackName = trackName;
            Artist = artist;
            Album = album;
            ReleaseYear = releaseYear;
            Genre = genre;
            Duration = duration;
            TrackPosition = trackPosition;
            TrackPath = trackPath;
        }
    }
}
