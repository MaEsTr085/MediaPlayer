using MediaPlayer.Classes;
using MediaPlayer.Containers;
using MediaPlayer.Model;
using Microsoft.EntityFrameworkCore;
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
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MediaPlayer
{
    public partial class SettingsPage : Page
    {
        MainWindow mainWindow = System.Windows.Application.Current.MainWindow as MainWindow;

        ObservableCollection<MainFolder> folders = new ObservableCollection<MainFolder>();
        bool isListHide = true;

        public SettingsPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            using(var context = new MediaPlayerContext())
            {
                folders = new ObservableCollection<MainFolder>(context.MainFolders);
            }

            lvLibraryFolders.ItemsSource = folders;

            lvLibraryFolders.Visibility = Visibility.Collapsed;

            List<Theme> themes = new List<Theme>();

            themes.Add(new Theme("Main", "#2b2b2b", "#222222", "#383838"));
            themes.Add(new Theme("Blue", "#3D3C44", "#28272D", "#484652"));
            themes.Add(new Theme("Blue", "#3D3C44", "#28272D", "#484652"));
            themes.Add(new Theme("Blue", "#3D3C44", "#28272D", "#484652"));
            themes.Add(new Theme("Blue", "#3D3C44", "#28272D", "#484652"));
            themes.Add(new Theme("Blue", "#3D3C44", "#28272D", "#484652"));

            lvThemes.ItemsSource = themes;
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            var themePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Themes");

            if (Directory.Exists(themePath))
            {
                foreach(var theme in Directory.GetFiles(themePath, "*.xaml", SearchOption.TopDirectoryOnly))
                {
                    ThemeManager.Settings.CustomThemes[theme.Replace(".xaml", "")] = [];
                }
                ThemeManager.SaveSettings();
                ThemeManager.ApplyTheme("DarkBlue");
            }
            else
                return;
        }

        private void btnShowList_Click(object sender, RoutedEventArgs e)
        {
            BitmapImage img = new BitmapImage();

            if (isListHide)
            {
                lvLibraryFolders.Visibility = Visibility.Visible;

                img.BeginInit();
                img.UriSource = new Uri("pack://application:,,,/Images/show_list_up.png");
                img.EndInit();
                imgShowList.Source = img;
            }
            else
            {
                lvLibraryFolders.Visibility = Visibility.Collapsed;

                img.BeginInit();
                img.UriSource = new Uri("pack://application:,,,/Images/show_list.png");
                img.EndInit();
                imgShowList.Source = img;
            }

            isListHide = !isListHide;
        }

        private void btnDeleteFolder_Click(object sender, RoutedEventArgs e)
        {
            var lbitem = (FrameworkElement)e.OriginalSource;
            MainFolder mainFolder = (MainFolder)lbitem.DataContext;

            var dialogResult = System.Windows.Forms.MessageBox.Show("Удалить данный путь из библиотеки?", "Удаление пути", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                using(var context = new MediaPlayerContext())
                {
                    var tracks = context.Tracks.Where(t => t.TrackPath.Contains(mainFolder.Folder)).ToList();

                    List<Album> albums = new List<Album>();
                    foreach(var album in context.Albums)
                    {
                        if (tracks.Any(t => t.Album == album.Name))
                        {
                            albums.Add(album);
                        }
                    }

                    List<TracksInPlaylist> playlists = new List<TracksInPlaylist>();
                    foreach(var playlist in context.TracksInPlaylists)
                    {
                        if(tracks.Any(t => t.Id == playlist.TrackId))
                        {
                            playlists.Add(playlist);
                        }
                    }

                    context.TracksInPlaylists.RemoveRange(playlists);

                    context.Tracks.RemoveRange(tracks);

                    context.Albums.RemoveRange(albums);

                    context.MainFolders.Remove(mainFolder);

                    context.SaveChanges();

                    folders.Remove(mainFolder);

                    lvLibraryFolders.Items.Refresh();

                    Task.Run(async () => await LoadData());
                }

                mainWindow.MessagePopup.Show("Путь успешно удален");
            }
            else
            {
                return;
            }
        }

        private async Task LoadData()
        {
            await using (var context = new MediaPlayerContext())
            {
                AudioLists.tracks = new ObservableCollection<Track>(context.Tracks.ToList());
                AudioLists.albums = new ObservableCollection<Album>(context.Albums.ToList());
                AudioLists.playlists = new ObservableCollection<Playlist>(context.Playlists.ToList());
                AudioLists.myRadioStations = new ObservableCollection<RadioStation>(context.RadioStations.ToList());
                AudioLists.radioStations = new ObservableCollection<RadioStation>();
                AudioLists.queue = new ObservableCollection<Track>();
            }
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
                        if (context.MainFolders.Any(e => e.Folder == dialog.FolderName))
                        {
                            mainWindow.MessagePopup.Show("Путь уже указан");
                        }
                        else
                        {
                            context.MainFolders.Add(new MainFolder() { Folder = dialog.FolderName });

                            MediaLoader.LoadMedia(dialog.FolderName);

                            context.SaveChanges();

                            await Task.Run(async () => await LoadData());

                            folders = new ObservableCollection<MainFolder>(context.MainFolders);

                            lvLibraryFolders.ItemsSource = folders;

                            lvLibraryFolders.Items.Refresh();

                            mainWindow.MessagePopup.Show("Путь успешно добавлен");
                        }
                    }
                }
            }
        }

        private void btnAddTheme_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnUpdateThemes_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
