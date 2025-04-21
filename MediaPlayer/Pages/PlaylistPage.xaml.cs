using MediaPlayer.Classes;
using MediaPlayer.Containers;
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

        public PlaylistPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //using (var context = new MediaPlayerContext())
            //{
            //    AudioLists.playlists = new ObservableCollection<Playlist>(context.Playlists.ToList());
            //}

            lvPlaylists.ItemsSource = AudioLists.playlists;
        }

        private void btnCreatePlaylist_Click(object sender, RoutedEventArgs e)
        {
            brdAddNewPlaylist.Visibility = Visibility.Visible;
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (tbPlaylistName.Text != "")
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

            brdAddNewPlaylist.Visibility = Visibility.Collapsed;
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
    }
}
