using MediaPlayer.Classes;
using MediaPlayer.Containers;
using MediaPlayer.Controls;
using MediaPlayer.Model;
using MediaPlayer.Pages;
using MediaPlayer.UserControls;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.Metrics;
using System.IO;
using System.Linq;
using System.Printing;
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
using TagLib.Ape;
using TagLib.Mpeg;

namespace MediaPlayer
{
    public partial class PlaylistPage : Page
    {
        byte[] imageData;
        bool isDefaultImage = true;
        bool isEdit = false;
        bool isOneContextMenu = false;

        Playlist? popupPlaylistOpened = null;

        MainWindow mainWindow = (MainWindow)Application.Current.MainWindow;

        Track? trackForPlaylist = null;

        List<Track>? tracksForPlaylist = null;

        Album? albumForPlaylist = null;

        List<Album>? albumsForPlaylist = null;

        Playlist? playlistForPlaylist = null;

        List<Playlist>? playlistsForPlaylist = null;

        public PlaylistPage()
        {
            InitializeComponent();
        }

        public PlaylistPage(Track trackForPlaylist)
        {
            InitializeComponent();

            this.trackForPlaylist = trackForPlaylist;
        }

        public PlaylistPage(List<Track> tracksForPlaylist)
        {
            InitializeComponent();

            this.tracksForPlaylist = tracksForPlaylist;
        }

        public PlaylistPage(Album albumForPlaylist)
        {
            InitializeComponent();

            this.albumForPlaylist = albumForPlaylist;
        }

        public PlaylistPage(List<Album> albumsForPlaylist)
        {
            InitializeComponent();

            this.albumsForPlaylist = albumsForPlaylist;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //using (var context = new MediaPlayerContext())
            //{
            //    AudioLists.playlists = new ObservableCollection<Playlist>(context.Playlists.ToList());
            //}

            brdControlSelected.Visibility = Visibility.Collapsed;

            lvPlaylists.ItemsSource = AudioLists.playlists;

            if (AudioLists.playlists.Any(p => p.IsSelected))
                foreach (var playlist in AudioLists.playlists.Where(p => p.IsSelected))
                {
                    playlist.IsSelected = false;
                }

            if (trackForPlaylist != null || tracksForPlaylist != null || albumForPlaylist != null || albumsForPlaylist != null)
            {
                brdAddNewPlaylist.Visibility = Visibility.Visible;
            }
        }

        private void AddElementsToNewPlaylist()
        {
            if (tbPlaylistName.Text != "")
            {
                if (!(AudioLists.playlists.Any(p => p.Name == tbPlaylistName.Text)))
                {
                    if (isDefaultImage)
                    {
                        imageData = BitmapToByteArray(imgPlaylistCover.Source as BitmapSource);
                    }

                    using (var context = new MediaPlayerContext())
                    {
                        context.Playlists.Add(new Playlist(tbPlaylistName.Text, imageData));

                        context.SaveChanges();

                        AudioLists.playlists.Add(context.Playlists.OrderBy(p => p.Id).Last());

                        if (trackForPlaylist != null)
                        {
                            AddTrack(context);
                        }
                        else if (tracksForPlaylist != null)
                        {
                            AddTracks(context);
                        }
                        else if (albumForPlaylist != null)
                        {
                            AddAlbum(context);
                        }
                        else if (albumsForPlaylist != null)
                        {
                            AddAlbums(context);
                        }
                        else if (playlistForPlaylist != null)
                        {
                            AddPlaylist(context);
                        }
                        else if (playlistsForPlaylist != null)
                        {
                            AddPlaylists(context);
                        }

                        context.SaveChanges();
                    }

                    lvPlaylists.ItemsSource = AudioLists.playlists;

                    mainWindow.MessagePopup.Show("Плейлист успешно добавлен");
                }
                else
                {
                    mainWindow.MessagePopup.Show("Плейлист с таким именем уже существует");
                }
            }

            brdAddNewPlaylist.Visibility = Visibility.Collapsed;
        }

        private void AddTrack(MediaPlayerContext context)
        {
            context.TracksInPlaylists.Add(new TracksInPlaylist(context.Playlists.OrderBy(p => p.Id).Last().Id, trackForPlaylist.Id, 1));

            trackForPlaylist = null;
        }

