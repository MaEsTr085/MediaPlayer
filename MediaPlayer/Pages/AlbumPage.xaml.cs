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
        Track popupTrackOpened = null;

        enum Tabs
        {
            AlbumTab,
            TrackTab
        }

        Tabs currentTab;

        enum AlbumSorting
        {
            Alphabet,
            YearOfRelease,
            Artist
        }

        AlbumSorting currentSorting;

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

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            await Task.Run(() =>
            {
                Dispatcher.InvokeAsync(() =>
                {
                    lvTracks.ItemsSource = AudioLists.tracks;
                    lvAlbumMainTable.ItemsSource = AudioLists.albums;
                });

                if (AudioLists.albums.Any(a => a.IsSelected))
                    foreach (var album in AudioLists.albums.Where(a => a.IsSelected))
                    {
                        album.IsSelected = false;
                    }

                if (AudioLists.tracks.Any(t => t.IsSelected))
                    foreach (var track in AudioLists.tracks.Where(t => t.IsSelected))
                    {
                        track.IsSelected = false;
                    }
            });

            currentTab = Tabs.AlbumTab;

            brdControlSelected.Visibility = Visibility.Collapsed;
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (AudioLists.albums.Count(a => a.IsSelected) > 0 || AudioLists.tracks.Count(t => t.IsSelected) > 0)
            {
                foreach (var album in AudioLists.albums)
                {
                    album.OnPropertyChanged(nameof(album.IsAnySelected));
                }

                foreach (var track in AudioLists.tracks)
                {
                    track.OnPropertyChanged(nameof(track.IsAnySelected));
                }

                brdControlSelected.Visibility = Visibility.Visible;

                if (currentTab == Tabs.AlbumTab)
                {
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

                    if (AudioLists.albums.Count(a => a.IsSelected == true) == AudioLists.albums.Count())
                    {
                        checkBoxSelection.IsChecked = true;
                    }
                }
                else
                {
                    if (AudioLists.tracks.Count(t => t.IsSelected) > 1)
                    {
                        brdShowAlbum.Visibility = Visibility.Collapsed;
                        brdShowArtist.Visibility = Visibility.Collapsed;
                        btnPlay.Visibility = Visibility.Collapsed;
                    }
                    else if (AudioLists.tracks.Count(t => t.IsSelected) == 1)
                    {
                        brdShowAlbum.Visibility = Visibility.Visible;
                        brdShowArtist.Visibility = Visibility.Visible;
                        btnPlay.Visibility = Visibility.Visible;
                    }

                    if (AudioLists.tracks.Count(t => t.IsSelected == true) == AudioLists.tracks.Count())
                    {
                        checkBoxSelection.IsChecked = true;
                    }
                }

                CheckNumberOfElements();
            }
        }

        private void CheckNumberOfElements()
        {
            string elements = "";

            if (currentTab == Tabs.AlbumTab)
            {
                if (AudioLists.albums.Count(a => a.IsSelected == true) == 1)
                    elements = "элемент";
                else if (new[] { 2, 3, 4 }.Contains(AudioLists.albums.Count(a => a.IsSelected == true)) || new[] { 2, 3, 4 }.Contains((int)AudioLists.albums.Count(a => a.IsSelected == true).ToString().Last()))
                    elements = "элемента";
                else
                    elements = "элементов";

                tblNumberOFElements.Text = AudioLists.albums.Count(a => a.IsSelected == true).ToString() + " " + elements;
            }
            else
            {
                if (AudioLists.tracks.Count(t => t.IsSelected == true) == 1)
                    elements = "элемент";
                else if (new[] { 2, 3, 4 }.Contains(AudioLists.tracks.Count(t => t.IsSelected == true)) || new[] { 2, 3, 4 }.Contains((int)AudioLists.tracks.Count(t => t.IsSelected == true).ToString().Last()))
                    elements = "элемента";
                else
                    elements = "элементов";

                tblNumberOFElements.Text = AudioLists.tracks.Count(t => t.IsSelected == true).ToString() + " " + elements;
            }
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            CheckSelectionBorderStatus();

            CheckNumberOfElements();

            if (AudioLists.albums.Count(a => a.IsSelected == true) == 0 || AudioLists.tracks.Count(t => t.IsSelected == true) == 0)
            {
                foreach (var album in AudioLists.albums)
                {
                    album.OnPropertyChanged(nameof(album.IsAnySelected));
                }

                foreach (var track in AudioLists.tracks)
                {
                    track.OnPropertyChanged(nameof(track.IsAnySelected));
                }
            }
            else
            {
                if (currentTab == Tabs.AlbumTab)
                {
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

                    if (AudioLists.albums.Count(a => a.IsSelected == true) != AudioLists.albums.Count())
                    {
                        checkBoxSelection.Unchecked -= checkBoxSelection_Unchecked;
                        checkBoxSelection.IsChecked = false;
                        checkBoxSelection.Unchecked += checkBoxSelection_Unchecked;
                    }
                }
                else
                {
                    if (AudioLists.tracks.Count(t => t.IsSelected) > 1)
                    {
                        brdShowAlbum.Visibility = Visibility.Collapsed;
                        brdShowArtist.Visibility = Visibility.Collapsed;
                        btnPlay.Visibility = Visibility.Collapsed;
                    }
                    else if (AudioLists.tracks.Count(t => t.IsSelected) == 1)
                    {
                        brdShowAlbum.Visibility = Visibility.Visible;
                        brdShowArtist.Visibility = Visibility.Visible;
                        btnPlay.Visibility = Visibility.Visible;
                    }

                    if (AudioLists.tracks.Count(t => t.IsSelected == true) != AudioLists.tracks.Count())
                    {
                        checkBoxSelection.Unchecked -= checkBoxSelection_Unchecked;
                        checkBoxSelection.IsChecked = false;
                        checkBoxSelection.Unchecked += checkBoxSelection_Unchecked;
                    }
                }
            }
        }

        private void checkBoxSelection_Checked(object sender, RoutedEventArgs e)
        {
            if (currentTab == Tabs.AlbumTab)
            {
                foreach (var album in AudioLists.albums)
                {
                    album.IsSelected = true;
                }
            }
            else
            {
                foreach (var track in AudioLists.tracks)
                {
                    track.IsSelected = true;
                }
            }

            CheckNumberOfElements();

            lvAlbumMainTable.Items.Refresh();

            lvTracks.Items.Refresh();
        }

        private void checkBoxSelection_Unchecked(object sender, RoutedEventArgs e)
        {
            HideSelection();
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            HideSelection();
        }

        private void HideSelection()
        {
            if (currentTab == Tabs.AlbumTab)
            {
                foreach (var album in AudioLists.albums)
                {
                    album.IsSelected = false;
                }
            }
            else
            {
                foreach (var track in AudioLists.tracks)
                {
                    track.IsSelected = false;
                }
            }

            CheckSelectionBorderStatus();

            lvAlbumMainTable.Items.Refresh();

            lvTracks.Items.Refresh();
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

            if (AudioLists.tracksFromAlbum != null)
                AudioLists.tracksFromAlbum.Clear();
            else
                AudioLists.tracksFromAlbum = new ObservableCollection<Track>();

            if (currentTab == Tabs.AlbumTab)
            {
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
            else
            {
                if (isOneContextMenu)
                {
                    AudioLists.queue.Add(popupTrackOpened);

                    if (AudioLists.queue.Count != 0)
                    {
                        MainWindow.playerControl.PlayTrack(AudioLists.queue.First());
                    }

                    isOneContextMenu = false;
                }
                else
                {
                    Track track = AudioLists.tracks.First(t => t.IsSelected);

                    AudioLists.queue.Add(track);

                    if (AudioLists.queue.Count != 0)
                    {
                        MainWindow.playerControl.PlayTrack(AudioLists.queue.First());
                    }
                }
            }
        }

        private void btnPlayNext_Click(object sender, RoutedEventArgs e)
        {
            Track trackForQueue = null;

            if (currentTab == Tabs.AlbumTab)
            {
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
            }
            else
            {
                if (isOneContextMenu)
                {
                    AudioLists.queue.Add(popupTrackOpened);

                    trackForQueue = popupTrackOpened;

                    isOneContextMenu = false;
                }
                else
                {
                    foreach (var track in AudioLists.tracks.Where(t => t.IsSelected))
                    {
                        AudioLists.queue.Add(track);

                        if (trackForQueue == null)
                            trackForQueue = track;
                    }
                }
            }

            if (MainWindow.playerControl.audioControl.CurrentPlayingTrack == null)
                MainWindow.playerControl.PlayTrack(trackForQueue);

            mainWindow.MessagePopup.Show("Треки добавлены в очередь воспроизведения");
        }

        private void brdSelect_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (currentTab == Tabs.AlbumTab)
                AudioLists.albums.First(a => a.Id == popupAlbumOpened.Id).IsSelected = true;
            else
                AudioLists.tracks.First(t => t.Id == popupTrackOpened.Id).IsSelected = true;

            popupContextMenuParticularAlbum.IsOpen = false;
            subPopupContextMenuParticularAlbumAddTo.IsOpen = false;
        }

        private void brdAddToParticularPlaylist_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var lbitem = (FrameworkElement)e.OriginalSource;
            Playlist destPlaylist = (Playlist)lbitem.DataContext;

            bool hasSameTracks = false;
            bool hasSameTrackInPlaylist = false;

            if (currentTab == Tabs.AlbumTab)
            {
                if (isOneContextMenu)
                {
                    using (var context = new MediaPlayerContext())
                    {
                        if (context.Tracks.Any(t => t.Album == popupAlbumOpened.Name))
                            foreach (var track in context.Tracks.Where(t => t.Album == popupAlbumOpened.Name).OrderBy(t => t.TrackPosition))
                            {
                                int lastPosition = 0;

                                if (!context.TracksInPlaylists.Any(t => t.PlaylistId == destPlaylist.Id && t.TrackId == track.Id))
                                {
                                    if (context.TracksInPlaylists.Any(t => t.PlaylistId == destPlaylist.Id))
                                        lastPosition = context.TracksInPlaylists.Where(t => t.PlaylistId == destPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist).Last().TrackPositionInPlaylist + 1;

                                    context.TracksInPlaylists.Add(new TracksInPlaylist(destPlaylist.Id, track.Id, lastPosition == 0 ? 1 : lastPosition));
                                }
                                else
                                    hasSameTracks = true;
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

                                    if (!context.TracksInPlaylists.Any(t => t.PlaylistId == destPlaylist.Id && t.TrackId == track.Id))
                                    {
                                        if (context.TracksInPlaylists.Any(t => t.PlaylistId == destPlaylist.Id))
                                            lastPosition = context.TracksInPlaylists.Where(t => t.PlaylistId == destPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist).Last().TrackPositionInPlaylist + 1;

                                        context.TracksInPlaylists.Add(new TracksInPlaylist(destPlaylist.Id, track.Id, lastPosition == 0 ? 1 : lastPosition));
                                    }
                                    else
                                        hasSameTracks = true;
                                }
                        }

                        context.SaveChanges();
                    }
                }
            }
            else
            {
                if (isOneContextMenu)
                {
                    using (var context = new MediaPlayerContext())
                    {
                        int lastPosition = 0;

                        if (!context.TracksInPlaylists.Any(t => t.PlaylistId == destPlaylist.Id && t.TrackId == popupTrackOpened.Id))
                        {
                            if (context.TracksInPlaylists.Any(t => t.PlaylistId == destPlaylist.Id))
                                lastPosition = context.TracksInPlaylists.Where(t => t.PlaylistId == destPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist).Last().TrackPositionInPlaylist + 1;

                            context.TracksInPlaylists.Add(new TracksInPlaylist(destPlaylist.Id, popupTrackOpened.Id, lastPosition == 0 ? 1 : lastPosition));

                            context.SaveChanges();
                        }
                        else
                            hasSameTrackInPlaylist = true;
                    }

                    isOneContextMenu = false;
                }
                else
                {
                    using (var context = new MediaPlayerContext())
                    {
                        foreach (var track in AudioLists.tracks.Where(t => t.IsSelected))
                        {
                            int lastPosition = 0;

                            if (!context.TracksInPlaylists.Any(t => t.PlaylistId == destPlaylist.Id && t.TrackId == track.Id))
                            {
                                if (context.TracksInPlaylists.Any(t => t.PlaylistId == destPlaylist.Id))
                                    lastPosition = context.TracksInPlaylists.Where(t => t.PlaylistId == destPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist).Last().TrackPositionInPlaylist + 1;

                                context.TracksInPlaylists.Add(new TracksInPlaylist(destPlaylist.Id, track.Id, lastPosition == 0 ? 1 : lastPosition));
                            }
                            else
                                hasSameTracks = true;
                        }

                        context.SaveChanges();
                    }
                }
            }

            if (!hasSameTracks)
                mainWindow.MessagePopup.Show($"Треки успешно добавлены в {destPlaylist.Name}");
            else if (!hasSameTrackInPlaylist)
                mainWindow.MessagePopup.Show($"Данный трек уже находится в {destPlaylist.Name}");
            else
                mainWindow.MessagePopup.Show($"Недостающие треки добавлены в {destPlaylist.Name}");
        }

        private void brdAddToQueue_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (currentTab == Tabs.AlbumTab)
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
            }

            else
            {
                if (isOneContextMenu)
                {
                    AudioLists.queue.Add(popupTrackOpened);

                    isOneContextMenu = false;
                }
                else
                {
                    foreach (var track in AudioLists.tracks.Where(t => t.IsSelected))
                    {
                        AudioLists.queue.Add(track);
                    }
                }
            }

            mainWindow.MessagePopup.Show($"Треки добавлены в очередь воспроизведения");
        }

        private void brdAddToNewPlaylist_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (currentTab == Tabs.AlbumTab)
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
            else
            {
                if (isOneContextMenu)
                {
                    FrameClass.playlistFrame = mainWindow.mainFrame;
                    FrameClass.playlistFrame.Navigate(new PlaylistPage(popupTrackOpened));

                    mainWindow.CheckButtonState(mainWindow.btnPlaylist);
                }
                else
                {
                    if (AudioLists.tracks.Where(t => t.IsSelected).Count() == 1)
                    {
                        FrameClass.playlistFrame = mainWindow.mainFrame;
                        FrameClass.playlistFrame.Navigate(new PlaylistPage(AudioLists.tracks.First(t => t.IsSelected)));

                        mainWindow.CheckButtonState(mainWindow.btnPlaylist);
                    }
                    else
                    {
                        FrameClass.playlistFrame = mainWindow.mainFrame;
                        FrameClass.playlistFrame.Navigate(new PlaylistPage(AudioLists.tracks.Where(t => t.IsSelected).ToList()));

                        mainWindow.CheckButtonState(mainWindow.btnPlaylist);
                    }
                }
            }
        }

        private void brdShowAlbum_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (currentTab == Tabs.AlbumTab)
            {
                if (isOneContextMenu)
                {
                    FrameClass.particularAlbumFrame = mainWindow.mainFrame;
                    FrameClass.particularAlbumFrame.Navigate(new ParticularAlbumPage(popupAlbumOpened));

                    isOneContextMenu = false;
                }
                else
                {
                    FrameClass.particularAlbumFrame = mainWindow.mainFrame;
                    FrameClass.particularAlbumFrame.Navigate(new ParticularAlbumPage(AudioLists.albums.First(a => a.IsSelected)));
                }
            }
            else
            {
                if (isOneContextMenu)
                {
                    FrameClass.particularAlbumFrame = mainWindow.mainFrame;
                    FrameClass.particularAlbumFrame.Navigate(new ParticularAlbumPage(AudioLists.albums.First(a => a.Name == popupTrackOpened.Album)));

                    isOneContextMenu = false;
                }
                else
                {
                    FrameClass.particularAlbumFrame = mainWindow.mainFrame;
                    FrameClass.particularAlbumFrame.Navigate(new ParticularAlbumPage(AudioLists.albums.First(a => a.Name == AudioLists.tracks.First(t => t.IsSelected).Album)));
                }
            }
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

        private void tcAlbums_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source is TabControl)
            {
                switch (tcAlbums.SelectedIndex)
                {
                    case 0:
                        currentTab = Tabs.AlbumTab;
                        break;
                    case 1:
                        currentTab = Tabs.TrackTab;
                        break;
                }

                CheckNumberOfElements();

                CheckSelectionBorderStatus();
            }
        }

        private void CheckSelectionBorderStatus()
        {
            if (currentTab == Tabs.AlbumTab)
            {
                if (AudioLists.albums.Any(a => a.IsAnySelected))
                {
                    brdControlSelected.Visibility = Visibility.Visible;
                }
                else
                {
                    brdControlSelected.Visibility = Visibility.Collapsed;
                }

                if (AudioLists.albums.Count(a => a.IsSelected == true) == AudioLists.albums.Count())
                {
                    checkBoxSelection.IsChecked = true;
                }
                else
                {
                    checkBoxSelection.Unchecked -= checkBoxSelection_Unchecked;
                    checkBoxSelection.IsChecked = false;
                    checkBoxSelection.Unchecked += checkBoxSelection_Unchecked;
                }
            }
            else
            {
                if (AudioLists.tracks.Any(t => t.IsAnySelected))
                {
                    brdControlSelected.Visibility = Visibility.Visible;
                }
                else
                {
                    brdControlSelected.Visibility = Visibility.Collapsed;
                }

                if (AudioLists.tracks.Count(t => t.IsSelected == true) == AudioLists.tracks.Count())
                {
                    checkBoxSelection.IsChecked = true;
                }
                else
                {
                    checkBoxSelection.Unchecked -= checkBoxSelection_Unchecked;
                    checkBoxSelection.IsChecked = false;
                    checkBoxSelection.Unchecked += checkBoxSelection_Unchecked;
                }
            }
        }

        private void brdListViewItem_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!AudioLists.tracks.First().IsAnySelected)
            {
                var lbitem = (FrameworkElement)e.OriginalSource;
                popupTrackOpened = (Track)lbitem.DataContext;

                var mousePosition = e.GetPosition(this);
                popupContextMenuParticularAlbum.PlacementTarget = this;
                popupContextMenuParticularAlbum.Placement = System.Windows.Controls.Primitives.PlacementMode.Relative;
                popupContextMenuParticularAlbum.HorizontalOffset = mousePosition.X - 5;
                popupContextMenuParticularAlbum.VerticalOffset = mousePosition.Y - 5;
                popupContextMenuParticularAlbum.IsOpen = true;

                isOneContextMenu = true;
            }
        }

        private void btnPlayRandomly_Click(object sender, RoutedEventArgs e)
        {
            if (AudioLists.tracks?.Count != 0 && AudioLists.tracks != null)
            {
                ObservableCollection<Track> randomTracks = new ObservableCollection<Track>(AudioLists.tracks);

                AudioLists.queue = new ObservableCollection<Track>(ShuffleTracks(randomTracks));

                MainWindow.playerControl.PlayTrack(AudioLists.queue.First());
            }
        }

        private ObservableCollection<Track> ShuffleTracks(ObservableCollection<Track> tracks)
        {
            Random random = new Random();

            if (tracks != null)
            {
                for (int i = tracks.Count - 1; i >= 1; i--)
                {
                    int j = random.Next(i + 1);
                    var temp = tracks[j];
                    tracks[j] = tracks[i];
                    tracks[i] = temp;
                }

                return tracks;
            }
            else
                return null;
        }

        private void btnShowAlbumSortingList_Click(object sender, RoutedEventArgs e)
        {
            BitmapImage img = new BitmapImage();

            Button button = sender as Button;
            popupAlbumSorting.PlacementTarget = button;
            popupAlbumSorting.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
            popupAlbumSorting.HorizontalOffset = button.ActualWidth / 4;
            popupAlbumSorting.IsOpen = true;

            //img.BeginInit();
            //img.UriSource = new Uri("pack://application:,,,/Images/show_list_up.png");
            //img.EndInit();
            //imgAlbumSortingList.Source = img;
        }

        private void Page_KeyDown(object sender, KeyEventArgs e)
        {
            if (popupAlbumSorting.IsOpen && e.Key == Key.Escape)
                popupAlbumSorting.IsOpen = false;
        }

        private void brdAlphabetSorting_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            BitmapImage img = new BitmapImage();

            popupAlbumSorting.IsOpen = false;

            //img.BeginInit();
            //img.UriSource = new Uri("pack://application:,,,/Images/show_list.png");
            //img.EndInit();
            //imgAlbumSortingList.Source = img;

            tblAlbumSortingList.Text = tblAlphabetSorting.Text;
            rectAlphabetSorting.Visibility = Visibility.Visible;
            rectYearOfReleaseSorting.Visibility = Visibility.Hidden;
            rectArtistSorting.Visibility = Visibility.Hidden;

            //using (var context = new MediaPlayerContext())
            //{
            //    AudioLists.albums = new(context.Albums.OrderBy(a => a.Name));
            //}

            List<Album> temp_albums = new();

            foreach(var album in AudioLists.albums.OrderBy(a => a.Name))
            {
                temp_albums.Add(album);
            }

            AudioLists.albums = new(temp_albums);

            temp_albums.Clear();

            lvAlbumMainTable.ItemsSource = AudioLists.albums;

            lvAlbumMainTable.Items.Refresh();

            currentSorting = AlbumSorting.Alphabet;
        }

        private void brdYearOfReleaseSorting_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            BitmapImage img = new BitmapImage();

            popupAlbumSorting.IsOpen = false;

            //img.BeginInit();
            //img.UriSource = new Uri("pack://application:,,,/Images/show_list.png");
            //img.EndInit();
            //imgAlbumSortingList.Source = img;

            tblAlbumSortingList.Text = tblYearOfReleaseSorting.Text;
            rectAlphabetSorting.Visibility = Visibility.Hidden;
            rectYearOfReleaseSorting.Visibility = Visibility.Visible;
            rectArtistSorting.Visibility = Visibility.Hidden;

            //using (var context = new MediaPlayerContext())
            //{
            //    List<Track> tracks = context.Tracks.OrderBy(t => t.ReleaseYear).ToList();
            //    AudioLists.albums = new ObservableCollection<Album>();
            //    foreach (var track in tracks)
            //    {
            //        AudioLists.albums.Add(context.Albums.Where(a => a.Name == track.Album).First());
            //    }
            //}

            List<Album> temp_albums = new();
            List<Track> temp_tracks = new();

            foreach (var track in AudioLists.tracks.OrderBy(t => t.ReleaseYear))
            {
                if (!temp_tracks.Any(t => t.Album == track.Album))
                    temp_tracks.Add(track);
            }

            foreach(var track in temp_tracks)
            {
                temp_albums.Add(AudioLists.albums.First(a => a.Name == track.Album));
            }

            AudioLists.albums = new(temp_albums);

            temp_tracks.Clear();
            temp_albums.Clear();

            lvAlbumMainTable.ItemsSource = AudioLists.albums;

            lvAlbumMainTable.Items.Refresh();

            currentSorting = AlbumSorting.YearOfRelease;
        }

        private void brdArtistSorting_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            BitmapImage img = new BitmapImage();

            popupAlbumSorting.IsOpen = false;

            //img.BeginInit();
            //img.UriSource = new Uri("pack://application:,,,/Images/show_list.png");
            //img.EndInit();
            //imgAlbumSortingList.Source = img;

            tblAlbumSortingList.Text = tblArtistSorting.Text;
            rectAlphabetSorting.Visibility = Visibility.Hidden;
            rectYearOfReleaseSorting.Visibility = Visibility.Hidden;
            rectArtistSorting.Visibility = Visibility.Visible;

            List<Album> temp_albums = new();

            foreach (var album in AudioLists.albums.OrderBy(a => a.Artist))
            {
                temp_albums.Add(album);
            }

            AudioLists.albums = new(temp_albums);

            temp_albums.Clear();

            lvAlbumMainTable.ItemsSource = AudioLists.albums;

            lvAlbumMainTable.Items.Refresh();

            currentSorting = AlbumSorting.Artist;
        }
    }
}
