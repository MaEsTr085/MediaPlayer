using MediaPlayer.Classes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaPlayer.Containers
{
    internal class AudioLists
    {
        public static ObservableCollection<Track>? tracks;

        public static ObservableCollection<Track>? tracksFromAlbum;

        public static ObservableCollection<Album>? albums;

        public static ObservableCollection<RadioStation>? radioStations;

        public static ObservableCollection<RadioStation>? myRadioStations;

        public static ObservableCollection<Playlist>? playlists;

        public static ObservableCollection<Track>? tracksInPlaylist;

        public static ObservableCollection<Track>? queue;
    }
}
