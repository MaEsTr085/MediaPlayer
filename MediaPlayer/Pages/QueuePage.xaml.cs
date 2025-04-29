using MediaPlayer.Classes;
using MediaPlayer.Containers;
using MediaPlayer.Controls;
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

namespace MediaPlayer
{
    public partial class QueuePage : Page
    {
        public QueuePage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //using (var context = new MediaPlayerContext())
            //{
            //    AudioLists.queue = new ObservableCollection<Track>(context.Tracks.ToList());
            //}

            lvTracks.ItemsSource = AudioLists.queue;
        }

        private void btnAddTo_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnClearQueue_Click(object sender, RoutedEventArgs e)
        {
            if (AudioLists.queue != null)
                AudioLists.queue.Clear();
        }

        private void btnPlayTrack_Click(object sender, RoutedEventArgs e)
        {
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
