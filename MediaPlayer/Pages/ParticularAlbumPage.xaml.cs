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
        public static ObservableCollection<Track> currentAlbum = new ObservableCollection<Track>();

        public ParticularAlbumPage()
        {
            InitializeComponent();
        }

        public ParticularAlbumPage(string albumName, string artist, string albumInfo, BitmapImage imgAlbumCover)
        {
            InitializeComponent();

            tbAlbumName.Text = albumName;
            tbArtist.Text = artist;
            tbAlbumInfo.Text = albumInfo;
            this.imgAlbumCover.Source = imgAlbumCover;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //for (int i = 0; i < 20; i++)
            //{
            //    lvTracks.Items.Add(new Track($"Track{i + 1}", $"Artist{i + 1}", $"Album{i + 1}", "1986", "Rock", "4:30", (uint)i + 1));
            //}

            currentAlbum = new ObservableCollection<Track>();

            using (var context = new MediaPlayerContext())
            {
                foreach (var track in AudioLists.tracks)
                {
                    if (track.Album == tbAlbumName.Text)
                    {
                        currentAlbum.Add(track);
                    }
                }

                lvTracks.ItemsSource = currentAlbum;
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
            AudioLists.tracks = currentAlbum;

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
