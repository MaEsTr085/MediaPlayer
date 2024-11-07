using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MediaPlayer.Classes
{
    public class Track : INotifyPropertyChanged
    {
        public string TrackPath { get; set; }
        public string TrackName { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public string ReleaseYear { get; set; }
        public string Genre { get; set; }
        public string Duration { get; set; }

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

        public Track(string trackName, string artist, string album, string releaseYear, string genre, string duration)
        {
            TrackName = trackName;
            Artist = artist;
            Album = album;
            ReleaseYear = releaseYear;
            Genre = genre;
            Duration = duration;
            TrackPath = "";
        }

        public Track(string trackName, string artist, string album, string releaseYear, string genre, string duration, string trackPath)
        {
            TrackName = trackName;
            Artist = artist;
            Album = album;
            ReleaseYear = releaseYear;
            Genre = genre;
            Duration = duration;
            TrackPath = trackPath;
        }
    }
}