        private void AddTracks(MediaPlayerContext context)
        {
            int counter = 1;

            foreach (var track in tracksForPlaylist)
            {
                context.TracksInPlaylists.Add(new TracksInPlaylist(context.Playlists.OrderBy(p => p.Id).Last().Id, track.Id, counter));

                counter++;
            }

            tracksForPlaylist = null;
        }

        private void AddAlbum(MediaPlayerContext context)
        {
            int counter = 1;

            if (AudioLists.tracks.Any(t => t.Album == albumForPlaylist.Name))
                foreach (var track in AudioLists.tracks.Where(t => t.Album == albumForPlaylist.Name))
                {
                    context.TracksInPlaylists.Add(new TracksInPlaylist(context.Playlists.OrderBy(p => p.Id).Last().Id, track.Id, counter));

                    counter++;
                }

            albumForPlaylist = null;
        }

        private void AddAlbums(MediaPlayerContext context)
        {
            int counter = 1;

            foreach (var album in albumsForPlaylist)
            {
                if (AudioLists.tracks.Any(t => t.Album == album.Name))
                    foreach (var track in AudioLists.tracks.Where(t => t.Album == album.Name))
                    {
                        context.TracksInPlaylists.Add(new TracksInPlaylist(context.Playlists.OrderBy(p => p.Id).Last().Id, track.Id, counter));

                        counter++;
                    }
            }

            albumsForPlaylist = null;
        }

        private void AddPlaylist(MediaPlayerContext context)
        {
            int counter = 1;

            if (context.TracksInPlaylists.Any(t => t.PlaylistId == playlistForPlaylist.Id))
                foreach (var track in context.TracksInPlaylists.Where(t => t.PlaylistId == playlistForPlaylist.Id))
                {
                    context.TracksInPlaylists.Add(new TracksInPlaylist(context.Playlists.OrderBy(p => p.Id).Last().Id, track.TrackId, counter));

                    counter++;
                }

            playlistForPlaylist = null;
        }

        private void AddPlaylists(MediaPlayerContext context)
        {
            int counter = 1;

            foreach (var playlist in playlistsForPlaylist)
            {
                if (context.TracksInPlaylists.Any(t => t.PlaylistId == playlist.Id))
                    foreach (var track in context.TracksInPlaylists.Where(t => t.PlaylistId == playlist.Id))
                    {
                        context.TracksInPlaylists.Add(new TracksInPlaylist(context.Playlists.OrderBy(p => p.Id).Last().Id, track.TrackId, counter));

                        counter++;
                    }
            }

            playlistsForPlaylist = null;
        }

