using MediaPlayer.Containers;
using MediaPlayer.Model;
using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;
using System.Collections.ObjectModel;
using MediaPlayer.Classes;

namespace MediaPlayer.Windows
{
    /// <summary>
    /// Логика взаимодействия для SplashScreenWindow.xaml
    /// </summary>
    public partial class SplashScreenWindow : Window
    {
        bool isEnded = false;

        public SplashScreenWindow()
        {
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //mediaElement.Play();
            //mediaElement.Source = new Uri(@"/Resources/splash.mp4", UriKind.RelativeOrAbsolute);
            Dispatcher.Invoke(() =>
            {
                mediaElement.Play();
            });

            await Task.Run(async () => await LoadData());

            //Запускаем асинхронную загрузку данных в фоновом режиме
            //(List < YourDataType1 > dataForPage1, List < YourDataType2 > dataForPage2) = await Task.Run(async () => await LoadData());

            //После завершения загрузки данных закрываем заставку и открываем основное окно

            //Dispatcher.Invoke(() =>
            //{
            //    MainWindow mainWindow = new MainWindow();
            //    Application.Current.MainWindow = mainWindow;
            //    mainWindow.Show();
            //    this.Close();
            //});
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

                isEnded = true;
            }
        }

        private void MediaElement_MediaEnded(object sender, RoutedEventArgs e)
        {
            //MainWindow mainWindow = new MainWindow();
            //Application.Current.MainWindow = mainWindow;
            //mainWindow.Show();
            //this.Close();

            if (!isEnded)
                Dispatcher.Invoke(() =>
                {
                    mediaElement.Play();
                });
            else
                Dispatcher.Invoke(() =>
                {
                    MainWindow mainWindow = new MainWindow();
                    Application.Current.MainWindow = mainWindow;
                    mainWindow.Show();
                    this.Close();
                });
        }

        private void mediaElement_MediaOpened(object sender, RoutedEventArgs e)
        {
            //Dispatcher.Invoke(() =>
            //{
            //    mediaElement.Play();
            //});
        }
    }
}
