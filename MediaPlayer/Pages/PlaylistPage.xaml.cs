using MediaPlayer.Classes;
using MediaPlayer.Containers;
using MediaPlayer.Controls;
using MediaPlayer.Model;
using MediaPlayer.Pages;
using Microsoft.Win32;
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
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TagLib.Mpeg;

namespace MediaPlayer
{
    public partial class PlaylistPage : Page
    {
        byte[] imageData;
        bool isDefaultImage = true;
        MainWindow mainWindow = (MainWindow)Application.Current.MainWindow;

        private Track trackForPlaylist = null;

        public PlaylistPage()
        {
            InitializeComponent();
        }

        public PlaylistPage(Track trackForPlaylist)
        {
            InitializeComponent();

            this.trackForPlaylist = trackForPlaylist;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //using (var context = new MediaPlayerContext())
            //{
            //    AudioLists.playlists = new ObservableCollection<Playlist>(context.Playlists.ToList());
            //}

            brdControlSelected.Visibility = Visibility.Collapsed;

            lvPlaylists.ItemsSource = AudioLists.playlists;

            if (trackForPlaylist != null)
            {
                brdAddNewPlaylist.Visibility = Visibility.Visible;
            }
        }

        private void AddTrackToNewPlaylist(Track track)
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
                        AudioLists.playlists.Add(new Playlist(tbPlaylistName.Text, imageData));

                        context.SaveChanges();

                        context.TracksInPlaylists.Add(new TracksInPlaylist(context.Playlists.OrderBy(p => p.Id).Last().Id, trackForPlaylist.Id));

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

        private void btnCreatePlaylist_Click(object sender, RoutedEventArgs e)
        {
            brdAddNewPlaylist.Visibility = Visibility.Visible;
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (trackForPlaylist != null)
            {
                AddTrackToNewPlaylist(trackForPlaylist);
            }
            else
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
                            AudioLists.playlists.Add(new Playlist(tbPlaylistName.Text, imageData));

                            context.SaveChanges();
                        }

                        lvPlaylists.ItemsSource = AudioLists.playlists;
                    }
                    else
                    {
                        mainWindow.MessagePopup.Show("Плейлист с таким именем уже существует");
                    }
                }

                brdAddNewPlaylist.Visibility = Visibility.Collapsed;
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

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (AudioLists.playlists.Count(p => p.IsSelected) > 0)
            {

                foreach (var playlist in AudioLists.playlists)
                {
                    playlist.OnPropertyChanged(nameof(playlist.IsAnySelected));
                }

                brdControlSelected.Visibility = Visibility.Visible;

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
                brdControlSelected.Visibility = Visibility.Collapsed;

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
            foreach (var playlist in AudioLists.playlists)
            {
                playlist.IsSelected = false;
            }

            brdControlSelected.Visibility = Visibility.Collapsed;

            lvPlaylists.Items.Refresh();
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

            brdControlSelected.Visibility = Visibility.Collapsed;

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

        }

        private void btnPlayNext_Click(object sender, RoutedEventArgs e)
        {

        }

        private async void btnAddTo_MouseEnter(object sender, MouseEventArgs e)
        {
            await Task.Delay(500);

            Border button = sender as Border;
            subPopupContextMenuAddTo.PlacementTarget = button;
            subPopupContextMenuAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
            subPopupContextMenuAddTo.IsOpen = true;
        }

        private void btnAddTo_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Border button = sender as Border;
            subPopupContextMenuAddTo.PlacementTarget = button;
            subPopupContextMenuAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
            subPopupContextMenuAddTo.IsOpen = true;
        }

        private void brdRename_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void brdDelete_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            int counter = 0;

            List<Playlist> selectedPlaylist = new List<Playlist>();

            foreach(var playlist in AudioLists.playlists)
            {
                if (playlist.IsSelected)
                    selectedPlaylist.Add(playlist);
            }

            foreach (var playlist in selectedPlaylist)
            {
                AudioLists.playlists.Remove(playlist);

                using (var context = new MediaPlayerContext())
                {
                    context.TracksInPlaylists.RemoveRange(context.TracksInPlaylists.Where(p => p.PlaylistId == playlist.Id));
                    context.Playlists.Remove(playlist);

                    context.SaveChanges();

                    counter++;
                }
            }

            if (counter == 1)
                mainWindow.MessagePopup.Show($"Плейлист успешно удален");
            else
                mainWindow.MessagePopup.Show($"Плейлисты успешно удалены");

            HideSelection();
        }
    }
}