        private void btnCreatePlaylist_Click(object sender, RoutedEventArgs e)
        {
            brdAddNewPlaylist.Visibility = Visibility.Visible;

            if (!isEdit)
                tblBtnCreate.Text = "Создать";

            BitmapImage bm = new BitmapImage();
            bm.BeginInit();
            bm.UriSource = new Uri("pack://application:,,,/Images/blank_cover.png");
            bm.EndInit();

            imgPlaylistCover.Source = bm;

            isDefaultImage = true;

            tbPlaylistName.Text = "Новый плейлист";

            tbPlaylistName.Focus();

            tbPlaylistName.SelectionStart = 0;
            tbPlaylistName.SelectionLength = tbPlaylistName.Text.Length;
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (trackForPlaylist != null || tracksForPlaylist != null || albumForPlaylist != null || albumsForPlaylist != null || 
                playlistForPlaylist != null || playlistsForPlaylist != null)
            {
                AddElementsToNewPlaylist();
            }
            else
            {
                if (tbPlaylistName.Text != "")
                {
                    if (!(AudioLists.playlists.Any(p => p.Name == tbPlaylistName.Text)))
                    {
                        if (isEdit)
                        {
                            if (isOneContextMenu)
                            {
                                using (var context = new MediaPlayerContext())
                                {
                                    imageData = BitmapToByteArray(imgPlaylistCover.Source as BitmapSource);

                                    int id = popupPlaylistOpened.Id;

                                    AudioLists.playlists.First(p => p.Id == popupPlaylistOpened.Id).Name = tbPlaylistName.Text;
                                    AudioLists.playlists.First(p => p.Id == popupPlaylistOpened.Id).PlaylistImageData = imageData;

                                    context.Playlists.First(p => p.Id == id).Name = tbPlaylistName.Text;
                                    context.Playlists.First(p => p.Id == id).PlaylistImageData = imageData;

                                    context.SaveChanges();
                                }

                                isEdit = false;

                                mainWindow.MessagePopup.Show("Плейлист успешно обновлен");
                            }
                            else
                            {
                                using (var context = new MediaPlayerContext())
                                {
                                    imageData = BitmapToByteArray(imgPlaylistCover.Source as BitmapSource);

                                    int id = AudioLists.playlists.First(p => p.IsSelected).Id;

                                    AudioLists.playlists.First(p => p.IsSelected).Name = tbPlaylistName.Text;
                                    AudioLists.playlists.First(p => p.IsSelected).PlaylistImageData = imageData;

                                    context.Playlists.First(p => p.Id == id).Name = tbPlaylistName.Text;
                                    context.Playlists.First(p => p.Id == id).PlaylistImageData = imageData;

                                    context.SaveChanges();
                                }

                                isEdit = false;

                                AudioLists.playlists.First(p => p.IsSelected).IsSelected = false;

                                mainWindow.MessagePopup.Show("Плейлист успешно обновлен");
                            }
                        }
                        else
                        {
                            if (isDefaultImage)
                            {
                                imageData = BitmapToByteArray(imgPlaylistCover.Source as BitmapSource);
                            }

                            using (var context = new MediaPlayerContext())
                            {
                                context.Playlists.Add(new Playlist(tbPlaylistName.Text, imageData));

                                context.SaveChanges();

                                AudioLists.playlists.Add(context.Playlists.OrderBy(p => p.Id).Last());
                            }

                            mainWindow.MessagePopup.Show("Плейлист успешно добавлен");
                        }

                        lvPlaylists.ItemsSource = AudioLists.playlists;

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

            lvPlaylists.Items.Refresh();
        }

        private void imgPlaylistCover_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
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

                        imgPlaylistCover.Source = bm;
                        isDefaultImage = !isDefaultImage;
                    }
                }
                catch(Exception)
                {
                    ((MainWindow)Application.Current.MainWindow).MessagePopup.Show("Не удалось открыть файл");
                }
            }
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
            catch(Exception)
            {
                return new byte[0];
            }
        }

        private void Page_KeyDown(object sender, KeyEventArgs e)
        {
            if (brdAddNewPlaylist.Visibility == Visibility.Visible && e.Key == Key.Escape)
            {
                brdAddNewPlaylist.Visibility = Visibility.Collapsed;

                trackForPlaylist = null;
                tracksForPlaylist = null;
                albumForPlaylist = null;
                albumsForPlaylist = null;
                playlistForPlaylist = null;
                playlistsForPlaylist = null;
            }
        }

