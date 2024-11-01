using System.Drawing;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using MediaPlayer.Classes;
using MediaPlayer.Controls;
using Microsoft.Win32;
using WpfScreenHelper;

namespace MediaPlayer
{
    public partial class MainWindow : Window
    {
        public static System.Windows.Media.MediaPlayer mediaPlayer;

        private bool isMaximized = false;
        private bool isHide = false;
        private bool isWindowHide = false;
        private double currentWindowWidth;
        private double currentWindowHeight;
        private bool isPlaying;
        private Track currentPlayingTrack;

        private Button currentButton;

        DispatcherTimer timer;
        DispatcherTimer timerSlider;

        public MainWindow()
        {
            InitializeComponent();

            currentButton = btnHome;

            //this.MaxWidth = SystemParameters.WorkArea.Width;
            //this.MaxHeight = SystemParameters.WorkArea.Height;

            WindowInteropHelper windowInteropHelper = new WindowInteropHelper(this);
            Screen currentScreen = Screen.FromHandle(windowInteropHelper.Handle);

            this.MaxWidth = currentScreen.WorkingArea.Width;
            this.MaxHeight = currentScreen.WorkingArea.Height;

            currentWindowWidth = this.Width;
            currentWindowHeight = this.Height;

            mediaPlayer = new System.Windows.Media.MediaPlayer();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += timer_Tick;

            timerSlider = new DispatcherTimer();
            timerSlider.Interval = TimeSpan.FromMilliseconds(1);
            timerSlider.Tick += timerSlider_Tick;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void timer_Tick(object sender, EventArgs e)
        {
            if (mediaPlayer.Source != null)
            {
                tbCurrentTrackPosition.Text = String.Format("{0}", mediaPlayer.Position.ToString(@"hh\:mm\:ss"), mediaPlayer.NaturalDuration.TimeSpan.ToString(@"hh\:mm\:ss"));
                tbTrackDuration.Text = String.Format("{0}", mediaPlayer.NaturalDuration.TimeSpan.ToString(@"hh\:mm\:ss"));

                //playerSlider.Value = mediaPlayer.Position.TotalSeconds;
            }
            else
                MessageBox.Show("Трек не выбран");
        }

        private void timerSlider_Tick(object sender, EventArgs e)
        {
            if (mediaPlayer.Source != null)
            {
                if (isPlaying)
                    playerSlider.Value = mediaPlayer.Position.TotalMilliseconds;
            }
            else
                MessageBox.Show("Трек не выбран");
        }

        //private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        //{
        //    if (e.ChangedButton == MouseButton.Left)
        //    {
        //        this.DragMove();
        //    }
        //}

        //private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        //{
        //    if (e.ClickCount == 2)
        //    {
        //        if (isMaximized)
        //        {
        //            //this.WindowState = WindowState.Normal;
        //            //this.Width = 1024;
        //            //this.Height = 640;

        //            AnimateToNormalState();

        //            isMaximized = false;
        //        }
        //        else
        //        {
        //            //this.WindowState = WindowState.Maximized;

        //            AnimateToMaximizedState();

        //            isMaximized = true;
        //        }
        //    }
        //}

        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            currentWindowHeight = this.Height;

            double cur = this.ActualHeight;

            DoubleAnimation heightAnimation = new DoubleAnimation
            {
                To = 0,
                Duration = new Duration(TimeSpan.FromSeconds(0.3))
            };

            heightAnimation.Completed += (s, e) => this.WindowState = WindowState.Minimized;

            this.BeginAnimation(Window.HeightProperty, heightAnimation);

            isWindowHide = !isWindowHide;

            //this.WindowState = WindowState.Minimized;
        }

