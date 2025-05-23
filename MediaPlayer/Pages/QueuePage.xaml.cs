using MediaPlayer.Classes;
using MediaPlayer.Containers;
using MediaPlayer.Controls;
using MediaPlayer.Model;
using MediaPlayer.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MediaPlayer
{
    public partial class QueuePage : Page
    {
        MainWindow mainWindow = (MainWindow)Application.Current.MainWindow;

        List<Track> queue;
        bool isOneContextMenu = false;
        Track popupTrackOpened = null;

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

            brdControlSelected.Visibility = Visibility.Collapsed;

            lvTracks.ItemsSource = AudioLists.queue;
        }

        private void btnQueueAddTo_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnClearQueue_Click(object sender, RoutedEventArgs e)
        {
            if (AudioLists.queue != null)
                AudioLists.queue.Clear();

            MainWindow.playerControl.audioControl.Stop();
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

        private void ToggleVisibilityBorderSelection(bool isEnabled)
        {
            if (isEnabled)
            {
                brdControlSelected.Visibility = Visibility.Visible;
                //CheckListViewTracksMargin();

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
                    //CheckListViewTracksMargin();
                };

                brdSelection.BeginAnimation(OpacityProperty, opacityAnim);
                brdSelection.RenderTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
                brdSelection.RenderTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
            }
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (AudioLists.queue.Count(t => t.IsSelected) > 0)
            {
                foreach (var track in AudioLists.queue)
                {
                    track.OnPropertyChanged(nameof(track.IsAnySelected));
                }

                ToggleVisibilityBorderSelection(true);
                //CheckListViewTracksMargin();

                if (AudioLists.queue.Count(t => t.IsSelected) > 1)
                {
                    brdTrackUp.Visibility = Visibility.Collapsed;
                    brdTrackDown.Visibility = Visibility.Collapsed;
                    brdShowAlbum.Visibility = Visibility.Collapsed;
                    brdShowArtist.Visibility = Visibility.Collapsed;
                    btnPlay.Visibility = Visibility.Collapsed;
                }
                else if (AudioLists.queue.Count(t => t.IsSelected) == 1)
                {
                    brdShowAlbum.Visibility = Visibility.Visible;
                    brdShowArtist.Visibility = Visibility.Visible;
                    btnPlay.Visibility = Visibility.Visible;

                    if (AudioLists.queue.First(t => t.IsSelected) == AudioLists.queue.First())
                    {
                        brdTrackUp.Visibility = Visibility.Collapsed;
                        brdTrackDown.Visibility = Visibility.Visible;
                    }
                    else if (AudioLists.queue.First(t => t.IsSelected) == AudioLists.queue.Last())
                    {
                        brdTrackUp.Visibility = Visibility.Visible;
                        brdTrackDown.Visibility = Visibility.Collapsed;
                    }
                    else
                    {
                        brdTrackUp.Visibility = Visibility.Visible;
                        brdTrackDown.Visibility = Visibility.Visible;
                    }
                }

                if (AudioLists.queue.Count(t => t.IsSelected == true) == AudioLists.queue.Count())
                {
                    checkBoxSelection.IsChecked = true;
                }

                CheckNumberOfElements();
            }
        }

        private void CheckNumberOfElements()
        {
            string elements = "";

            if (AudioLists.queue.Count(t => t.IsSelected == true) == 1)
                elements = "элемент";
            else if (new[] { 2, 3, 4 }.Contains(AudioLists.queue.Count(t => t.IsSelected == true)) || new[] { 2, 3, 4 }.Contains((int)AudioLists.queue.Count(t => t.IsSelected == true).ToString().Last()))
                elements = "элемента";
            else
                elements = "элементов";

            tblNumberOFElements.Text = AudioLists.queue.Count(t => t.IsSelected == true).ToString() + " " + elements;
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            CheckSelectionBorderStatus();

            CheckNumberOfElements();

            if (AudioLists.queue.Count(t => t.IsSelected == true) == 0)
            {
                foreach (var track in AudioLists.queue)
                {
                    track.OnPropertyChanged(nameof(track.IsAnySelected));
                }
            }
            else
            {
                if (AudioLists.queue.Count(t => t.IsSelected) > 1)
                {
                    brdTrackUp.Visibility = Visibility.Collapsed;
                    brdTrackDown.Visibility = Visibility.Collapsed;
                    brdShowAlbum.Visibility = Visibility.Collapsed;
                    brdShowArtist.Visibility = Visibility.Collapsed;
                    btnPlay.Visibility = Visibility.Collapsed;
                }
                else if (AudioLists.queue.Count(t => t.IsSelected) == 1)
                {
                    brdShowAlbum.Visibility = Visibility.Visible;
                    brdShowArtist.Visibility = Visibility.Visible;
                    btnPlay.Visibility = Visibility.Visible;

                    if (AudioLists.queue.First(t => t.IsSelected) == AudioLists.queue.First())
                    {
                        brdTrackUp.Visibility = Visibility.Collapsed;
                        brdTrackDown.Visibility = Visibility.Visible;
                    }
                    else if (AudioLists.queue.First(t => t.IsSelected) == AudioLists.queue.Last())
                    {
                        brdTrackUp.Visibility = Visibility.Visible;
                        brdTrackDown.Visibility = Visibility.Collapsed;
                    }
                    else
                    {
                        brdTrackUp.Visibility = Visibility.Visible;
                        brdTrackDown.Visibility = Visibility.Visible;
                    }
                }

                if (AudioLists.queue.Count(t => t.IsSelected == true) != AudioLists.queue.Count())
                {
                    checkBoxSelection.Unchecked -= checkBoxSelection_Unchecked;
                    checkBoxSelection.IsChecked = false;
                    checkBoxSelection.Unchecked += checkBoxSelection_Unchecked;
                }
            }
        }

        private void checkBoxSelection_Checked(object sender, RoutedEventArgs e)
        {
            foreach (var track in AudioLists.queue)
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
            foreach (var track in AudioLists.queue)
            {
                track.IsSelected = false;
            }

            CheckSelectionBorderStatus();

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
            ToggleVisibilityBorderSelection(false);
            //CheckListViewTracksMargin();

            if (isOneContextMenu)
            {
                if (AudioLists.queue.Count != 0)
                {
                    MainWindow.playerControl.PlayTrack(popupTrackOpened);
                }

                isOneContextMenu = false;
            }
            else
            {
                Track track = AudioLists.queue.First(t => t.IsSelected);

                if (AudioLists.queue.Count != 0)
                {
                    MainWindow.playerControl.PlayTrack(track);
                }
            }

            foreach (var track in AudioLists.queue.Where(t => t.IsSelected))
                track.IsSelected = false;
        }

        private void btnPlayNext_Click(object sender, RoutedEventArgs e)
        {
            Track trackForQueue = null;

            if (isOneContextMenu)
            {
                int index = 0;
                if (MainWindow.playerControl.audioControl.CurrentPlayingTrack != null)
                {
                    index = AudioLists.queue.IndexOf(MainWindow.playerControl.audioControl.CurrentPlayingTrack);
                }
                AudioLists.queue.Remove(popupTrackOpened);

                AudioLists.queue.Insert(index + 1, popupTrackOpened);

                isOneContextMenu = false;
            }
            else
            {
                int index = 0;

                if (MainWindow.playerControl.audioControl.CurrentPlayingTrack != null)
                {
                    index = AudioLists.queue.IndexOf(MainWindow.playerControl.audioControl.CurrentPlayingTrack);
                }

                List<Track> tracks = AudioLists.queue.Where(t => t.IsSelected).ToList();

                foreach (var track in tracks)
                {
                    AudioLists.queue.Remove(track);

                    AudioLists.queue.Insert(index + 1, track);

                    index++;
                }
            }

            //if (MainWindow.playerControl.audioControl.CurrentPlayingTrack == null)
            //    MainWindow.playerControl.PlayTrack(trackForQueue);

            //mainWindow.MessagePopup.Show("Треки добавлены в очередь воспроизведения");
        }

        private void brdSelect_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            AudioLists.queue.First(t => t.Id == popupTrackOpened.Id).IsSelected = true;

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
            else
            {
                using (var context = new MediaPlayerContext())
                {
                    int lastPosition = 0;

                    foreach (var track in AudioLists.queue.Where(t => t.IsSelected))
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
                foreach (var track in AudioLists.queue.Where(t => t.IsSelected))
                {
                    AudioLists.queue.Add(track);
                }
            }

            //mainWindow.MessagePopup.Show($"Треки добавлены в очередь воспроизведения");
        }

        private void brdAddToNewPlaylist_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (isOneContextMenu)
            {
                FrameClass.playlistFrame = mainWindow.mainFrame;
                FrameClass.playlistFrame.Navigate(new PlaylistPage(popupTrackOpened));

                mainWindow.CheckButtonState(mainWindow.btnPlaylist);
            }
            else
            {
                if (AudioLists.queue.Where(t => t.IsSelected).Count() == 1)
                {
                    FrameClass.playlistFrame = mainWindow.mainFrame;
                    FrameClass.playlistFrame.Navigate(new PlaylistPage(AudioLists.queue.First(t => t.IsSelected)));

                    mainWindow.CheckButtonState(mainWindow.btnPlaylist);
                }
                else
                {
                    FrameClass.playlistFrame = mainWindow.mainFrame;
                    FrameClass.playlistFrame.Navigate(new PlaylistPage(AudioLists.queue.Where(t => t.IsSelected).ToList()));

                    mainWindow.CheckButtonState(mainWindow.btnPlaylist);
                }
            }
        }

        private void brdDelete_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (isOneContextMenu)
            {
                AudioLists.queue.Remove(popupTrackOpened);

                lvTracks.Items.Refresh();

                isOneContextMenu = false;
            }
            else
            {
                ObservableCollection<Track> selectedTracks = new ObservableCollection<Track>(AudioLists.queue.Where(t => t.IsSelected));

                HideSelection();

                foreach (var track in selectedTracks)
                {
                    AudioLists.queue.Remove(track);
                    track.OnPropertyChanged(nameof(track.IsAnySelected));
                }

                checkBoxSelection.IsChecked = false;

                lvTracks.Items.Refresh();
            }
        }

        private void brdTrackUp_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (isOneContextMenu)
            {
                int id = AudioLists.queue.IndexOf(popupTrackOpened);

                AudioLists.queue[id] = AudioLists.queue[id - 1];
                AudioLists.queue[id - 1] = popupTrackOpened;

                lvTracks.ItemsSource = AudioLists.queue;

                lvTracks.Items.Refresh();

                isOneContextMenu = false;
            }
            else
            {
                int id = AudioLists.queue.IndexOf(AudioLists.queue.First(t => t.IsSelected));

                AudioLists.queue[id] = AudioLists.queue[id - 1];
                AudioLists.queue[id - 1] = popupTrackOpened;

                lvTracks.ItemsSource = AudioLists.queue;

                lvTracks.Items.Refresh();
            }
        }

        private void brdTrackDown_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (isOneContextMenu)
            {
                int id = AudioLists.queue.IndexOf(popupTrackOpened);

                AudioLists.queue[id] = AudioLists.queue[id + 1];
                AudioLists.queue[id + 1] = popupTrackOpened;

                lvTracks.ItemsSource = AudioLists.queue;

                lvTracks.Items.Refresh();

                isOneContextMenu = false;
            }
            else
            {
                int id = AudioLists.queue.IndexOf(AudioLists.queue.First(t => t.IsSelected));

                AudioLists.queue[id] = AudioLists.queue[id + 1];
                AudioLists.queue[id + 1] = popupTrackOpened;

                lvTracks.ItemsSource = AudioLists.queue;

                lvTracks.Items.Refresh();
            }
        }

        private void brdShowAlbum_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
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
                FrameClass.particularAlbumFrame.Navigate(new ParticularAlbumPage(AudioLists.albums.First(a => a.Name == AudioLists.queue.First(t => t.IsSelected).Album)));
            }
        }

        private void brdShowArtist_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) // Возможно сделаю (надеюсь)
        {

        }

        private async void brdParticularAddTo_MouseEnter(object sender, MouseEventArgs e)
        {
            await Task.Delay(500);

            Border button = sender as Border;
            subPopupContextMenuParticularTrackAddTo.IsOpen = false;
            subPopupContextMenuParticularTrackAddTo.PlacementTarget = button;
            subPopupContextMenuParticularTrackAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
            subPopupContextMenuParticularTrackAddTo.IsOpen = true;

            lbPlaylistsParticular.ItemsSource = AudioLists.playlists;
        }

        private void brdParticularAddTo_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Border button = sender as Border;
            subPopupContextMenuParticularTrackAddTo.IsOpen = false;
            subPopupContextMenuParticularTrackAddTo.PlacementTarget = button;
            subPopupContextMenuParticularTrackAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
            subPopupContextMenuParticularTrackAddTo.IsOpen = true;

            lbPlaylistsParticular.ItemsSource = AudioLists.playlists;
        }

        private void CheckSelectionBorderStatus()
        {
            if (AudioLists.queue.Any(t => t.IsAnySelected))
            {
                ToggleVisibilityBorderSelection(true);
                //CheckListViewTracksMargin();
            }
            else
            {
                ToggleVisibilityBorderSelection(false);
                //CheckListViewTracksMargin();
            }

            if (AudioLists.queue.Count(t => t.IsSelected == true) == AudioLists.queue.Count())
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
            if (!AudioLists.queue.First().IsAnySelected)
            {
                var lbitem = (FrameworkElement)e.OriginalSource;
                popupTrackOpened = (Track)lbitem.DataContext;

                if (popupTrackOpened == AudioLists.queue.First())
                {
                    brdParticularTrackUp.Visibility = Visibility.Collapsed;
                    brdParticularTrackDown.Visibility = Visibility.Visible;
                }
                else if (popupTrackOpened == AudioLists.queue.Last())
                {
                    brdParticularTrackUp.Visibility = Visibility.Visible;
                    brdParticularTrackDown.Visibility = Visibility.Collapsed;
                }
                else
                {
                    brdParticularTrackUp.Visibility = Visibility.Visible;
                    brdParticularTrackDown.Visibility = Visibility.Visible;
                }

                var mousePosition = e.GetPosition(this);
                popupContextMenuParticularTrack.PlacementTarget = this;
                popupContextMenuParticularTrack.Placement = System.Windows.Controls.Primitives.PlacementMode.Relative;
                popupContextMenuParticularTrack.HorizontalOffset = mousePosition.X - 5;
                popupContextMenuParticularTrack.VerticalOffset = mousePosition.Y - 5;
                popupContextMenuParticularTrack.IsOpen = true;

                isOneContextMenu = true;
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

        private void popupContextMenuMore_Closed(object sender, EventArgs e)
        {
            subPopupContextMenuAddTo.IsOpen = false;
        }

        private void popupContextMenuParticularTrack_Closed(object sender, EventArgs e)
        {
            subPopupContextMenuParticularTrackAddTo.IsOpen = false;
        }
    }
}
