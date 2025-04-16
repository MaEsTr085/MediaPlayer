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

namespace MediaPlayer.Windows
{
    /// <summary>
    /// Логика взаимодействия для SplashScreenWindow.xaml
    /// </summary>
    public partial class SplashScreenWindow : Window
    {
        public SplashScreenWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //mediaElement.Play();
            //mediaElement.Source = new Uri(@"/Resources/splash.mp4", UriKind.RelativeOrAbsolute);
            Dispatcher.Invoke(() =>
            {
                mediaElement.Play();
            });

            //Запускаем асинхронную загрузку данных в фоновом режиме
            //(List < YourDataType1 > dataForPage1, List < YourDataType2 > dataForPage2) = await Task.Run(async () => await LoadData());

            //После завершения загрузки данных закрываем заставку и открываем основное окно
            //Dispatcher.Invoke(() =>
            //{
            //    MainWindow mainWindow = new MainWindow();
            //    mainWindow.Show();
            //    this.Close();
            //});
        }

        private void MediaElement_MediaEnded(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            Application.Current.MainWindow = mainWindow;
            mainWindow.Show();
            this.Close();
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