        private void Image_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var item = sender as Image;
            var lbitem = (FrameworkElement)e.OriginalSource;
            Playlist playlist = (Playlist)lbitem.DataContext;
            FrameClass.particularPlaylistFrame = ((MainWindow)Application.Current.MainWindow).mainFrame;
            FrameClass.particularPlaylistFrame.Navigate(new ParticularPlaylistPage(playlist));
        }

        private void imgPlaylistCover_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (sender is Image image && image.Clip is RectangleGeometry geometry)
            {
                geometry.Rect = new Rect(0, 0, image.ActualWidth, image.ActualHeight);
            }
        }

        private void ToggleVisibilityBorderSelection(bool isEnabled)
        {
            if (isEnabled)
            {
                brdControlSelected.Visibility = Visibility.Visible;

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
                };

                brdSelection.BeginAnimation(OpacityProperty, opacityAnim);
                brdSelection.RenderTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
                brdSelection.RenderTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
            }
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            isOneContextMenu = false;
            popupPlaylistOpened = null;

            if (AudioLists.playlists.Count(p => p.IsSelected) > 0)
            {

                foreach (var playlist in AudioLists.playlists)
                {
                    playlist.OnPropertyChanged(nameof(playlist.IsAnySelected));
                }

                ToggleVisibilityBorderSelection(true);

                if (AudioLists.playlists.Count(p => p.IsSelected) > 1)
                {
                    brdRename.Visibility = Visibility.Collapsed;
                    btnPlay.Visibility = Visibility.Collapsed;
                }
                else if (AudioLists.playlists.Count(p => p.IsSelected) == 1)
                {
                    brdRename.Visibility = Visibility.Visible;
                    btnPlay.Visibility = Visibility.Visible;
                }

                string elements = "";
                if (AudioLists.playlists.Count(p => p.IsSelected == true) == 1)
                    elements = "элемент";
                else if (new[] { 2, 3, 4 }.Contains(AudioLists.playlists.Count(p => p.IsSelected == true)) || new[] { 2, 3, 4 }.Contains((int)AudioLists.playlists.Count(p => p.IsSelected == true).ToString().Last()))
                    elements = "элемента";
                else
                    elements = "элементов";

                tblNumberOFElements.Text = AudioLists.playlists.Count(p => p.IsSelected == true).ToString() + " " + elements;

                if (AudioLists.playlists.Count(p => p.IsSelected == true) == AudioLists.playlists.Count())
                {
                    checkBoxSelection.IsChecked = true;
                }
            }
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            if (AudioLists.playlists.Count(p => p.IsSelected == true) == 0)
            {
                ToggleVisibilityBorderSelection(false);

                foreach (var playlist in AudioLists.playlists)
                {
                    playlist.OnPropertyChanged(nameof(playlist.IsAnySelected));
                }

                checkBoxSelection.IsChecked = false;
            }
            else
            {
                string elements = "";
                if (AudioLists.playlists.Count(p => p.IsSelected == true) == 1)
                    elements = "элемент";
                else if (new[] { 2, 3, 4 }.Contains(AudioLists.playlists.Count(p => p.IsSelected == true)) || new[] { 2, 3, 4 }.Contains((int)AudioLists.playlists.Count(p => p.IsSelected == true).ToString().Last()))
                    elements = "элемента";
                else
                    elements = "элементов";

                tblNumberOFElements.Text = AudioLists.playlists.Count(p => p.IsSelected == true).ToString() + " " + elements;

                if (AudioLists.playlists.Count(p => p.IsSelected == true) != AudioLists.playlists.Count())
                {
                    checkBoxSelection.Unchecked -= checkBoxSelection_Unchecked;
                    checkBoxSelection.IsChecked = false;
                    checkBoxSelection.Unchecked += checkBoxSelection_Unchecked;
                }

                if (AudioLists.playlists.Count(p => p.IsSelected) > 1)
                {
                    brdRename.Visibility = Visibility.Collapsed;
                    btnPlay.Visibility = Visibility.Collapsed;
                }
                else if (AudioLists.playlists.Count(p => p.IsSelected) == 1)
                {
                    brdRename.Visibility = Visibility.Visible;
                    btnPlay.Visibility = Visibility.Visible;
                }
            }
        }

        private void checkBoxSelection_Checked(object sender, RoutedEventArgs e)
        {
            foreach (var playlist in AudioLists.playlists)
            {
                playlist.IsSelected = true;
            }

            string elements = "";
            if (AudioLists.playlists.Count(p => p.IsSelected == true) == 1)
                elements = "элемент";
            else if (new[] { 2, 3, 4 }.Contains(AudioLists.playlists.Count(p => p.IsSelected == true)) || new[] { 2, 3, 4 }.Contains((int)AudioLists.playlists.Count(p => p.IsSelected == true).ToString().Last()))
                elements = "элемента";
            else
                elements = "элементов";

            tblNumberOFElements.Text = AudioLists.playlists.Count(p => p.IsSelected == true).ToString() + " " + elements;

            lvPlaylists.Items.Refresh();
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
            foreach (var playlist in AudioLists.playlists)
            {
                playlist.IsSelected = false;
            }

            ToggleVisibilityBorderSelection(false);

            checkBoxSelection.IsChecked = false;

            lvPlaylists.Items.Refresh();
        }

        private void btnContextMenu_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            popupContextMenuMore.PlacementTarget = button;
            popupContextMenuMore.Placement = System.Windows.Controls.Primitives.PlacementMode.Center;
            popupContextMenuMore.VerticalOffset = (popupContextMenuMore.ActualHeight * 2 + button.ActualHeight * 2);
            popupContextMenuMore.IsOpen = true;
        }

        private void btnPlay_Click(object sender, RoutedEventArgs e)
        {
            ToggleVisibilityBorderSelection(false);

            AudioLists.tracksInPlaylist.Clear();

            if (isOneContextMenu)
            {
                using (var context = new MediaPlayerContext())
                {
                    if (context.TracksInPlaylists.Any(t => t.PlaylistId == popupPlaylistOpened.Id))
                        foreach (var track in context.TracksInPlaylists.Where(t => t.PlaylistId == popupPlaylistOpened.Id).OrderBy(t => t.TrackPositionInPlaylist))
                        {
                            AudioLists.tracksInPlaylist.Add(context.Tracks.FirstOrDefault(t => t.Id == track.TrackId));
                        }
                }

                AudioLists.queue = AudioLists.tracksInPlaylist;

                if (AudioLists.queue.Count != 0)
                {
                    MainWindow.playerControl.PlayTrack(AudioLists.queue.First());
                }

                isOneContextMenu = false;
            }
            else
            {
                Playlist playlist = AudioLists.playlists.First(p => p.IsSelected);

                using (var context = new MediaPlayerContext())
                {
                    if (context.TracksInPlaylists.Any(t => t.PlaylistId == playlist.Id))
                        foreach (var track in context.TracksInPlaylists.Where(t => t.PlaylistId == playlist.Id).OrderBy(t => t.TrackPositionInPlaylist))
                        {
                            AudioLists.tracksInPlaylist.Add(context.Tracks.FirstOrDefault(t => t.Id == track.TrackId));
                        }
                }

                AudioLists.queue = AudioLists.tracksInPlaylist;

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
                    if (context.TracksInPlaylists.Any(t => t.PlaylistId == popupPlaylistOpened.Id))
                        foreach (var track in context.TracksInPlaylists.Where(t => t.PlaylistId == popupPlaylistOpened.Id).OrderBy(t => t.TrackPositionInPlaylist))
                        {
                            AudioLists.queue.Add(context.Tracks.FirstOrDefault(t => t.Id == track.TrackId));

                            if (trackForQueue == null)
                                trackForQueue = context.Tracks.FirstOrDefault(t => t.Id == track.TrackId);
                        }
                }

                isOneContextMenu = false;
            }
            else
            {
                using (var context = new MediaPlayerContext())
                {
                    foreach (var playlist in AudioLists.playlists.Where(p => p.IsSelected))
                    {
                        if (context.TracksInPlaylists.Any(t => t.PlaylistId == playlist.Id))
                            foreach (var track in context.TracksInPlaylists.Where(t => t.PlaylistId == playlist.Id).OrderBy(t => t.TrackPositionInPlaylist))
                            {
                                AudioLists.queue.Add(context.Tracks.FirstOrDefault(t => t.Id == track.TrackId));

                                if (trackForQueue == null)
                                    trackForQueue = context.Tracks.FirstOrDefault(t => t.Id == track.TrackId);
                            }
                    }
                }
            }

            if (MainWindow.playerControl.audioControl.CurrentPlayingTrack == null)
                MainWindow.playerControl.PlayTrack(trackForQueue);

            mainWindow.MessagePopup.Show("Треки добавлены в очередь воспроизведения");
        }

        private async void btnAddTo_MouseEnter(object sender, MouseEventArgs e)
        {
            await Task.Delay(500);

            Border button = sender as Border;
            subPopupContextMenuAddTo.PlacementTarget = button;
            subPopupContextMenuAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
            subPopupContextMenuAddTo.IsOpen = true;

            lbPlaylists.ItemsSource = AudioLists.playlists.Where(p => !p.IsSelected);
        }

        private void btnAddTo_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Border button = sender as Border;
            subPopupContextMenuAddTo.PlacementTarget = button;
            subPopupContextMenuAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
            subPopupContextMenuAddTo.IsOpen = true;

            lbPlaylists.ItemsSource = AudioLists.playlists.Where(p => !p.IsSelected);
        }

        private void brdRename_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Playlist playlist = null;
            if (isOneContextMenu)
                playlist = popupPlaylistOpened;
            else
                playlist = AudioLists.playlists.First(p => p.IsSelected);

            brdAddNewPlaylist.Visibility = Visibility.Visible;

            tblBtnCreate.Text = "Обновить";

            imgPlaylistCover.Source = playlist.PlaylistImage;

            tbPlaylistName.Text = playlist.Name;
            
            tbPlaylistName.Focus();

            tbPlaylistName.SelectionStart = 0;
            tbPlaylistName.SelectionLength = tbPlaylistName.Text.Length;

            isEdit = true;

            if (isOneContextMenu)
                popupContextMenuParticularPlaylist.IsOpen = false;
            else
                popupContextMenuMore.IsOpen = false;
        }

        private void brdDelete_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            int counter = 0;
            if (isOneContextMenu)
            {
                AudioLists.playlists.Remove(popupPlaylistOpened);

                using (var context = new MediaPlayerContext())
                {
                    if (context.TracksInPlaylists.Where(p => p.PlaylistId == popupPlaylistOpened.Id) != null)
                        context.TracksInPlaylists.RemoveRange(context.TracksInPlaylists.Where(p => p.PlaylistId == popupPlaylistOpened.Id));

                    context.SaveChanges();

                    context.Playlists.Remove(popupPlaylistOpened);

                    context.SaveChanges();

                    counter++;
                }

                isOneContextMenu = false;
            }
            else
            {
                List<Playlist> selectedPlaylist = new List<Playlist>();

                foreach (var playlist in AudioLists.playlists)
                {
                    if (playlist.IsSelected)
                        selectedPlaylist.Add(playlist);
                }

                foreach (var playlist in selectedPlaylist)
                {
                    AudioLists.playlists.Remove(playlist);

                    using (var context = new MediaPlayerContext())
                    {
                        if (context.TracksInPlaylists.Where(p => p.PlaylistId == playlist.Id) != null)
                            context.TracksInPlaylists.RemoveRange(context.TracksInPlaylists.Where(p => p.PlaylistId == playlist.Id));

                        context.SaveChanges();

                        context.Playlists.Remove(playlist);

                        context.SaveChanges();

                        counter++;
                    }
                }
            }

            if (counter == 1)
                mainWindow.MessagePopup.Show($"Плейлист успешно удален");
            else
                mainWindow.MessagePopup.Show($"Плейлисты успешно удалены");

            HideSelection();
        }

        private void brdAddToParticularPlaylist_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var lbitem = (FrameworkElement)e.OriginalSource;
            Playlist destPlaylist = (Playlist)lbitem.DataContext;

            bool hasSameTracks = false;

            if (isOneContextMenu)
            {
                using (var context = new MediaPlayerContext())
                {
                    if (context.TracksInPlaylists.Any(t => t.PlaylistId == popupPlaylistOpened.Id))
                        foreach (var track in context.TracksInPlaylists.Where(t => t.PlaylistId == popupPlaylistOpened.Id).OrderBy(t => t.TrackPositionInPlaylist).ToList())
                        {
                            int lastPosition = 0;

                            if (!context.TracksInPlaylists.Any(t => t.PlaylistId == destPlaylist.Id && t.TrackId == track.TrackId))
                            {
                                if (context.TracksInPlaylists.Any(t => t.PlaylistId == destPlaylist.Id))
                                    lastPosition = context.TracksInPlaylists.Where(t => t.PlaylistId == destPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist).Last().TrackPositionInPlaylist + 1;

                                context.TracksInPlaylists.Add(new TracksInPlaylist(destPlaylist.Id, track.TrackId, lastPosition == 0 ? 1 : lastPosition));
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
                    foreach (var selectedPlaylist in AudioLists.playlists.Where(p => p.IsSelected))
                    {
                        if (context.TracksInPlaylists.Any(t => t.PlaylistId == selectedPlaylist.Id))
                            foreach (var track in context.TracksInPlaylists.Where(t => t.PlaylistId == selectedPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist).ToList())
                            {
                                int lastPosition = 0;

                                if (!context.TracksInPlaylists.Any(t => t.PlaylistId == destPlaylist.Id && t.TrackId == track.TrackId))
                                {
                                    if (context.TracksInPlaylists.Any(t => t.PlaylistId == destPlaylist.Id))
                                        lastPosition = context.TracksInPlaylists.Where(t => t.PlaylistId == destPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist).Last().TrackPositionInPlaylist + 1;

                                    context.TracksInPlaylists.Add(new TracksInPlaylist(destPlaylist.Id, track.TrackId, lastPosition == 0 ? 1 : lastPosition));
                                }
                                else
                                    hasSameTracks = true;
                            }
                    }

                    context.SaveChanges();
                }
            }

            if (!hasSameTracks)
                mainWindow.MessagePopup.Show($"Треки успешно добавлены в {destPlaylist.Name}");
            else
                mainWindow.MessagePopup.Show($"Недостающие треки добавлены в {destPlaylist.Name}");

            lvPlaylists.Items.Refresh();
        }

        private void Image_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {

            if (!AudioLists.playlists.First().IsAnySelected)
            {
                var lbitem = (FrameworkElement)e.OriginalSource;
                popupPlaylistOpened = (Playlist)lbitem.DataContext;

                Image image = sender as Image;
                var mousePosition = e.GetPosition(this);
                popupContextMenuParticularPlaylist.PlacementTarget = this;
                popupContextMenuParticularPlaylist.Placement = System.Windows.Controls.Primitives.PlacementMode.Relative;
                popupContextMenuParticularPlaylist.HorizontalOffset = mousePosition.X - 5;
                popupContextMenuParticularPlaylist.VerticalOffset = mousePosition.Y - 5;
                popupContextMenuParticularPlaylist.IsOpen = true;

                isOneContextMenu = true;
            }
        }

        private void brdSelect_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            AudioLists.playlists.First(p => p.Id == popupPlaylistOpened.Id).IsSelected = true;

            popupContextMenuParticularPlaylist.IsOpen = false;
            subPopupContextMenuParticularPlaylistAddTo.IsOpen = false;
        }

        private async void brdParticularAddTo_MouseEnter(object sender, MouseEventArgs e)
        {
            await Task.Delay(500);

            Border button = sender as Border;
            subPopupContextMenuParticularPlaylistAddTo.PlacementTarget = button;
            subPopupContextMenuParticularPlaylistAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
            subPopupContextMenuParticularPlaylistAddTo.IsOpen = true;

            lbPlaylistsParticular.ItemsSource = isOneContextMenu ? AudioLists.playlists.Where(p => p.Id != popupPlaylistOpened.Id) : AudioLists.playlists.Where(p => !p.IsSelected);
        }

        private void brdParticularAddTo_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Border button = sender as Border;
            subPopupContextMenuParticularPlaylistAddTo.PlacementTarget = button;
            subPopupContextMenuParticularPlaylistAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
            subPopupContextMenuParticularPlaylistAddTo.IsOpen = true;

            lbPlaylistsParticular.ItemsSource = isOneContextMenu ? AudioLists.playlists.Where(p => p.Id != popupPlaylistOpened.Id) : AudioLists.playlists.Where(p => !p.IsSelected);
        }

        private void brdAddToQueue_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (isOneContextMenu)
            {
                using (var context = new MediaPlayerContext())
                {
                    if (context.TracksInPlaylists.Where(t => t.PlaylistId == popupPlaylistOpened.Id) != null)
                        foreach (var track in context.TracksInPlaylists.Where(t => t.PlaylistId == popupPlaylistOpened.Id).OrderBy(t => t.TrackPositionInPlaylist).ToList())
                        {
                            AudioLists.queue.Add(context.Tracks.First(t => t.Id == track.TrackId));
                        }
                }

                isOneContextMenu = false;
            }
            else
            {
                using (var context = new MediaPlayerContext())
                {
                    foreach (var selectedPlaylist in AudioLists.playlists)
                    {
                        if (context.TracksInPlaylists.Where(t => t.PlaylistId == selectedPlaylist.Id) != null)
                            foreach (var track in context.TracksInPlaylists.Where(t => t.PlaylistId == selectedPlaylist.Id).OrderBy(t => t.TrackPositionInPlaylist).ToList())
                            {
                                AudioLists.queue.Add(context.Tracks.First(t => t.Id == track.TrackId));
                            }
                    }
                }
            }

            mainWindow.MessagePopup.Show($"Треки добавлены в очередь воспроизведения");

            lvPlaylists.Items.Refresh();
        }

        private void brdAddToNewPlaylist_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (isOneContextMenu)
            {
                playlistForPlaylist = popupPlaylistOpened;
            }
            else
            {
                if (AudioLists.playlists.Where(p => p.IsSelected).Count() == 1)
                    playlistForPlaylist = AudioLists.playlists.First();
                else
                    playlistsForPlaylist = AudioLists.playlists.Where(p => p.IsSelected).ToList();
            }

            brdAddNewPlaylist.Visibility = Visibility.Visible;
        }
    }
}