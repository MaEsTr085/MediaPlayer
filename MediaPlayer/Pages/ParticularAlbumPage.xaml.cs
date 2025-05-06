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

namespace MediaPlayer.Pages
{
    public partial class ParticularAlbumPage : Page
    {
        bool playFirst = false;

        public ParticularAlbumPage()
        {
            InitializeComponent();

            AudioLists.tracksFromAlbum = new ObservableCollection<Track>();
        }

        public ParticularAlbumPage(Album album) : this()
        {
            tbAlbumName.Text = album.Name;
            tbArtist.Text = album.Artist;
            tbAlbumInfo.Text = album.Name + " - " + album.Artist;
            this.imgAlbumCover.Source = album.AlbumImage;
        }

        public ParticularAlbumPage(Album album, bool playFirst = false) : this(album)
        {
            this.playFirst = playFirst;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            using (var context = new MediaPlayerContext())
            {
                foreach (var track in AudioLists.tracks)
                {
                    if (track.Album == tbAlbumName.Text)
                    {
                        AudioLists.tracksFromAlbum.Add(track);
                    }
                }

                lvTracks.ItemsSource = AudioLists.tracksFromAlbum;
            }

            if (tbAlbumName.Text.Length > 20)
            {
                tbAlbumName.ToolTip = tbAlbumName.Text;
                tbAlbumName.Text = tbAlbumName.Text.Substring(0, 20) + " ...";
            }

            if (tbArtist.Text.Length > 22)
            {
                tbArtist.ToolTip = tbArtist.Text;
                tbArtist.Text = tbArtist.Text.Substring(0, 22) + " ...";
            }

            if (tbAlbumInfo.Text.Length > 24)
            {
                tbAlbumInfo.ToolTip = tbAlbumInfo.Text;
                tbAlbumInfo.Text = tbAlbumInfo.Text.Substring(0, 24) + " ...";
            }
        }
        private void btnPlayTrack_Click(object sender, RoutedEventArgs e)
        {
            AudioLists.queue = AudioLists.tracksFromAlbum;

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
