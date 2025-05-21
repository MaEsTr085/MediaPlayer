using MediaPlayer.Classes;
using MediaPlayer.Containers;
using MediaPlayer.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MediaPlayer.Pages
{
    public partial class ParticularAlbumPage : Page
    {
        MainWindow mainWindow = (MainWindow)Application.Current.MainWindow;

        bool playFirst = false;
        bool isOneContextMenu = false;
        bool isAlbumContextMenu = false;
        Track popupTrackOpened = null;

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
            foreach (var track in AudioLists.tracks)
            {
                if (track.Album == tbAlbumName.Text)
                {
                    AudioLists.tracksFromAlbum.Add(track);
                }
            }

            lvTracks.ItemsSource = AudioLists.tracksFromAlbum;

            //if (tbAlbumName.Text.Length > 20)
            //{
            //    tbAlbumName.ToolTip = tbAlbumName.Text;
            //    tbAlbumName.Text = tbAlbumName.Text.Substring(0, 20) + " ...";
            //}

            //if (tbArtist.Text.Length > 22)
            //{
            //    tbArtist.ToolTip = tbArtist.Text;
            //    tbArtist.Text = tbArtist.Text.Substring(0, 22) + " ...";
            //}

            //if (tbAlbumInfo.Text.Length > 24)
            //{
            //    tbAlbumInfo.ToolTip = tbAlbumInfo.Text;
            //    tbAlbumInfo.Text = tbAlbumInfo.Text.Substring(0, 24) + " ...";
            //}

            brdControlSelected.Visibility = Visibility.Collapsed;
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

        private void ToggleVisibilityBorderSelection(bool isEnabled)
        {
            if (isEnabled)
            {
                brdControlSelected.Visibility = Visibility.Visible;
                CheckListViewTracksMargin();

                var opacityAnim = new DoubleAnimation
                {
                    To = 1,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                var scaleAnim = new DoubleAnimation
                {
                    To = 1,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new ElasticEase { EasingMode = EasingMode.EaseOut, Oscillations = 1 }
                };

                brdSelection.BeginAnimation(OpacityProperty, opacityAnim);
                brdSelection.RenderTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
                brdSelection.RenderTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
            }
            else
            {
                var opacityAnim = new DoubleAnimation
                {
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                var scaleAnim = new DoubleAnimation
                {
                    To = 0.8,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new ElasticEase { EasingMode = EasingMode.EaseOut, Oscillations = 1 }
                };

                opacityAnim.Completed += (s, e) =>
                {
                    brdControlSelected.Visibility = Visibility.Collapsed;
                    CheckListViewTracksMargin();
                };

                brdSelection.BeginAnimation(OpacityProperty, opacityAnim);
                brdSelection.RenderTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
                brdSelection.RenderTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
            }
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (AudioLists.tracksFromAlbum.Count(t => t.IsSelected) > 0)
            {
                foreach (var track in AudioLists.tracksFromAlbum)
                {
                    track.OnPropertyChanged(nameof(track.IsAnySelected));
                }

                ToggleVisibilityBorderSelection(true);
                //CheckListViewTracksMargin();

                if (AudioLists.tracksFromAlbum.Count(t => t.IsSelected) > 1)
                {
                    //brdShowAlbum.Visibility = Visibility.Collapsed;
                    brdShowArtist.Visibility = Visibility.Collapsed;
                    btnPlay.Visibility = Visibility.Collapsed;
                }
                else if (AudioLists.tracksFromAlbum.Count(t => t.IsSelected) == 1)
                {
                    //brdShowAlbum.Visibility = Visibility.Visible;
                    brdShowArtist.Visibility = Visibility.Visible;
                    btnPlay.Visibility = Visibility.Visible;
                }

                if (AudioLists.tracksFromAlbum.Count(t => t.IsSelected == true) == AudioLists.tracksFromAlbum.Count())
                {
                    checkBoxSelection.IsChecked = true;
                }

                CheckNumberOfElements();
            }
        }

        private void CheckListViewTracksMargin()
        {
            if (brdControlSelected.Visibility == Visibility.Visible)
            {
                var marginAnim = new ThicknessAnimation
                {
                    To = new Thickness(10, 70, 10, 10),
                    Duration = TimeSpan.FromMilliseconds(300),
                    //EasingFunction = new ElasticEase { EasingMode = EasingMode.EaseOut, Oscillations = 1 }
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                lvTracks.BeginAnimation(MarginProperty, marginAnim);

                //PopupBorder.BeginAnimation(OpacityProperty, opacityAnim);
                //PopupBorder.RenderTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
                //PopupBorder.RenderTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);

                //lvTracks.Margin = new Thickness(10, 70, 10, 10);
            }
            else
            {
                var marginAnim = new ThicknessAnimation
                {
                    To = new Thickness(10),
                    Duration = TimeSpan.FromMilliseconds(500),
                    EasingFunction = new ElasticEase { EasingMode = EasingMode.EaseOut, Oscillations = 1 }
                };

                lvTracks.BeginAnimation(MarginProperty, marginAnim);

                //lvTracks.Margin = new Thickness(10);
            }
        }

        private void CheckNumberOfElements()
        {
            string elements = "";

            if (AudioLists.tracksFromAlbum.Count(t => t.IsSelected == true) == 1)
                elements = "элемент";
            else if (new[] { 2, 3, 4 }.Contains(AudioLists.tracksFromAlbum.Count(t => t.IsSelected == true)) || new[] { 2, 3, 4 }.Contains((int)AudioLists.tracksFromAlbum.Count(t => t.IsSelected == true).ToString().Last()))
                elements = "элемента";
            else
                elements = "элементов";

            tblNumberOFElements.Text = AudioLists.tracksFromAlbum.Count(t => t.IsSelected == true).ToString() + " " + elements;
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            CheckSelectionBorderStatus();

            CheckNumberOfElements();

            if (AudioLists.tracksFromAlbum.Count(t => t.IsSelected == true) == 0)
            {
                foreach (var track in AudioLists.tracksFromAlbum)
                {
                    track.OnPropertyChanged(nameof(track.IsAnySelected));
                }
            }
            else
            {
                if (AudioLists.tracksFromAlbum.Count(t => t.IsSelected) > 1)
                {
                    //brdShowAlbum.Visibility = Visibility.Collapsed;
                    brdShowArtist.Visibility = Visibility.Collapsed;
                    btnPlay.Visibility = Visibility.Collapsed;
                }
                else if (AudioLists.tracksFromAlbum.Count(t => t.IsSelected) == 1)
                {
                    //brdShowAlbum.Visibility = Visibility.Visible;
                    brdShowArtist.Visibility = Visibility.Visible;
                    btnPlay.Visibility = Visibility.Visible;
                }

                if (AudioLists.tracksFromAlbum.Count(t => t.IsSelected == true) != AudioLists.tracksFromAlbum.Count())
                {
                    checkBoxSelection.Unchecked -= checkBoxSelection_Unchecked;
                    checkBoxSelection.IsChecked = false;
                    checkBoxSelection.Unchecked += checkBoxSelection_Unchecked;
                }
            }
        }

        private void checkBoxSelection_Checked(object sender, RoutedEventArgs e)
        {
            foreach (var track in AudioLists.tracksFromAlbum)
            {
                track.IsSelected = true;
            }

            CheckNumberOfElements();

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
            foreach (var track in AudioLists.tracksFromAlbum)
            {
                track.IsSelected = false;
            }

            CheckSelectionBorderStatus();

            lvTracks.Items.Refresh();
        }

        private void btnContextMenu_Click(object sender, RoutedEventArgs e)
        {
            isAlbumContextMenu = false;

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
            ToggleVisibilityBorderSelection(false);
            //CheckListViewTracksMargin();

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
                Track track = AudioLists.tracksFromAlbum.First(t => t.IsSelected);

                AudioLists.queue.Add(track);

                if (AudioLists.queue.Count != 0)
                {
                    MainWindow.playerControl.PlayTrack(AudioLists.queue.First());
                }
            }

            foreach (var track in AudioLists.tracksFromAlbum.Where(t => t.IsSelected))
                track.IsSelected = false;
        }

        private void btnPlayNext_Click(object sender, RoutedEventArgs e)
        {
            Track trackForQueue = null;

            if (isOneContextMenu)
            {
                AudioLists.queue.Add(popupTrackOpened);

                trackForQueue = popupTrackOpened;

                isOneContextMenu = false;
            }
            else
            {
                foreach (var track in AudioLists.tracksFromAlbum.Where(t => t.IsSelected))
                {
                    AudioLists.queue.Add(track);

                    if (trackForQueue == null)
                        trackForQueue = track;
                }
            }

            if (MainWindow.playerControl.audioControl.CurrentPlayingTrack == null)
                MainWindow.playerControl.PlayTrack(trackForQueue);

            mainWindow.MessagePopup.Show("Треки добавлены в очередь воспроизведения");
        }

        private void brdSelect_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            AudioLists.tracksFromAlbum.First(t => t.Id == popupTrackOpened.Id).IsSelected = true;

            popupContextMenuParticularTrack.IsOpen = false;
            subPopupContextMenuParticularTrackAddTo.IsOpen = false;
        }

        private void brdAddToParticularPlaylist_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var lbitem = (FrameworkElement)e.OriginalSource;
            Playlist destPlaylist = (Playlist)lbitem.DataContext;

            bool hasSameTracks = false;
            bool hasSameTrackInPlaylist = false;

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
            else if (isAlbumContextMenu)
            {
                using (var context = new MediaPlayerContext())
                {
                    int lastPosition = 0;

                    foreach (var track in AudioLists.tracksFromAlbum)
                    {
                        if (!context.TracksInPlaylists.Any(t => t.PlaylistId == destPlaylist.Id && t.TrackId == track.Id))
                        {
                            if (context.TracksInPlaylists.Any(t => t.PlaylistId == destPlaylist.Id))
                            {
                                if (lastPosition == 0)
                                    lastPosition = context.TracksInPlaylists.Where(t => t.PlaylistId == destPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist).Last().TrackPositionInPlaylist + 1;
                                else
                                    lastPosition += 1;
                            }
                            else
                            {
                                lastPosition += 1;
                            }

                            context.TracksInPlaylists.Add(new TracksInPlaylist(destPlaylist.Id, track.Id, lastPosition));
                        }
                        else
                            hasSameTracks = true;
                    }

                    context.SaveChanges();
                }
            }
            else
            {
                using (var context = new MediaPlayerContext())
                {
                    int lastPosition = 0;

                    foreach (var track in AudioLists.tracksFromAlbum.Where(t => t.IsSelected))
                    {
                        if (!context.TracksInPlaylists.Any(t => t.PlaylistId == destPlaylist.Id && t.TrackId == track.Id))
                        {
                            if (context.TracksInPlaylists.Any(t => t.PlaylistId == destPlaylist.Id))
                            {
                                if (lastPosition == 0)
                                    lastPosition = context.TracksInPlaylists.Where(t => t.PlaylistId == destPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist).Last().TrackPositionInPlaylist + 1;
                                else
                                    lastPosition += 1;
                            }
                            else
                            {
                                lastPosition += 1;
                            }

                            context.TracksInPlaylists.Add(new TracksInPlaylist(destPlaylist.Id, track.Id, lastPosition));
                        }
                        else
                            hasSameTracks = true;
                    }

                    context.SaveChanges();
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
            if (isOneContextMenu)
            {
                AudioLists.queue.Add(popupTrackOpened);

                isOneContextMenu = false;
            }
            else
            {
                foreach (var track in AudioLists.tracksFromAlbum.Where(t => t.IsSelected))
                {
                    AudioLists.queue.Add(track);
                }
            }

            mainWindow.MessagePopup.Show($"Треки добавлены в очередь воспроизведения");
        }

        private void brdAddToNewPlaylist_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (isOneContextMenu)
            {
                FrameClass.playlistFrame = mainWindow.mainFrame;
                FrameClass.playlistFrame.Navigate(new PlaylistPage(popupTrackOpened));

                mainWindow.CheckButtonState(mainWindow.btnPlaylist);
            }
            else if (isAlbumContextMenu)
            {
                FrameClass.playlistFrame = mainWindow.mainFrame;
                FrameClass.playlistFrame.Navigate(new PlaylistPage(AudioLists.tracksFromAlbum.ToList()));

                mainWindow.CheckButtonState(mainWindow.btnPlaylist);
            }
            else
            {
                if (AudioLists.tracksFromAlbum.Where(t => t.IsSelected).Count() == 1)
                {
                    FrameClass.playlistFrame = mainWindow.mainFrame;
                    FrameClass.playlistFrame.Navigate(new PlaylistPage(AudioLists.tracksFromAlbum.First(t => t.IsSelected)));

                    mainWindow.CheckButtonState(mainWindow.btnPlaylist);
                }
                else
                {
                    FrameClass.playlistFrame = mainWindow.mainFrame;
                    FrameClass.playlistFrame.Navigate(new PlaylistPage(AudioLists.tracksFromAlbum.Where(t => t.IsSelected).ToList()));

                    mainWindow.CheckButtonState(mainWindow.btnPlaylist);
                }
            }
        }

        //private void brdShowAlbum_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        //{
        //    if (isOneContextMenu)
        //    {
        //        FrameClass.particularAlbumFrame = mainWindow.mainFrame;
        //        FrameClass.particularAlbumFrame.Navigate(new ParticularAlbumPage(AudioLists.albums.First(a => a.Name == popupTrackOpened.Album)));

        //        isOneContextMenu = false;
        //    }
        //    else
        //    {
        //        FrameClass.particularAlbumFrame = mainWindow.mainFrame;
        //        FrameClass.particularAlbumFrame.Navigate(new ParticularAlbumPage(AudioLists.albums.First(a => a.Name == AudioLists.tracks.First(t => t.IsSelected).Album)));
        //    }
        //}

        private void brdShowArtist_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) // Возможно сделаю (надеюсь)
        {

        }

        private async void brdParticularAddTo_MouseEnter(object sender, MouseEventArgs e)
        {
            await Task.Delay(500);

            if (!isAlbumContextMenu)
            {
                Border button = sender as Border;
                subPopupContextMenuParticularTrackAddTo.PlacementTarget = button;
                subPopupContextMenuParticularTrackAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
                subPopupContextMenuParticularTrackAddTo.IsOpen = true;

                lbPlaylistsParticular.ItemsSource = AudioLists.playlists;
            }
            else
            {
                Border button = sender as Border;
                subPopupContextMenuParticularAlbumAddTo.PlacementTarget = button;
                subPopupContextMenuParticularAlbumAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
                subPopupContextMenuParticularAlbumAddTo.IsOpen = true;

                lbPlaylistsParticularMore.ItemsSource = AudioLists.playlists;
            }
        }

        private void brdParticularAddTo_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!isAlbumContextMenu)
            {
                Border button = sender as Border;
                subPopupContextMenuParticularTrackAddTo.PlacementTarget = button;
                subPopupContextMenuParticularTrackAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
                subPopupContextMenuParticularTrackAddTo.IsOpen = true;

                lbPlaylistsParticular.ItemsSource = AudioLists.playlists;
            }
            else
            {
                Border button = sender as Border;
                subPopupContextMenuParticularAlbumAddTo.PlacementTarget = button;
                subPopupContextMenuParticularAlbumAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
                subPopupContextMenuParticularAlbumAddTo.IsOpen = true;

                lbPlaylistsParticularMore.ItemsSource = AudioLists.playlists;
            }
        }

        private void CheckSelectionBorderStatus()
        {
            if (AudioLists.tracksFromAlbum.Any(t => t.IsAnySelected))
            {
                ToggleVisibilityBorderSelection(true);
                //CheckListViewTracksMargin();
            }
            else
            {
                ToggleVisibilityBorderSelection(false);
                //CheckListViewTracksMargin();
            }

            if (AudioLists.tracksFromAlbum.Count(t => t.IsSelected == true) == AudioLists.tracksFromAlbum.Count())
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

        private void brdListViewItem_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!AudioLists.tracksFromAlbum.First().IsAnySelected)
            {
                var lbitem = (FrameworkElement)e.OriginalSource;
                popupTrackOpened = (Track)lbitem.DataContext;

                var mousePosition = e.GetPosition(this);
                popupContextMenuParticularTrack.PlacementTarget = this;
                popupContextMenuParticularTrack.Placement = System.Windows.Controls.Primitives.PlacementMode.Relative;
                popupContextMenuParticularTrack.HorizontalOffset = mousePosition.X - 5;
                popupContextMenuParticularTrack.VerticalOffset = mousePosition.Y - 5;
                popupContextMenuParticularTrack.IsOpen = true;

                isOneContextMenu = true;
            }
        }

        private void btnPlayAll_Click(object sender, RoutedEventArgs e)
        {
            if (AudioLists.tracksFromAlbum?.Count != 0 && AudioLists.tracksFromAlbum != null)
            {
                AudioLists.queue = AudioLists.tracksFromAlbum;
                MainWindow.playerControl.PlayTrack(AudioLists.queue.First());
            }
        }

        private void btnPlayRandomly_Click(object sender, RoutedEventArgs e)
        {
            if (AudioLists.tracksFromAlbum?.Count != 0 && AudioLists.tracksFromAlbum != null)
            {
                ObservableCollection<Track> randomTracksFromAlbum = new ObservableCollection<Track>(AudioLists.tracksFromAlbum);

                AudioLists.queue = new ObservableCollection<Track>(ShuffleTracks(randomTracksFromAlbum));

                MainWindow.playerControl.PlayTrack(AudioLists.queue.First());
            }
        }

        private void btnAdditional_Click(object sender, RoutedEventArgs e)
        {
            lbPlaylistsParticularMore.ItemsSource = AudioLists.playlists;

            isAlbumContextMenu = true;

            Button button = sender as Button;
            popupContextMenuParticularAlbum.PlacementTarget = button;
            popupContextMenuParticularAlbum.Placement = System.Windows.Controls.Primitives.PlacementMode.Center;
            popupContextMenuParticularAlbum.VerticalOffset = (popupContextMenuParticularAlbum.ActualHeight * 2 + button.ActualHeight * 2);
            popupContextMenuParticularAlbum.IsOpen = true;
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

        private void popupContextMenuMore_Closed(object sender, EventArgs e)
        {
            subPopupContextMenuAddTo.IsOpen = false;
        }

        private void popupContextMenuParticularTrack_Closed(object sender, EventArgs e)
        {
            subPopupContextMenuParticularTrackAddTo.IsOpen = false;
        }

        private void popupContextMenuParticularAlbum_Closed(object sender, EventArgs e)
        {
            subPopupContextMenuParticularAlbumAddTo.IsOpen = false;

            isAlbumContextMenu = false;
        }
    }
}
