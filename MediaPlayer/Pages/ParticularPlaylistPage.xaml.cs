using MediaPlayer.Classes;
using MediaPlayer.Containers;
using MediaPlayer.Model;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.Metrics;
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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MediaPlayer.Pages
{
    public partial class ParticularPlaylistPage : Page
    {
        MainWindow mainWindow = (MainWindow)Application.Current.MainWindow;

        List<TracksInPlaylist> tracksInPlaylist;
        Playlist? currentPlaylist;
        byte[] imageData;
        bool playFirst = false;
        bool isOneContextMenu = false;
        bool isPlaylistContextMenu = false;
        Track popupTrackOpened = null;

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
                tracksInPlaylist = context.TracksInPlaylists.Where(t => t.PlaylistId == currentPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist).ToList();

                if (tracksInPlaylist != null)
                    foreach (var track in tracksInPlaylist)
                    {
                        AudioLists.tracksInPlaylist.Add(AudioLists.tracks.Where(t => t.Id == track.TrackId).FirstOrDefault());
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

            brdControlSelected.Visibility = Visibility.Collapsed;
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
            if (AudioLists.tracksInPlaylist.Count(t => t.IsSelected) > 0)
            {
                foreach (var track in AudioLists.tracksInPlaylist)
                {
                    track.OnPropertyChanged(nameof(track.IsAnySelected));
                }

                ToggleVisibilityBorderSelection(true);
                //CheckListViewTracksMargin();

                if (AudioLists.tracksInPlaylist.Count(t => t.IsSelected) > 1)
                {
                    brdTrackUp.Visibility = Visibility.Collapsed;
                    brdTrackDown.Visibility = Visibility.Collapsed;
                    brdShowAlbum.Visibility = Visibility.Collapsed;
                    brdShowArtist.Visibility = Visibility.Collapsed;
                    btnPlay.Visibility = Visibility.Collapsed;
                }
                else if (AudioLists.tracksInPlaylist.Count(t => t.IsSelected) == 1)
                {
                    brdShowAlbum.Visibility = Visibility.Visible;
                    brdShowArtist.Visibility = Visibility.Visible;
                    btnPlay.Visibility = Visibility.Visible;

                    if (AudioLists.tracksInPlaylist.First(t => t.IsSelected) == AudioLists.tracksInPlaylist.First())
                    {
                        brdTrackUp.Visibility = Visibility.Collapsed;
                        brdTrackDown.Visibility = Visibility.Visible;
                    }
                    else if (AudioLists.tracksInPlaylist.First(t => t.IsSelected) == AudioLists.tracksInPlaylist.Last())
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

                if (AudioLists.tracksInPlaylist.Count(t => t.IsSelected == true) == AudioLists.tracksInPlaylist.Count())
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

            if (AudioLists.tracksInPlaylist.Count(t => t.IsSelected == true) == 1)
                elements = "элемент";
            else if (new[] { 2, 3, 4 }.Contains(AudioLists.tracksInPlaylist.Count(t => t.IsSelected == true)) || new[] { 2, 3, 4 }.Contains((int)AudioLists.tracksInPlaylist.Count(t => t.IsSelected == true).ToString().Last()))
                elements = "элемента";
            else
                elements = "элементов";

            tblNumberOFElements.Text = AudioLists.tracksInPlaylist.Count(t => t.IsSelected == true).ToString() + " " + elements;
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            CheckSelectionBorderStatus();

            CheckNumberOfElements();

            if (AudioLists.tracksInPlaylist.Count(t => t.IsSelected == true) == 0)
            {
                foreach (var track in AudioLists.tracksInPlaylist)
                {
                    track.OnPropertyChanged(nameof(track.IsAnySelected));
                }
            }
            else
            {
                if (AudioLists.tracksInPlaylist.Count(t => t.IsSelected) > 1)
                {
                    brdTrackUp.Visibility = Visibility.Collapsed;
                    brdTrackDown.Visibility = Visibility.Collapsed;
                    brdShowAlbum.Visibility = Visibility.Collapsed;
                    brdShowArtist.Visibility = Visibility.Collapsed;
                    btnPlay.Visibility = Visibility.Collapsed;
                }
                else if (AudioLists.tracksInPlaylist.Count(t => t.IsSelected) == 1)
                {
                    brdShowAlbum.Visibility = Visibility.Visible;
                    brdShowArtist.Visibility = Visibility.Visible;
                    btnPlay.Visibility = Visibility.Visible;

                    if (AudioLists.tracksInPlaylist.First(t => t.IsSelected) == AudioLists.tracksInPlaylist.First())
                    {
                        brdTrackUp.Visibility = Visibility.Collapsed;
                        brdTrackDown.Visibility = Visibility.Visible;
                    }
                    else if (AudioLists.tracksInPlaylist.First(t => t.IsSelected) == AudioLists.tracksInPlaylist.Last())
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

                if (AudioLists.tracksInPlaylist.Count(t => t.IsSelected == true) != AudioLists.tracksInPlaylist.Count())
                {
                    checkBoxSelection.Unchecked -= checkBoxSelection_Unchecked;
                    checkBoxSelection.IsChecked = false;
                    checkBoxSelection.Unchecked += checkBoxSelection_Unchecked;
                }
            }
        }

        private void checkBoxSelection_Checked(object sender, RoutedEventArgs e)
        {
            foreach (var track in AudioLists.tracksInPlaylist)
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
            foreach (var track in AudioLists.tracksInPlaylist)
            {
                track.IsSelected = false;
            }

            CheckSelectionBorderStatus();

            lvTracks.Items.Refresh();
        }

        private void btnContextMenu_Click(object sender, RoutedEventArgs e)
        {
            isPlaylistContextMenu = false;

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
                Track track = AudioLists.tracksInPlaylist.First(t => t.IsSelected);

                AudioLists.queue.Add(track);

                if (AudioLists.queue.Count != 0)
                {
                    MainWindow.playerControl.PlayTrack(AudioLists.queue.First());
                }
            }

            foreach (var track in AudioLists.tracksInPlaylist.Where(t => t.IsSelected))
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
                foreach (var track in AudioLists.tracksInPlaylist.Where(t => t.IsSelected))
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
            AudioLists.tracksInPlaylist.First(t => t.Id == popupTrackOpened.Id).IsSelected = true;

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
            else if (isPlaylistContextMenu)
            {
                using (var context = new MediaPlayerContext())
                {
                    int lastPosition = 0;

                    foreach (var track in AudioLists.tracksInPlaylist)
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

                    foreach (var track in AudioLists.tracksInPlaylist.Where(t => t.IsSelected))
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
                foreach (var track in AudioLists.tracksInPlaylist.Where(t => t.IsSelected))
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
            else if (isPlaylistContextMenu)
            {
                FrameClass.playlistFrame = mainWindow.mainFrame;
                FrameClass.playlistFrame.Navigate(new PlaylistPage(AudioLists.tracksInPlaylist.ToList()));

                mainWindow.CheckButtonState(mainWindow.btnPlaylist);
            }
            else
            {
                if (AudioLists.tracksInPlaylist.Where(t => t.IsSelected).Count() == 1)
                {
                    FrameClass.playlistFrame = mainWindow.mainFrame;
                    FrameClass.playlistFrame.Navigate(new PlaylistPage(AudioLists.tracksInPlaylist.First(t => t.IsSelected)));

                    mainWindow.CheckButtonState(mainWindow.btnPlaylist);
                }
                else
                {
                    FrameClass.playlistFrame = mainWindow.mainFrame;
                    FrameClass.playlistFrame.Navigate(new PlaylistPage(AudioLists.tracksInPlaylist.Where(t => t.IsSelected).ToList()));

                    mainWindow.CheckButtonState(mainWindow.btnPlaylist);
                }
            }
        }

        private void brdDelete_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (isOneContextMenu)
            {
                using (var context = new MediaPlayerContext())
                {
                    var trackForDelete = context.TracksInPlaylists.First(t => t.PlaylistId == currentPlaylist.Id && t.TrackId == popupTrackOpened.Id);
                    context.TracksInPlaylists.Remove(trackForDelete);

                    context.SaveChanges();

                    int position = 1;

                    if (context.TracksInPlaylists.Where(t => t.PlaylistId == currentPlaylist.Id).Count() != 0)
                        foreach(var track in context.TracksInPlaylists.Where(t => t.PlaylistId == currentPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist))
                        {
                            context.TracksInPlaylists.First(t => t.PlaylistId == currentPlaylist.Id && t.TrackId == track.TrackId).TrackPositionInPlaylist = position;
                            position++;
                        }

                    context.SaveChanges();
                }

                AudioLists.tracksInPlaylist.Remove(popupTrackOpened);

                lvTracks.Items.Refresh();

                isOneContextMenu = false;
            }
            else
            {
                ObservableCollection<Track> selectedTracks = new ObservableCollection<Track>(AudioLists.tracksInPlaylist.Where(t => t.IsSelected));

                HideSelection();

                using (var context = new MediaPlayerContext())
                {
                    foreach (var track in selectedTracks)
                    {
                        var trackForDelete = context.TracksInPlaylists.First(t => t.PlaylistId == currentPlaylist.Id && t.TrackId == track.Id);
                        context.TracksInPlaylists.Remove(trackForDelete);
                    }

                    context.SaveChanges();

                    int position = 1;

                    if (context.TracksInPlaylists.Where(t => t.PlaylistId == currentPlaylist.Id).Count() != 0)
                        foreach (var track in context.TracksInPlaylists.Where(t => t.PlaylistId == currentPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist))
                        {
                            context.TracksInPlaylists.First(t => t.PlaylistId == currentPlaylist.Id && t.TrackId == track.TrackId).TrackPositionInPlaylist = position;
                            position++;
                        }

                    context.SaveChanges();
                }

                foreach (var track in selectedTracks)
                {
                    AudioLists.tracksInPlaylist.Remove(track);
                    track.OnPropertyChanged(nameof(track.IsAnySelected));
                }

                checkBoxSelection.IsChecked = false;

                lvTracks.Items.Refresh();
            }

            tbTracksNumber.Text = currentPlaylist.GetNumberOfElements;
        }

        private void brdTrackUp_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (isOneContextMenu)
            {
                using(var context = new MediaPlayerContext())
                {
                    var upperTrack = context.TracksInPlaylists.First(t => t.TrackPositionInPlaylist == context.TracksInPlaylists.First(t => t.TrackId == popupTrackOpened.Id).TrackPositionInPlaylist - 1);
                    var currentTrack = context.TracksInPlaylists.First(t => t.TrackId == popupTrackOpened.Id);
                    int temp = upperTrack.TrackPositionInPlaylist;
                    context.TracksInPlaylists.First(t => t.TrackPositionInPlaylist == context.TracksInPlaylists.First(t => t.TrackId == popupTrackOpened.Id).TrackPositionInPlaylist - 1).TrackPositionInPlaylist = currentTrack.TrackPositionInPlaylist;
                    context.TracksInPlaylists.First(t => t.TrackId == popupTrackOpened.Id).TrackPositionInPlaylist = temp;

                    context.SaveChanges();

                    tracksInPlaylist = context.TracksInPlaylists.Where(t => t.PlaylistId == currentPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist).ToList();

                    AudioLists.tracksInPlaylist.Clear();

                    if (tracksInPlaylist != null)
                        foreach (var track in tracksInPlaylist)
                        {
                            AudioLists.tracksInPlaylist.Add(AudioLists.tracks.Where(t => t.Id == track.TrackId).FirstOrDefault());
                        }

                    lvTracks.ItemsSource = AudioLists.tracksInPlaylist;
                    
                    lvTracks.Items.Refresh();

                    isOneContextMenu = false;
                }
            }
            else
            {
                using (var context = new MediaPlayerContext())
                {
                    var selectedTrack = AudioLists.tracksInPlaylist.First(t => t.IsSelected);
                    var upperTrack = context.TracksInPlaylists.First(t => t.TrackPositionInPlaylist == context.TracksInPlaylists.First(t => t.TrackId == selectedTrack.Id).TrackPositionInPlaylist - 1);
                    var currentTrack = context.TracksInPlaylists.First(t => t.TrackId == selectedTrack.Id);
                    int temp = upperTrack.TrackPositionInPlaylist;
                    context.TracksInPlaylists.First(t => t.TrackPositionInPlaylist == context.TracksInPlaylists.First(t => t.TrackId == selectedTrack.Id).TrackPositionInPlaylist - 1).TrackPositionInPlaylist = currentTrack.TrackPositionInPlaylist;
                    context.TracksInPlaylists.First(t => t.TrackId == selectedTrack.Id).TrackPositionInPlaylist = temp;

                    context.SaveChanges();

                    tracksInPlaylist = context.TracksInPlaylists.Where(t => t.PlaylistId == currentPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist).ToList();

                    AudioLists.tracksInPlaylist.Clear();

                    if (tracksInPlaylist != null)
                        foreach (var track in tracksInPlaylist)
                        {
                            AudioLists.tracksInPlaylist.Add(AudioLists.tracks.Where(t => t.Id == track.TrackId).FirstOrDefault());
                        }

                    lvTracks.ItemsSource = AudioLists.tracksInPlaylist;

                    lvTracks.Items.Refresh();
                }
            }
        }

        private void brdTrackDown_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (isOneContextMenu)
            {
                using (var context = new MediaPlayerContext())
                {
                    var lowerTrack = context.TracksInPlaylists.First(t => t.TrackPositionInPlaylist == context.TracksInPlaylists.First(t => t.TrackId == popupTrackOpened.Id).TrackPositionInPlaylist + 1);
                    var currentTrack = context.TracksInPlaylists.First(t => t.TrackId == popupTrackOpened.Id);
                    int temp = lowerTrack.TrackPositionInPlaylist;
                    context.TracksInPlaylists.First(t => t.TrackPositionInPlaylist == context.TracksInPlaylists.First(t => t.TrackId == popupTrackOpened.Id).TrackPositionInPlaylist + 1).TrackPositionInPlaylist = currentTrack.TrackPositionInPlaylist;
                    context.TracksInPlaylists.First(t => t.TrackId == popupTrackOpened.Id).TrackPositionInPlaylist = temp;

                    context.SaveChanges();

                    tracksInPlaylist = context.TracksInPlaylists.Where(t => t.PlaylistId == currentPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist).ToList();

                    AudioLists.tracksInPlaylist.Clear();

                    if (tracksInPlaylist != null)
                        foreach (var track in tracksInPlaylist)
                        {
                            AudioLists.tracksInPlaylist.Add(AudioLists.tracks.Where(t => t.Id == track.TrackId).FirstOrDefault());
                        }

                    lvTracks.ItemsSource = AudioLists.tracksInPlaylist;

                    lvTracks.Items.Refresh();

                    isOneContextMenu = false;
                }
            }
            else
            {
                using (var context = new MediaPlayerContext())
                {
                    var selectedTrack = AudioLists.tracksInPlaylist.First(t => t.IsSelected);
                    var lowerTrack = context.TracksInPlaylists.First(t => t.TrackPositionInPlaylist == context.TracksInPlaylists.First(t => t.TrackId == selectedTrack.Id).TrackPositionInPlaylist + 1);
                    var currentTrack = context.TracksInPlaylists.First(t => t.TrackId == selectedTrack.Id);
                    int temp = lowerTrack.TrackPositionInPlaylist;
                    context.TracksInPlaylists.First(t => t.TrackPositionInPlaylist == context.TracksInPlaylists.First(t => t.TrackId == selectedTrack.Id).TrackPositionInPlaylist + 1).TrackPositionInPlaylist = currentTrack.TrackPositionInPlaylist;
                    context.TracksInPlaylists.First(t => t.TrackId == selectedTrack.Id).TrackPositionInPlaylist = temp;

                    context.SaveChanges();

                    tracksInPlaylist = context.TracksInPlaylists.Where(t => t.PlaylistId == currentPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist).ToList();

                    AudioLists.tracksInPlaylist.Clear();

                    if (tracksInPlaylist != null)
                        foreach (var track in tracksInPlaylist)
                        {
                            AudioLists.tracksInPlaylist.Add(AudioLists.tracks.Where(t => t.Id == track.TrackId).FirstOrDefault());
                        }

                    lvTracks.ItemsSource = AudioLists.tracksInPlaylist;

                    lvTracks.Items.Refresh();
                }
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
                FrameClass.particularAlbumFrame.Navigate(new ParticularAlbumPage(AudioLists.albums.First(a => a.Name == AudioLists.tracksInPlaylist.First(t => t.IsSelected).Album)));
            }
        }

        private void brdShowArtist_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) // Возможно сделаю (надеюсь)
        {

        }

        private async void brdParticularAddTo_MouseEnter(object sender, MouseEventArgs e)
        {
            await Task.Delay(500);

            if (!isPlaylistContextMenu)
            {
                Border button = sender as Border;
                subPopupContextMenuParticularTrackAddTo.IsOpen = false;
                subPopupContextMenuParticularTrackAddTo.PlacementTarget = button;
                subPopupContextMenuParticularTrackAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
                subPopupContextMenuParticularTrackAddTo.IsOpen = true;

                lbPlaylistsParticular.ItemsSource = AudioLists.playlists;
            }
            else
            {
                Border button = sender as Border;
                subPopupContextMenuParticularPlaylistAddTo.PlacementTarget = button;
                subPopupContextMenuParticularPlaylistAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
                subPopupContextMenuParticularPlaylistAddTo.IsOpen = true;

                lbPlaylistsParticularMore.ItemsSource = AudioLists.playlists;
            }
        }

        private void brdParticularAddTo_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!isPlaylistContextMenu)
            {
                Border button = sender as Border;
                subPopupContextMenuParticularTrackAddTo.IsOpen = false;
                subPopupContextMenuParticularTrackAddTo.PlacementTarget = button;
                subPopupContextMenuParticularTrackAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
                subPopupContextMenuParticularTrackAddTo.IsOpen = true;

                lbPlaylistsParticular.ItemsSource = AudioLists.playlists;
            }
            else
            {
                Border button = sender as Border;
                subPopupContextMenuParticularPlaylistAddTo.PlacementTarget = button;
                subPopupContextMenuParticularPlaylistAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
                subPopupContextMenuParticularPlaylistAddTo.IsOpen = true;

                lbPlaylistsParticularMore.ItemsSource = AudioLists.playlists;
            }
        }

        private void CheckSelectionBorderStatus()
        {
            if (AudioLists.tracksInPlaylist.Any(t => t.IsAnySelected))
            {
                ToggleVisibilityBorderSelection(true);
                //CheckListViewTracksMargin();
            }
            else
            {
                ToggleVisibilityBorderSelection(false);
                //CheckListViewTracksMargin();
            }

            if (AudioLists.tracksInPlaylist.Count(t => t.IsSelected == true) == AudioLists.tracksInPlaylist.Count())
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
            if (!AudioLists.tracksInPlaylist.First().IsAnySelected)
            {
                var lbitem = (FrameworkElement)e.OriginalSource;
                popupTrackOpened = (Track)lbitem.DataContext;

                if (popupTrackOpened == AudioLists.tracksInPlaylist.First())
                {
                    brdParticularTrackUp.Visibility = Visibility.Collapsed;
                    brdParticularTrackDown.Visibility = Visibility.Visible;
                }
                else if (popupTrackOpened == AudioLists.tracksInPlaylist.Last())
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

        private void btnPlayAll_Click(object sender, RoutedEventArgs e)
        {
            if (AudioLists.tracksInPlaylist?.Count != 0 && AudioLists.tracksInPlaylist != null)
            {
                AudioLists.queue = AudioLists.tracksInPlaylist;
                MainWindow.playerControl.PlayTrack(AudioLists.queue.First());
            }
        }

        private void btnPlayRandomly_Click(object sender, RoutedEventArgs e)
        {
            if (AudioLists.tracksInPlaylist?.Count != 0 && AudioLists.tracksInPlaylist != null)
            {
                ObservableCollection<Track> randomTracksInPlaylist = new ObservableCollection<Track>(AudioLists.tracksInPlaylist);

                AudioLists.queue = new ObservableCollection<Track>(ShuffleTracks(randomTracksInPlaylist));

                MainWindow.playerControl.PlayTrack(AudioLists.queue.First());
            }
        }

        private void btnAdditional_Click(object sender, RoutedEventArgs e)
        {
            lbPlaylistsParticularMore.ItemsSource = AudioLists.playlists;

            isPlaylistContextMenu = true;

            Button button = sender as Button;
            popupContextMenuParticularPlaylist.PlacementTarget = button;
            popupContextMenuParticularPlaylist.Placement = System.Windows.Controls.Primitives.PlacementMode.Center;
            popupContextMenuParticularPlaylist.VerticalOffset = (popupContextMenuParticularPlaylist.ActualHeight * 2 + button.ActualHeight * 2);
            popupContextMenuParticularPlaylist.IsOpen = true;
        }

        private byte[] BitmapToByteArray(BitmapSource bitmapImage)
        {
            byte[] data;

            try
            {
                PngBitmapEncoder encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(bitmapImage));
                using (MemoryStream ms = new MemoryStream())
                {
                    encoder.Save(ms);
                    data = ms.ToArray();
                }

                return data;
            }
            catch (Exception)
            {
                return new byte[0];
            }
        }

        private void brdRename_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            brdAddNewPlaylist.Visibility = Visibility.Visible;

            tblBtnCreate.Text = "Обновить";

            imgPlaylistCoverRename.Source = currentPlaylist.PlaylistImage;

            tbPlaylistNameRename.Text = currentPlaylist.Name;

            tbPlaylistNameRename.Focus();

            tbPlaylistNameRename.SelectionStart = 0;
            tbPlaylistNameRename.SelectionLength = tbPlaylistName.Text.Length;
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (tbPlaylistNameRename.Text != "")
            {
                if (!(AudioLists.playlists.Any(p => p.Name == tbPlaylistNameRename.Text)))
                {
                    using (var context = new MediaPlayerContext())
                    {
                        imageData = BitmapToByteArray(imgPlaylistCoverRename.Source as BitmapSource);

                        currentPlaylist.Name = tbPlaylistNameRename.Text;
                        currentPlaylist.PlaylistImageData = imageData;

                        context.Playlists.First(p => p.Id == currentPlaylist.Id).Name = tbPlaylistNameRename.Text;
                        context.Playlists.First(p => p.Id == currentPlaylist.Id).PlaylistImageData = imageData;

                        context.SaveChanges();

                        tbPlaylistName.Text = currentPlaylist.Name;
                        imgPlaylistCover.Source = currentPlaylist.PlaylistImage;
                    }

                    mainWindow.MessagePopup.Show("Плейлист успешно обновлен");

                    brdAddNewPlaylist.Visibility = Visibility.Collapsed;
                }
                else
                {
                    mainWindow.MessagePopup.Show("Плейлист с таким именем уже существует");
                }
            }
            else
            {
                mainWindow.MessagePopup.Show("Введите название плейлиста");
            }
        }

        private void imgPlaylistCoverRename_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Выбор обложки";
            openFileDialog.Filter = "Аудиофайлы (*.mp3;*.m4a;*.wav)|*.mp3;*.m4a;*.wav|Изображения (*.png;.*jpg;.*jpeg)|*.png;.*jpg;.*jpeg";
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    var audioFile = TagLib.File.Create(openFileDialog.FileName);
                    if (audioFile.Tag.Pictures.Length > 0)
                    {
                        var picture = audioFile.Tag.Pictures[0];

                        imageData = picture.Data.Data;

                        MemoryStream mStream = new MemoryStream();
                        mStream.Write(imageData, 0, Convert.ToInt32(imageData.Length));
                        mStream.Position = 0; // Сброс позиции потока

                        BitmapImage bm = new BitmapImage();
                        bm.BeginInit();
                        bm.StreamSource = mStream;
                        bm.CacheOption = BitmapCacheOption.OnLoad; // Опция, чтобы загрузить изображение в память
                        bm.EndInit();
                        bm.Freeze(); // Делает объект потокобезопасным
                        mStream.Dispose(); // Теперь безопасно уничтожить

                        imgPlaylistCoverRename.Source = bm;
                    }
                }
                catch (Exception)
                {
                    ((MainWindow)Application.Current.MainWindow).MessagePopup.Show("Не удалось открыть файл");
                }
            }
        }

        private void imgPlaylistCoverRename_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (sender is Image image && image.Clip is RectangleGeometry geometry)
            {
                geometry.Rect = new Rect(0, 0, image.ActualWidth, image.ActualHeight);
            }
        }

        private void brdDeletePlaylist_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            AudioLists.playlists.Remove(currentPlaylist);

            using (var context = new MediaPlayerContext())
            {
                if (context.TracksInPlaylists.Where(p => p.PlaylistId == currentPlaylist.Id) != null)
                    context.TracksInPlaylists.RemoveRange(context.TracksInPlaylists.Where(p => p.PlaylistId == currentPlaylist.Id));

                context.SaveChanges();

                context.Playlists.Remove(currentPlaylist);

                context.SaveChanges();
            }

            FrameClass.playlistFrame = mainWindow.mainFrame;
            FrameClass.playlistFrame.Navigate(new PlaylistPage());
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

        private void popupContextMenuParticularPlaylist_Closed(object sender, EventArgs e)
        {
            subPopupContextMenuParticularPlaylistAddTo.IsOpen = false;

            isPlaylistContextMenu = false;
        }

        private void Page_KeyDown(object sender, KeyEventArgs e)
        {
            if (brdAddNewPlaylist.Visibility == Visibility.Visible && e.Key == Key.Escape)
            {
                brdAddNewPlaylist.Visibility = Visibility.Collapsed;
            }
        }
    }
}
