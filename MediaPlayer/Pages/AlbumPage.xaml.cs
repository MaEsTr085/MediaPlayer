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
using MediaPlayer.UserControls;

namespace MediaPlayer
{
    public partial class AlbumPage : Page
    {
        public static Track currentSelectedTrack;

        MainWindow mainWindow = (MainWindow)Application.Current.MainWindow;

        bool isOneContextMenu = false;
        Album popupAlbumOpened = null;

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
            AudioLists.queue = AudioLists.tracks;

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

        private async void btnAddFolder_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFolderDialog dialog = new();

            dialog.Multiselect = false;
            dialog.Title = "Выберите папку...";
            dialog.Multiselect = false;

            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                if (Directory.Exists(dialog.FolderName))
                {
                    using (var context = new MediaPlayerContext())
                    {
                        if (context.MainFolders.Any(e => e.Folder == dialog.FolderName ))
                        {
                            mainWindow.MessagePopup.Show("Путь уже указан");
                        }
                        else
                        {
                            context.MainFolders.Add(new MainFolder() { Folder = dialog.FolderName });

                            MediaLoader.LoadMedia(dialog.FolderName);

                            context.SaveChanges();

                            await Task.Run(async () => await LoadData());

                            lvTracks.ItemsSource = AudioLists.tracks;
                            lvAlbumMainTable.ItemsSource = AudioLists.albums;

                            mainWindow.MessagePopup.Show("Путь успешно добавлен");
                        }
                    }
                }
            }
        }

        private async Task LoadData()
        {
            await using (var context = new MediaPlayerContext())
            {
                AudioLists.tracks = new ObservableCollection<Track>(context.Tracks.ToList());
                AudioLists.albums = new ObservableCollection<Album>(context.Albums.ToList());
            }
        }

        private void Image_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var item = sender as Image;
            var lbitem = (FrameworkElement)e.OriginalSource;
            Album album = (Album)lbitem.DataContext;
            FrameClass.particularAlbumFrame = ((MainWindow)Application.Current.MainWindow).mainFrame;
            FrameClass.particularAlbumFrame.Navigate(new ParticularAlbumPage(album));
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            lvTracks.ItemsSource = AudioLists.tracks;
            lvAlbumMainTable.ItemsSource = AudioLists.albums;

            if (AudioLists.albums.Any(a => a.IsSelected))
                foreach(var album in AudioLists.albums.Where(a => a.IsSelected))
                {
                    album.IsSelected = false;
                }

            brdControlSelected.Visibility = Visibility.Collapsed;
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (AudioLists.albums.Count(a => a.IsSelected) > 0)
            {

                foreach (var albums in AudioLists.albums)
                {
                    albums.OnPropertyChanged(nameof(albums.IsAnySelected));
                }

                brdControlSelected.Visibility = Visibility.Visible;

                if (AudioLists.albums.Count(a => a.IsSelected) > 1)
                {
                    brdShowAlbum.Visibility = Visibility.Collapsed;
                    brdShowArtist.Visibility = Visibility.Collapsed;
                    btnPlay.Visibility = Visibility.Collapsed;
                }
                else if (AudioLists.albums.Count(a => a.IsSelected) == 1)
                {
                    brdShowAlbum.Visibility = Visibility.Visible;
                    brdShowArtist.Visibility = Visibility.Visible;
                    btnPlay.Visibility = Visibility.Visible;
                }

                CheckNumberOfElements();

                if (AudioLists.albums.Count(a => a.IsSelected == true) == AudioLists.albums.Count())
                {
                    checkBoxSelection.IsChecked = true;
                }
            }
        }

        private void CheckNumberOfElements()
        {
            string elements = "";
            if (AudioLists.albums.Count(a => a.IsSelected == true) == 1)
                elements = "элемент";
            else if (new[] { 2, 3, 4 }.Contains(AudioLists.albums.Count(a => a.IsSelected == true)) || new[] { 2, 3, 4 }.Contains((int)AudioLists.albums.Count(a => a.IsSelected == true).ToString().Last()))
                elements = "элемента";
            else
                elements = "элементов";

            tblNumberOFElements.Text = AudioLists.albums.Count(a => a.IsSelected == true).ToString() + " " + elements;
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            if (AudioLists.albums.Count(a => a.IsSelected == true) == 0)
            {
                brdControlSelected.Visibility = Visibility.Collapsed;

                checkBoxSelection.IsChecked = false;
            }
            else
            {
                CheckNumberOfElements();

                if (AudioLists.albums.Count(a => a.IsSelected == true) != AudioLists.albums.Count())
                {
                    checkBoxSelection.Unchecked -= checkBoxSelection_Unchecked;
                    checkBoxSelection.IsChecked = false;
                    checkBoxSelection.Unchecked += checkBoxSelection_Unchecked;
                }

                if (AudioLists.albums.Count(a => a.IsSelected) > 1)
                {
                    brdShowAlbum.Visibility = Visibility.Collapsed;
                    brdShowArtist.Visibility = Visibility.Collapsed;
                    btnPlay.Visibility = Visibility.Collapsed;
                }
                else if (AudioLists.albums.Count(a => a.IsSelected) == 1)
                {
                    brdShowAlbum.Visibility = Visibility.Visible;
                    brdShowArtist.Visibility = Visibility.Visible;
                    btnPlay.Visibility = Visibility.Visible;
                }
            }
        }

        private void checkBoxSelection_Checked(object sender, RoutedEventArgs e)
        {
            foreach (var album in AudioLists.albums)
            {
                album.IsSelected = true;
            }

            CheckNumberOfElements();

            lvAlbumMainTable.Items.Refresh();
        }

        private void checkBoxSelection_Unchecked(object sender, RoutedEventArgs e)
        {
            foreach (var album in AudioLists.albums)
            {
                album.IsSelected = false;
            }

            brdControlSelected.Visibility = Visibility.Collapsed;

            lvAlbumMainTable.Items.Refresh();
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            HideSelection();
        }

        private void HideSelection()
        {
            foreach (var album in AudioLists.albums)
            {
                album.IsSelected = false;
            }

            brdControlSelected.Visibility = Visibility.Collapsed;

            checkBoxSelection.IsChecked = false;

            lvAlbumMainTable.Items.Refresh();
        }

        private void btnContextMenu_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            popupContextMenuMore.PlacementTarget = button;
            popupContextMenuMore.Placement = System.Windows.Controls.Primitives.PlacementMode.Center;
            popupContextMenuMore.VerticalOffset = (popupContextMenuMore.ActualHeight * 2 + button.ActualHeight * 2);
            popupContextMenuMore.IsOpen = true;
        }

        private async void btnAddTo_MouseEnter(object sender, MouseEventArgs e)
        {
            await Task.Delay(500);

            Border button = sender as Border;
            subPopupContextMenuAddTo.PlacementTarget = button;
            subPopupContextMenuAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
            subPopupContextMenuAddTo.IsOpen = true;

            lbPlaylists.ItemsSource = AudioLists.playlists;
        }

        private void btnAddTo_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Border button = sender as Border;
            subPopupContextMenuAddTo.PlacementTarget = button;
            subPopupContextMenuAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
            subPopupContextMenuAddTo.IsOpen = true;

            lbPlaylists.ItemsSource = AudioLists.playlists;
        }

        private void btnPlay_Click(object sender, RoutedEventArgs e)
        {
            brdControlSelected.Visibility = Visibility.Collapsed;

            AudioLists.tracksFromAlbum.Clear();

            if (isOneContextMenu)
            {
                using (var context = new MediaPlayerContext())
                {
                    if (context.Tracks.Any(t => t.Album == popupAlbumOpened.Name))
                        foreach (var track in context.Tracks.Where(t => t.Album == popupAlbumOpened.Name).OrderBy(t => t.TrackPosition))
                        {
                            AudioLists.tracksFromAlbum.Add(track);
                        }
                }

                AudioLists.queue = AudioLists.tracksFromAlbum;

                if (AudioLists.queue.Count != 0)
                {
                    MainWindow.playerControl.PlayTrack(AudioLists.queue.First());
                }

                isOneContextMenu = false;
            }
            else
            {
                Album album = AudioLists.albums.First(a => a.IsSelected);

                using (var context = new MediaPlayerContext())
                {
                    if (context.Tracks.Any(t => t.Album == album.Name))
                        foreach (var track in context.Tracks.Where(t => t.Album == album.Name).OrderBy(t => t.TrackPosition))
                        {
                            AudioLists.tracksFromAlbum.Add(track);
                        }
                }

                AudioLists.queue = AudioLists.tracksFromAlbum;

                if (AudioLists.queue.Count != 0)
                {
                    MainWindow.playerControl.PlayTrack(AudioLists.queue.First());
                }
            }
        }

        private void btnPlayNext_Click(object sender, RoutedEventArgs e)
        {
            Track trackForQueue = null;

            if (isOneContextMenu)
            {
                using (var context = new MediaPlayerContext())
                {
                    if (context.Tracks.Any(t => t.Album == popupAlbumOpened.Name))
                        foreach (var track in context.Tracks.Where(t => t.Album == popupAlbumOpened.Name).OrderBy(t => t.TrackPosition))
                        {
                            AudioLists.queue.Add(track);

                            if (trackForQueue == null)
                                trackForQueue = track;
                        }
                }

                isOneContextMenu = false;
            }
            else
            {
                using (var context = new MediaPlayerContext())
                {
                    foreach (var album in AudioLists.albums.Where(a => a.IsSelected))
                    {
                        if (context.Tracks.Any(t => t.Album == album.Name))
                            foreach (var track in context.Tracks.Where(t => t.Album == album.Name).OrderBy(t => t.TrackPosition))
                            {
                                AudioLists.queue.Add(track);

                                if (trackForQueue == null)
                                    trackForQueue = track;
                            }
                    }
                }
            }

            if (MainWindow.playerControl.audioControl.CurrentPlayingTrack == null)
                MainWindow.playerControl.PlayTrack(trackForQueue);

            mainWindow.MessagePopup.Show("Треки добавлены в очередь воспроизведения");
        }

        private void brdSelect_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            AudioLists.albums.First(a => a.Id == popupAlbumOpened.Id).IsSelected = true;

            popupContextMenuParticularAlbum.IsOpen = false;
            subPopupContextMenuParticularAlbumAddTo.IsOpen = false;
        }

        private void brdAddToParticularPlaylist_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var lbitem = (FrameworkElement)e.OriginalSource;
            Playlist destPlaylist = (Playlist)lbitem.DataContext;

            if (isOneContextMenu)
            {
                using (var context = new MediaPlayerContext())
                {
                    if (context.Tracks.Any(t => t.Album == popupAlbumOpened.Name))
                        foreach (var track in context.Tracks.Where(t => t.Album == popupAlbumOpened.Name).OrderBy(t => t.TrackPosition))
                        {
                            int lastPosition = 0;

                            if (context.TracksInPlaylists.Any(t => t.PlaylistId == destPlaylist.Id))
                                lastPosition = context.TracksInPlaylists.Where(t => t.PlaylistId == destPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist).Last().TrackPositionInPlaylist + 1;

                            context.TracksInPlaylists.Add(new TracksInPlaylist(destPlaylist.Id, track.Id, lastPosition == 0 ? 1 : lastPosition));
                        }

                    context.SaveChanges();
                }

                isOneContextMenu = false;
            }
            else
            {
                using (var context = new MediaPlayerContext())
                {
                    foreach (var album in AudioLists.albums.Where(a => a.IsSelected))
                    {
                        if (context.Tracks.Any(t => t.Album == album.Name))
                            foreach (var track in context.Tracks.Where(t => t.Album == album.Name).OrderBy(t => t.TrackPosition))
                            {
                                int lastPosition = 0;

                                if (context.TracksInPlaylists.Any(t => t.PlaylistId == destPlaylist.Id))
                                    lastPosition = context.TracksInPlaylists.Where(t => t.PlaylistId == destPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist).Last().TrackPositionInPlaylist + 1;

                                context.TracksInPlaylists.Add(new TracksInPlaylist(destPlaylist.Id, track.Id, lastPosition == 0 ? 1 : lastPosition));
                            }
                    }

                    context.SaveChanges();
                }
            }

            mainWindow.MessagePopup.Show($"Треки успешно добавлены в {destPlaylist.Name}");
        }

        private void brdAddToQueue_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (isOneContextMenu)
            {
                using (var context = new MediaPlayerContext())
                {
                    if (context.Tracks.Any(t => t.Album == popupAlbumOpened.Name))
                        foreach (var track in context.Tracks.Where(t => t.Album == popupAlbumOpened.Name).OrderBy(t => t.TrackPosition))
                        {
                            AudioLists.queue.Add(track);
                        }
                }

                isOneContextMenu = false;
            }
            else
            {
                using (var context = new MediaPlayerContext())
                {
                    foreach (var album in AudioLists.albums.Where(a => a.IsSelected))
                    {
                        if (context.Tracks.Any(t => t.Album == album.Name))
                            foreach (var track in context.Tracks.Where(t => t.Album == album.Name).OrderBy(t => t.TrackPosition))
                            {
                                AudioLists.queue.Add(track);
                            }
                    }
                }
            }

            mainWindow.MessagePopup.Show($"Треки добавлены в очередь воспроизведения");
        }

        private void brdAddToNewPlaylist_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (isOneContextMenu)
            {
                FrameClass.playlistFrame = mainWindow.mainFrame;
                FrameClass.playlistFrame.Navigate(new PlaylistPage(popupAlbumOpened));

                mainWindow.CheckButtonState(mainWindow.btnPlaylist);
            }
            else
            {
                if (AudioLists.albums.Where(a => a.IsSelected).Count() == 1)
                {
                    FrameClass.playlistFrame = mainWindow.mainFrame;
                    FrameClass.playlistFrame.Navigate(new PlaylistPage(AudioLists.albums.First(a => a.IsSelected)));

                    mainWindow.CheckButtonState(mainWindow.btnPlaylist);
                }
                else
                {
                    FrameClass.playlistFrame = mainWindow.mainFrame;
                    FrameClass.playlistFrame.Navigate(new PlaylistPage(AudioLists.albums.Where(a => a.IsSelected).ToList()));

                    mainWindow.CheckButtonState(mainWindow.btnPlaylist);
                }
            }
        }

        private void brdShowAlbum_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (isOneContextMenu)
            {
                FrameClass.particularAlbumFrame = mainWindow.mainFrame;
                FrameClass.particularAlbumFrame.Navigate(new ParticularAlbumPage(popupAlbumOpened));
            }
            else
            {
                FrameClass.particularAlbumFrame = mainWindow.mainFrame;
                FrameClass.particularAlbumFrame.Navigate(new ParticularAlbumPage(AudioLists.albums.First(a => a.IsSelected)));
            }

            isOneContextMenu = false;
        }

        private void brdShowArtist_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) // Возможно сделаю (надеюсь)
        {
            
        }

        private void Image_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!AudioLists.albums.First().IsAnySelected)
            {
                var lbitem = (FrameworkElement)e.OriginalSource;
                popupAlbumOpened = (Album)lbitem.DataContext;

                Image image = sender as Image;
                var mousePosition = e.GetPosition(this);
                popupContextMenuParticularAlbum.PlacementTarget = this;
                popupContextMenuParticularAlbum.Placement = System.Windows.Controls.Primitives.PlacementMode.Relative;
                popupContextMenuParticularAlbum.HorizontalOffset = mousePosition.X - 5;
                popupContextMenuParticularAlbum.VerticalOffset = mousePosition.Y - 5;
                popupContextMenuParticularAlbum.IsOpen = true;

                isOneContextMenu = true;
            }
        }

        private async void brdParticularAddTo_MouseEnter(object sender, MouseEventArgs e)
        {
            await Task.Delay(500);

            Border button = sender as Border;
            subPopupContextMenuParticularAlbumAddTo.PlacementTarget = button;
            subPopupContextMenuParticularAlbumAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
            subPopupContextMenuParticularAlbumAddTo.IsOpen = true;

            lbPlaylistsParticular.ItemsSource = AudioLists.playlists;
        }

        private void brdParticularAddTo_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Border button = sender as Border;
            subPopupContextMenuParticularAlbumAddTo.PlacementTarget = button;
            subPopupContextMenuParticularAlbumAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
            subPopupContextMenuParticularAlbumAddTo.IsOpen = true;

            lbPlaylistsParticular.ItemsSource = AudioLists.playlists;
        }
    }
}