        private void btnMaximize_Click(object sender, RoutedEventArgs e)
        {
            if (!isMaximized)
                AnimateToMaximizedState();
            else
                AnimateToNormalState();

            isMaximized = !isMaximized;
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void btnControlPlayer_Click(object sender, RoutedEventArgs e)
        {
            if (!isHide)
                //gridMain.RowDefinitions[1].Height = new GridLength(0, GridUnitType.Pixel);
                AnimatePlayerHide();
            else
                //gridMain.RowDefinitions[1].Height = new GridLength(1, GridUnitType.Star);
                AnimatePlayerShow();

                isHide = !isHide;
        }

        private async void AnimatePlayerHide()
        {
            TimeSpan animTime = TimeSpan.FromMilliseconds(120);

            CircleEase ease = new CircleEase { EasingMode = EasingMode.EaseIn };
            await AnimationControl.AnimateRowHeight(gridPlayerRowDef, 120, 0, animTime, ease);
        }

        private async void AnimatePlayerShow()
        {
            TimeSpan animTime = TimeSpan.FromMilliseconds(120);

            CircleEase ease = new CircleEase { EasingMode = EasingMode.EaseIn };
            await AnimationControl.AnimateRowHeight(gridPlayerRowDef, 0, 120, animTime, ease);
        }

        private async void brdLeftZone_MouseEnter(object sender, MouseEventArgs e)
        {
            //DoubleAnimation gridAnim = new DoubleAnimation();
            //gridAnim.From = gridLeftZone.ColumnDefinitions[0].ActualWidth;
            //gridAnim.To = 128;
            //gridAnim.Duration = TimeSpan.FromMilliseconds(300);
            //gridLeftZone.BeginAnimation(ColumnDefinition.WidthProperty, gridAnim);

            //gridLeftZone.ColumnDefinitions[0].Width = new GridLength(128, GridUnitType.Pixel);

            TimeSpan animTime = TimeSpan.FromMilliseconds(120);

            CircleEase ease = new CircleEase { EasingMode = EasingMode.EaseIn };
            await AnimationControl.AnimateColumnWidth(gridLeftZoneColDef, 64, 256, animTime, ease);
        }

        private async void brdLeftZone_MouseLeave(object sender, MouseEventArgs e)
        {
            TimeSpan animTime = TimeSpan.FromMilliseconds(120);

            CircleEase ease = new CircleEase { EasingMode = EasingMode.EaseIn };
            await AnimationControl.AnimateColumnWidth(gridLeftZoneColDef, 256, 64, animTime, ease);
        }

        private void Window_StateChanged(object sender, EventArgs e)
        {
            //if (isWindowHide)
            //{
            //    DoubleAnimation heightAnimation = new DoubleAnimation
            //    {
            //        To = 640,
            //        Duration = new Duration(TimeSpan.FromSeconds(0.5))
            //    };

            //    this.BeginAnimation(Window.HeightProperty, heightAnimation);

            //    isWindowHide = !isWindowHide;

            //    this.Height = 640;
            //}
        }

        private void Window_Activated(object sender, EventArgs e)
        {
            if (isWindowHide)
            {
                DoubleAnimation heightAnimation = new DoubleAnimation
                {
                    From = 0,
                    To = currentWindowHeight,
                    Duration = new Duration(TimeSpan.FromSeconds(0.3))
                };

                this.BeginAnimation(Window.HeightProperty, heightAnimation);

                isWindowHide = !isWindowHide;

                this.Height = currentWindowHeight;
            }
        }

        private void AnimateToMaximizedState()
        {
            //this.Top = SystemParameters.WorkArea.Top;
            //this.Left = SystemParameters.WorkArea.Left;

            WindowInteropHelper windowInteropHelper = new WindowInteropHelper(this);
            Screen currentScreen = Screen.FromHandle(windowInteropHelper.Handle);

            this.Top = currentScreen.WpfWorkingArea.Top;
            this.Left = currentScreen.WpfWorkingArea.Left;

            // Сохраняем текущие размеры окна
            double startWidth = this.Width;
            double startHeight = this.Height;

            //// Получаем максимальные размеры экрана
            //double maxWidth = SystemParameters.PrimaryScreenWidth;
            //double maxHeight = SystemParameters.PrimaryScreenHeight;

            // Получаем максимальные размеры экрана
            double maxWidth = currentScreen.WpfWorkingArea.Width;
            double maxHeight = currentScreen.WpfWorkingArea.Height;

            // Создаем анимацию для ширины
            DoubleAnimation widthAnimation = new DoubleAnimation()
            {
                From = startWidth,
                To = maxWidth,
                Duration = new Duration(TimeSpan.FromMilliseconds(100)),
                EasingFunction = new CircleEase { EasingMode = EasingMode.EaseIn }
            };

            DoubleAnimation heightAnimation = new DoubleAnimation()
            {
                From = startHeight,
                To = maxHeight,
                Duration = new Duration(TimeSpan.FromMilliseconds(100)),
                EasingFunction = new CircleEase { EasingMode = EasingMode.EaseIn }
            };

            // Опционально: Устанавливаем состояние окна в Maximized после анимации
            widthAnimation.Completed += (s, a) => this.BeginAnimation(Window.HeightProperty, heightAnimation);

            heightAnimation.Completed += (s, a) => this.WindowState = WindowState.Normal;

            this.BeginAnimation(Window.WidthProperty, widthAnimation);
        }

        private void AnimateToNormalState()
        {
            // Сохраняем текущие размеры окна
            double startWidth = this.Width;
            double startHeight = this.Height;

            // Получаем максимальные размеры экрана
            double maxWidth = 1024;
            double maxHeight = 640;

            // Создаем анимацию для ширины
            DoubleAnimation widthAnimation = new DoubleAnimation()
            {
                From = startWidth,
                To = maxWidth,
                Duration = new Duration(TimeSpan.FromMilliseconds(100)),
                EasingFunction = new CircleEase { EasingMode = EasingMode.EaseIn }
            };

            DoubleAnimation heightAnimation = new DoubleAnimation()
            {
                From = startHeight,
                To = maxHeight,
                Duration = new Duration(TimeSpan.FromMilliseconds(100)),
                EasingFunction = new CircleEase { EasingMode = EasingMode.EaseIn }
            };

            // Опционально: Устанавливаем состояние окна в Maximized после анимации
            widthAnimation.Completed += (s, a) => this.BeginAnimation(Window.HeightProperty, heightAnimation);

            heightAnimation.Completed += (s, a) => CenterWindowOnScreen();

            this.BeginAnimation(Window.WidthProperty, widthAnimation);
        }

        private void CenterWindowOnScreen()
        {
            WindowInteropHelper windowInteropHelper = new WindowInteropHelper(this);
            Screen currentScreen = Screen.FromHandle(windowInteropHelper.Handle);

            double screenWidth = currentScreen.WpfWorkingArea.Width;
            double screenHeight = currentScreen.WpfWorkingArea.Height;

            //double screenWidth = System.Windows.SystemParameters.PrimaryScreenWidth;
            //double screenHeight = System.Windows.SystemParameters.PrimaryScreenHeight;

            double windowWidth = this.Width;
            double windowHeight = this.Height;

            //this.Left = (screenWidth / 2) - (windowWidth / 2);
            //this.Top = (screenHeight / 2) - (windowHeight / 2);

            this.Left = currentScreen.WpfWorkingArea.Left + (screenWidth / 2) - (windowWidth / 2);
            this.Top = currentScreen.WpfWorkingArea.Top + (screenHeight / 2) - (windowHeight / 2);
        }

        private void Grid_Loaded(object sender, RoutedEventArgs e)
        {
            FrameClass.homeFrame = mainFrame;
            FrameClass.homeFrame.Navigate(new HomePage());
        }

        private void btnHome_Click(object sender, RoutedEventArgs e)
        {
            FrameClass.homeFrame = mainFrame;
            FrameClass.homeFrame.Navigate(new HomePage());

            CheckButtonState(sender);
        }

        private void btnAlbum_Click(object sender, RoutedEventArgs e)
        {
            FrameClass.albumFrame = mainFrame;
            FrameClass.albumFrame.Navigate(new AlbumPage());

            CheckButtonState(sender);
        }

        private void btnRecent_Click(object sender, RoutedEventArgs e)
        {
            FrameClass.recentFrame = mainFrame;
            FrameClass.recentFrame.Navigate(new RecentPage());

            CheckButtonState(sender);
        }

        private void btnQueue_Click(object sender, RoutedEventArgs e)
        {
            FrameClass.queueFrame = mainFrame;
            FrameClass.queueFrame.Navigate(new QueuePage());

            CheckButtonState(sender);
        }

        private void btnPlaylist_Click(object sender, RoutedEventArgs e)
        {
            FrameClass.playlistFrame = mainFrame;
            FrameClass.playlistFrame.Navigate(new PlaylistPage());

            CheckButtonState(sender);
        }

        private void btnSettings_Click(object sender, RoutedEventArgs e)
        {
            FrameClass.settingsFrame = mainFrame;
            FrameClass.settingsFrame.Navigate(new SettingsPage());

            CheckButtonState(sender);
        }

        private void CheckButtonState(object sender)
        {
            Button btn = sender as Button;

            if (btn != null)
            {
                if (btn != currentButton)
                {
                    //brdTestHome.Background = Brushes.Transparent;

                    Border parent = GTVisualTreeHelper.FindVisualParent<Border>(currentButton);

                    parent.Background = Brushes.Transparent;

                    parent = GTVisualTreeHelper.FindVisualParent<Border>(btn);

                    parent.Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(100, 100, 100, 100));

                    //parent.Background = Brushes.Aqua;

                    currentButton = btn;
                }
            }
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
            }
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                if (isMaximized)
                {
                    //this.WindowState = WindowState.Normal;
                    //this.Width = 1024;
                    //this.Height = 640;

                    AnimateToNormalState();

                    isMaximized = false;
                }
                else
                {
                    //this.WindowState = WindowState.Maximized;

                    AnimateToMaximizedState();

                    isMaximized = true;
                }
            }
        }

        private void btnPreviousTrack_Click(object sender, RoutedEventArgs e)
        {
            if (!(AlbumPage.tracks.IndexOf(AlbumPage.currentSelectedTrack) - 1 <= -1))
            {
                AlbumPage.currentSelectedTrack = AlbumPage.tracks[AlbumPage.tracks.IndexOf(AlbumPage.currentSelectedTrack) - 1];

                timer.Stop();
                timerSlider.Stop();
                mediaPlayer.Stop();
                mediaPlayer.Close();

                mediaPlayer.Open(new Uri(AlbumPage.currentSelectedTrack.TrackPath));

                var audioFile = TagLib.File.Create(AlbumPage.currentSelectedTrack.TrackPath);
                playerSlider.Maximum = audioFile.Properties.Duration.TotalMilliseconds;
                audioFile.Dispose();

                timer.Start();
                timerSlider.Start();

                if (!isPlaying)
                {
                    mediaPlayer.Play();
                    tbTrackName.Text = AlbumPage.currentSelectedTrack.TrackName;
                    tbTrackName.Visibility = Visibility.Visible;
                    BitmapImage img = new BitmapImage();
                    img.BeginInit();
                    img.UriSource = new Uri("\\Images\\play.png", UriKind.RelativeOrAbsolute);
                    img.EndInit();
                    imgPlay.Source = img;
                    currentPlayingTrack = AlbumPage.currentSelectedTrack;
                    isPlaying = !isPlaying;
                }
                else
                {
                    mediaPlayer.Pause();
                    BitmapImage img = new BitmapImage();
                    img.BeginInit();
                    img.UriSource = new Uri("\\Images\\pause.png", UriKind.RelativeOrAbsolute);
                    img.EndInit();
                    imgPlay.Source = img;
                    currentPlayingTrack = AlbumPage.currentSelectedTrack;
                    isPlaying = !isPlaying;
                }
            }
        }

        private void btnNextTrack_Click(object sender, RoutedEventArgs e)
        {
            if (!(AlbumPage.tracks.IndexOf(AlbumPage.currentSelectedTrack) + 1 >= AlbumPage.tracks.Count))
            {
                AlbumPage.currentSelectedTrack = AlbumPage.tracks[AlbumPage.tracks.IndexOf(AlbumPage.currentSelectedTrack) + 1];

                timer.Stop();
                timerSlider.Stop();
                mediaPlayer.Stop();
                mediaPlayer.Close();

                mediaPlayer.Open(new Uri(AlbumPage.currentSelectedTrack.TrackPath));

                var audioFile = TagLib.File.Create(AlbumPage.currentSelectedTrack.TrackPath);
                playerSlider.Maximum = audioFile.Properties.Duration.TotalMilliseconds;
                audioFile.Dispose();

                timer.Start();
                timerSlider.Start();

                if (!isPlaying)
                {
                    mediaPlayer.Play();
                    tbTrackName.Text = AlbumPage.currentSelectedTrack.TrackName;
                    tbTrackName.Visibility = Visibility.Visible;
                    BitmapImage img = new BitmapImage();
                    img.BeginInit();
                    img.UriSource = new Uri("\\Images\\play.png", UriKind.RelativeOrAbsolute);
                    img.EndInit();
                    imgPlay.Source = img;
                    currentPlayingTrack = AlbumPage.currentSelectedTrack;
                    isPlaying = !isPlaying;
                }
                else
                {
                    mediaPlayer.Pause();
                    BitmapImage img = new BitmapImage();
                    img.BeginInit();
                    img.UriSource = new Uri("\\Images\\pause.png", UriKind.RelativeOrAbsolute);
                    img.EndInit();
                    imgPlay.Source = img;
                    currentPlayingTrack = AlbumPage.currentSelectedTrack;
                    isPlaying = !isPlaying;
                }
            }
        }

        private void btnPlayTrack_Click(object sender, RoutedEventArgs e)
        {
            if (AlbumPage.currentSelectedTrack != currentPlayingTrack)
            {
                timer.Stop();
                timerSlider.Stop();
                mediaPlayer.Stop();
                mediaPlayer.Close();

                mediaPlayer.Open(new Uri(AlbumPage.currentSelectedTrack.TrackPath));

                var audioFile = TagLib.File.Create(AlbumPage.currentSelectedTrack.TrackPath);
                playerSlider.Maximum = audioFile.Properties.Duration.TotalMilliseconds;
                audioFile.Dispose();

                timer.Start();
                timerSlider.Start();
            }

            if (!isPlaying)
            {
                if (playerSlider.Value > mediaPlayer.Position.TotalMilliseconds)
                    mediaPlayer.Position += TimeSpan.FromMilliseconds(playerSlider.Value - mediaPlayer.Position.TotalMilliseconds);
                else if (playerSlider.Value < mediaPlayer.Position.TotalMilliseconds)
                    mediaPlayer.Position -= TimeSpan.FromMilliseconds(mediaPlayer.Position.TotalMilliseconds - playerSlider.Value);

                mediaPlayer.Play();
                timerSlider.Start();
                tbTrackName.Text = AlbumPage.currentSelectedTrack.TrackName;
                tbTrackName.Visibility = Visibility.Visible;
                BitmapImage img = new BitmapImage();
                img.BeginInit();
                img.UriSource = new Uri("\\Images\\play.png", UriKind.RelativeOrAbsolute);
                img.EndInit();
                imgPlay.Source = img;
                currentPlayingTrack = AlbumPage.currentSelectedTrack;
                isPlaying = !isPlaying;
            }
            else
            {
                mediaPlayer.Pause();
                timerSlider.Stop();
                BitmapImage img = new BitmapImage();
                img.BeginInit();
                img.UriSource = new Uri("\\Images\\pause.png", UriKind.RelativeOrAbsolute);
                img.EndInit();
                imgPlay.Source = img;
                currentPlayingTrack = AlbumPage.currentSelectedTrack;
                isPlaying = !isPlaying;
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            mediaPlayer.Stop();
            mediaPlayer.Close();
        }

        private void playerSlider_MouseDown(object sender, MouseButtonEventArgs e)
        {
            timerSlider.Stop();
        }

        private void playerSlider_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (playerSlider.Value != mediaPlayer.Position.TotalMilliseconds)
            {
                if (playerSlider.Value > mediaPlayer.Position.TotalMilliseconds)
                    mediaPlayer.Position += TimeSpan.FromMilliseconds(playerSlider.Value - mediaPlayer.Position.TotalMilliseconds);
                else if (playerSlider.Value < mediaPlayer.Position.TotalMilliseconds)
                    mediaPlayer.Position -= TimeSpan.FromMilliseconds(mediaPlayer.Position.TotalMilliseconds - playerSlider.Value);

                timerSlider.Start();
            }  
        }

        private void playerSlider_DragStarted(object sender, System.Windows.Controls.Primitives.DragStartedEventArgs e)
        {
            timerSlider.Stop();
        }

        private void playerSlider_DragCompleted(object sender, System.Windows.Controls.Primitives.DragCompletedEventArgs e)
        {
            if (playerSlider.Value > mediaPlayer.Position.TotalMilliseconds)
                mediaPlayer.Position += TimeSpan.FromMilliseconds(playerSlider.Value - mediaPlayer.Position.TotalMilliseconds);
            else if (playerSlider.Value < mediaPlayer.Position.TotalMilliseconds)
                mediaPlayer.Position -= TimeSpan.FromMilliseconds(mediaPlayer.Position.TotalMilliseconds - playerSlider.Value);

            timerSlider.Start();
        }
    }
}