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

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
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
