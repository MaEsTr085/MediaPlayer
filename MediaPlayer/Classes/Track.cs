using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaPlayer.Classes
{
    internal class Track
    {
        public string TrackPath { get; set; }
        public string TrackName { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public string ReleaseYear { get; set; }
        public string Genre { get; set; }
        public string Duration { get; set; }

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
