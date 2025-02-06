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

namespace MediaPlayer
{
    public partial class AlbumPage : Page
    {
        public static Track currentSelectedTrack;

        static List<string> files;

        static List<Album> albums;

        public static ObservableCollection<Track> tracks;

        public AlbumPage()
        {
            InitializeComponent();

            lvAlbumMainTable.Items.Clear();

            files = new List<string>();
            albums = new List<Album>();
            tracks = new ObservableCollection<Track>();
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

            lvTracks.ItemsSource = MainWindow.playerControl.tracks;
            lvAlbumMainTable.ItemsSource = MainWindow.playerControl.albums;
        }

        private void btnRandomOrder_Click(object sender, RoutedEventArgs e)
        {
            string dirName = @"C:\Create\Music\AC-DC\01 - Studio Albums\CD Non-Remastered";

            files = new List<string>();

            if (Directory.Exists(dirName))
            {
                files = GetFilesInDirectory(dirName);
            }

            List<string> albumsName = new List<string>();

            albums = new List<Album>();

            List<string> files_temp = new List<string>();

            foreach (var file in files)
            {
                string file_format = file.Split(new char[] { '.' }, StringSplitOptions.RemoveEmptyEntries).Last();
                if (file_format == "mp3" ||
                    file_format == "m4a")
                {
                    files_temp.Add(file);
                }
            }

            files = files_temp;

            foreach (var file in files)
            {
                var audioFile = TagLib.File.Create(file);

                if (audioFile != null && (audioFile.MimeType == "taglib/mp3" || audioFile.MimeType == "taglib/m4a"))
                {
                    if (audioFile.Tag.Album != null)
                        if (!albumsName.Contains(audioFile.Tag.Album))
                        {
                            if (audioFile.Tag.Track == 1)
                            {
                                if (audioFile.Tag.Pictures.Length > 0)
                                {
                                    var picture = audioFile.Tag.Pictures[0];

                                    byte[] imageData = picture.Data.Data;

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

                                    albums.Add(new Album(audioFile.Tag.Album, string.Join("/", audioFile.Tag.Performers), bm));
                                }
                            }
                        };
                }
            }

            lvAlbumMainTable.ItemsSource = albums;
        }

        private List<string> GetFiles(string directoryPath)
        {
            List<string> files = new List<string>();

            if (Directory.Exists(directoryPath))
            {
                List<string> dirs = new List<string>();
                if (Directory.GetDirectories(directoryPath) != null)
                    dirs = Directory.GetDirectories(directoryPath).ToList();

                if (dirs.Count > 0)
                    foreach (var dir in dirs)
                        files.AddRange(GetFilesInDirectory(dir));

                return files;
            }
            else
            {
                return files;
            }
        }

        private List<string> GetFilesInDirectory(string directoryPath)
        {
            List<string> files = new List<string>();
            if (Directory.Exists(directoryPath))
            {
                List<string> dirs = new List<string>();
                if (Directory.GetDirectories(directoryPath) != null)
                    dirs = Directory.GetDirectories(directoryPath).ToList();

                if (Directory.GetFiles(directoryPath) != null)
                    files = Directory.GetFiles(directoryPath).ToList();

                foreach (var dir in dirs)
                {
                    files.AddRange(GetFilesInDirectory(dir));
                }

                return files;
            }
            else
            {
                return files;
            }
        }

        private void btnRandomOrder1_Click(object sender, RoutedEventArgs e)
        {
            string dirName = @"C:\Create\Music\AC-DC\01 - Studio Albums\CD Non-Remastered";

            files = new List<string>();

            tracks = new ObservableCollection<Track>();

            lvTracks.ItemsSource = null;

            if (Directory.Exists(dirName))
            {
                files = GetFilesInDirectory(dirName);
            }

            List<string> files_temp = new List<string>();

            foreach (var file in files)
            {
                string file_format = file.Split(new char[] { '.' }, StringSplitOptions.RemoveEmptyEntries).Last();
                if (file_format == "mp3" ||
                    file_format == "m4a")
                {
                    files_temp.Add(file);
                }
            }

            files = files_temp;

            foreach (var file in files)
            {
                var audioFile = TagLib.File.Create(file);

                if (audioFile != null && (audioFile.MimeType == "taglib/mp3" || audioFile.MimeType == "taglib/m4a"))
                {
                    tracks.Add(new Track(audioFile.Tag.Title, string.Join("/", audioFile.Tag.Performers), audioFile.Tag.Album, audioFile.Tag.Year.ToString(), (audioFile.Tag.Genres.Length > 0 ? string.Join(", ", audioFile.Tag.Genres) : "Неизвестно"), String.Format("{0}", audioFile.Properties.Duration.ToString(@"mm\:ss")),
                        audioFile.Tag.Track, audioFile.Name));
                    //listBox2.Items.Add("Полное имя файла: " + fileProperties.Name);
                    //listBox2.Items.Add("Название трека: " + fileProperties.Tag.Title);
                    //listBox2.Items.Add("Тип: " + fileProperties.MimeType);
                    //listBox2.Items.Add("Длительность: " + fileProperties.Properties.Duration);
                    //listBox2.Items.Add("Альбом: " + fileProperties.Tag.Album);
                    //listBox2.Items.Add("Исполнитель: " + string.Join("/", fileProperties.Tag.Performers));
                    //listBox2.Items.Add("Трек: " + fileProperties.Tag.Track);
                    //listBox2.Items.Add("Жанр: " + (fileProperties.Tag.Genres.Length > 0 ? string.Join(", ", fileProperties.Tag.Genres) : "Неизвестно"));
                }
            }

            lvTracks.ItemsSource = tracks;
            currentSelectedTrack = ((Track)lvTracks.Items[0]);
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
                    if (TracksFromDB.GetMainFolders() == dialog.FolderName)
                        MessageBox.Show("Данный путь уже добавлен");
                    else if (TracksFromDB.GetMainFolders() == "")
                        TracksFromDB.AddMainFolder(dialog.FolderName);
                    else
                        MessageBox.Show("Путь уже указан");
                }

                MainWindow.playerControl.GetFilesList(TracksFromDB.GetMainFolders());
                MainWindow.playerControl.GetTrackList();
                MainWindow.playerControl.GetAlbums();

                lvTracks.ItemsSource = MainWindow.playerControl.tracks;
                lvAlbumMainTable.ItemsSource = MainWindow.playerControl.albums;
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
    }
}
