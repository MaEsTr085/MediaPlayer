using MediaPlayer.Classes;
using MediaPlayer.Containers;
using MediaPlayer.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MediaPlayer.Pages
{
    public partial class ParticularPlaylistPage : Page
    {
        List<TracksInPlaylist> tracksInPlaylist;
        Playlist? currentPlaylist;

        bool playFirst = false;

        public ParticularPlaylistPage()
        {
            InitializeComponent();

            tracksInPlaylist = new List<TracksInPlaylist>();

            currentPlaylist = null;

            AudioLists.tracksInPlaylist = new ObservableCollection<Track>();
        }

        public ParticularPlaylistPage(Playlist playlist) : this()
        {
            currentPlaylist = playlist;

            tbPlaylistName.Text = playlist.Name;
            tbTracksNumber.Text = currentPlaylist.GetNumberOfElements;
            this.imgPlaylistCover.Source = playlist.PlaylistImage;
        }

        public ParticularPlaylistPage(Playlist playlist, bool playFirst = false) : this(playlist)
        {
            this.playFirst = playFirst;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            using (var context = new MediaPlayerContext())
            {
                tracksInPlaylist = context.TracksInPlaylists.Where(t => t.PlaylistId == currentPlaylist.Id).ToList();

                if (tracksInPlaylist != null)
                    foreach (var track in tracksInPlaylist)
                    {
                        AudioLists.tracksInPlaylist.Add(context.Tracks.Where(t => t.Id == track.TrackId).FirstOrDefault());
                    }
            }
            
            if (playFirst)
            {
                AudioLists.queue = AudioLists.tracksInPlaylist;

                if (AudioLists.tracksInPlaylist != null)
                {
                    MainWindow.playerControl.PlayTrack(AudioLists.tracksInPlaylist.First());
                }
            }

            lvTracks.ItemsSource = AudioLists.tracksInPlaylist;

            if (tbPlaylistName.Text.Length > 20)
            {
                tbPlaylistName.ToolTip = tbPlaylistName.Text;
                tbPlaylistName.Text = tbPlaylistName.Text.Substring(0, 20) + " ...";
            }

            if (tbTracksNumber.Text.Length > 24)
            {
                tbTracksNumber.ToolTip = tbTracksNumber.Text;
                tbTracksNumber.Text = tbTracksNumber.Text.Substring(0, 24) + " ...";
            }
        }
        private void btnPlayTrack_Click(object sender, RoutedEventArgs e)
        {
            AudioLists.queue = AudioLists.tracksInPlaylist;

            var button = sender as Button;
            var item = button?.DataContext;

            var track = item as Track;
            if (track != null)
            {
                MainWindow.playerControl.PlayTrack(track);
            }
        }
    }
}
