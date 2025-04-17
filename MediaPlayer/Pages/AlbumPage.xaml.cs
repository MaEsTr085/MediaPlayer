using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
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
using MediaPlayer.Classes;
using MediaPlayer.Controls;
using MediaPlayer.Pages;
using MediaPlayer.Model;
using TagLib;
using TagLib.Ape;
using MediaPlayer.Containers;
using System.Windows.Interop;

namespace MediaPlayer
{
    public partial class AlbumPage : Page
    {
        public static Track currentSelectedTrack;

        //static List<string> files;

        //static List<Album> albums;

        //public static ObservableCollection<Track> tracks;

        public AlbumPage()
        {
            InitializeComponent();

            //lvAlbumMainTable.Items.Clear();

            //files = new List<string>();
            //albums = new List<Album>();
            //tracks = new ObservableCollection<Track>();

            //using (var context = new MediaPlayerContext())
            //{
            //    AudioLists.tracks = new(context.Tracks.ToList());
            //    AudioLists.albums = new(context.Albums.ToList());
            //}
        }

        private void Grid_Loaded(object sender, RoutedEventArgs e)
        {
            //tcAlbums.SelectedIndex = 0;

            //List<Album> albums = new List<Album>();

            //for (int i = 1; i <= 20; i++)
            //{
            //    albums.Add(new Album($"Album{i}", $"Artist{i}", new byte[0]));
            //}

            //lvAlbumMainTable.ItemsSource = albums;

            //List<Track> tracks = new List<Track>();

            //for (int i = 1; i <= 5; i++)
            //{
            //    tracks.Add(new Track($"Track{i}", $"Artist{i}", $"Album{i}", "1985", "Hard Rock", "4:00"));
            //}

            //lvTracks.ItemsSource = tracks;
            
            //lvTracks.ItemsSource = AudioLists.tracks;
            //lvAlbumMainTable.ItemsSource = AudioLists.albums;
        }

        private void btnRandomOrder_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnRandomOrder1_Click(object sender, RoutedEventArgs e)
        {
           
        }

        private void lvTracks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            currentSelectedTrack = ((Track)lvTracks.SelectedItem);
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

            //if (((MainWindow)Application.Current.MainWindow).gridMain.RowDefinitions[1].Height == new GridLength(0))
            //{
            //    ((MainWindow)Application.Current.MainWindow).AnimatePlayerShow();
            //}
        }

        private void btnAddFolder_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFolderDialog dialog = new();

            dialog.Multiselect = false;
            dialog.Title = "Выберите папку...";

            // Show open folder dialog box
            bool? result = dialog.ShowDialog();

            // Process open folder dialog box results
            if (result == true)
            {
                // Get the selected folder
                //MessageBox.Show(dialog.FolderName);
                //MessageBox.Show(dialog.SafeFolderName);


                //MainWindow.playerControl.GetFilesList(dialog.FolderName);
                //MainWindow.playerControl.GetTrackList();

                //lvTracks.ItemsSource = MainWindow.playerControl.tracks;

                if (Directory.Exists(dialog.FolderName))
                {
                    using (var context = new MediaPlayerContext())
                    {
                        if (context.MainFolders.Any(e => e.Folder == dialog.FolderName ))
                        {
                            MessageBox.Show("Путь уже указан");
                        }
                        else
                        {
                            context.MainFolders.Add(new MainFolder() { Folder = dialog.FolderName });

                            MediaLoader.LoadMedia(dialog.FolderName);

                            context.SaveChanges();
                        }
                    }

                    //if (TracksFromDB.GetMainFolders() == dialog.FolderName)
                    //    MessageBox.Show("Данный путь уже добавлен");
                    //else if (TracksFromDB.GetMainFolders() == "")
                    //    TracksFromDB.AddMainFolder(dialog.FolderName);
                    //else
                    //    MessageBox.Show("Путь уже указан");
                }

                //MainWindow.playerControl.GetFilesList(TracksFromDB.GetMainFolders());
                //MainWindow.playerControl.GetTrackList();
                //MainWindow.playerControl.GetAlbums();

                lvTracks.ItemsSource = AudioLists.tracks;
                lvAlbumMainTable.ItemsSource = AudioLists.albums;
            }
        }

        private void Image_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var item = sender as Image;
            var lbitem = (FrameworkElement)e.OriginalSource;
            Album alb = (Album)lbitem.DataContext;
            FrameClass.particularAlbumFrame = ((MainWindow)Application.Current.MainWindow).mainFrame;
            FrameClass.particularAlbumFrame.Navigate(new ParticularAlbumPage(alb.Name, alb.Artist, alb.Name + " " + alb.Artist, alb.AlbumImage));
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            lvTracks.ItemsSource = AudioLists.tracks;
            lvAlbumMainTable.ItemsSource = AudioLists.albums;
        }
    }
}
