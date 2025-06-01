using MediaPlayer.Classes;
using MediaPlayer.Containers;
using MediaPlayer.Controls;
using MediaPlayer.Model;
using MediaPlayer.Pages;
using MediaPlayer.UserControls;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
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
using WpfScreenHelper;

namespace MediaPlayer
{
    public partial class MainWindow : Window
    {
        public static System.Windows.Media.MediaPlayer? mediaPlayer;

        public static PlayerControl? playerControl;

        private bool isMaximized = false;
        private bool isHide = false;
        private bool isWindowHide = false;
        private double currentWindowWidth;
        private double currentWindowHeight;
        private bool isPlaying;
        private Track currentPlayingTrack;

        private Button currentButton;

        private double currentVolume;
        private bool isVolumeOn = true;

        #region ChangeWindowSize Block

        private enum ResizeDirection
        {
            None,
            Right,
            Bottom,
            BottomRight
        }

        private ResizeDirection resizeDirection = ResizeDirection.None;
        private System.Windows.Point clickPosition;

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            clickPosition = e.GetPosition(this);
            resizeDirection = GetResizeDirection(clickPosition);

            if (resizeDirection != ResizeDirection.None)
            {
                this.CaptureMouse();
            }
        }

        private void Window_MouseMove(object sender, MouseEventArgs e)
        {
            if (resizeDirection == ResizeDirection.None)
            {
                Cursor cursor = GetResizeCursor(e.GetPosition(this));
                if (cursor != this.Cursor)
                {
                    this.Cursor = cursor;
                }
            }
            else
            {
                if (resizeDirection != ResizeDirection.None)
                {
                    System.Windows.Point currentPosition = e.GetPosition(this);
                    double diffX = currentPosition.X - clickPosition.X;
                    double diffY = currentPosition.Y - clickPosition.Y;

                    switch (resizeDirection)
                    {
                        case ResizeDirection.Right:
                            this.Width += diffX;
                            break;
                        case ResizeDirection.Bottom:
                            this.Height += diffY;
                            break;
                        case ResizeDirection.BottomRight:
                            this.Width += diffX;
                            this.Height += diffY;
                            break;
                    }

                    clickPosition = currentPosition;
                }
            }
        }

        private void Window_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (resizeDirection != ResizeDirection.None)
            {
                this.ReleaseMouseCapture();

                if (this.Width == this.MinWidth)
                    this.Width += 1;

                if (this.Height == this.MinHeight)
                    this.Height += 1;

                resizeDirection = ResizeDirection.None;
            }
        }

        private ResizeDirection GetResizeDirection(System.Windows.Point point)
        {
            int resizeBorder = 6; // Размер границы для изменения размера

            if (!(point.X > this.ActualWidth) && !(point.Y > this.ActualHeight))
            {
                if (point.X > this.ActualWidth - resizeBorder && point.Y > this.ActualHeight - resizeBorder) return ResizeDirection.BottomRight;

                if (point.X > this.ActualWidth - resizeBorder) return ResizeDirection.Right;
                if (point.Y > this.ActualHeight - resizeBorder) return ResizeDirection.Bottom;
            }

            return ResizeDirection.None;
        }

        private Cursor GetResizeCursor(System.Windows.Point point)
        {
            int resizeBorder = 6;

            if (!(point.X > this.ActualWidth) && !(point.Y > this.ActualHeight))
            {
                if (point.X > this.ActualWidth - resizeBorder && point.Y > this.ActualHeight - resizeBorder) return Cursors.SizeNWSE;

                if (point.X > this.ActualWidth - resizeBorder) return Cursors.SizeWE;
                if (point.Y > this.ActualHeight - resizeBorder) return Cursors.SizeNS;
            }

            return Cursors.Arrow;
        }

        #endregion


        public MainWindow()
        {
            InitializeComponent();

            playerControl = new PlayerControl();

            currentButton = btnAlbum;

            //this.MaxWidth = SystemParameters.WorkArea.Width;
            //this.MaxHeight = SystemParameters.WorkArea.Height;

            WindowInteropHelper windowInteropHelper = new WindowInteropHelper(this);
            Screen currentScreen = Screen.FromHandle(windowInteropHelper.Handle);

            //this.MaxWidth = currentScreen.WorkingArea.Width;
            //this.MaxHeight = currentScreen.WorkingArea.Height;

            this.MinWidth = 780;
            this.MinHeight = 550;

            currentWindowWidth = this.Width;
            currentWindowHeight = this.Height;

            mediaPlayer = new System.Windows.Media.MediaPlayer();

            this.DataContext = playerControl.audioControl;

            //gridMain.RowDefinitions[1].Height = new GridLength(0, GridUnitType.Pixel);

            this.Loaded += (s, e) =>
            {
                this.MouseDown += Window_MouseDown;
                this.MouseMove += Window_MouseMove;
                this.MouseUp += Window_MouseUp;
            };

            tbMediaName.Visibility = Visibility.Hidden;
            tbArtistAlbum.Visibility = Visibility.Hidden;
            imgCurrentMedia.Visibility = Visibility.Hidden;

            tbCurrentMediaPosition.Visibility = Visibility.Hidden;
            tbMediaDuration.Visibility = Visibility.Hidden;

            volumeSlider.Value = playerControl.audioControl.mediaPlayer.Volume;
            currentVolume = volumeSlider.Value;

            btnBack.Visibility = Visibility.Collapsed;

            Equalizer.Visibility = Visibility.Collapsed;

            volumeSlider.Value = 1;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //playerControl.GetFilesList(@"C:\Create\Music\AC-DC\01 - Studio Albums\CD Non-Remastered");

            var context = new MediaPlayerContext();

            //Task.Delay(2500).ContinueWith(_ =>
            //{
            //    Dispatcher.Invoke(() => MessagePopup.Show("Оооооооооооооооооооооооооооооооооооооооочень длинное сообщение", 3000));
            //});

            //if (context.MainFolders.Count() > 0)
            //{
            //    playerControl.GetFilesList(context.MainFolders.First().Folder);

            //    playerControl.GetTrackList();
            //    playerControl.GetAlbums();
            //}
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
            this.MinHeight = 0;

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

        public async void AnimatePlayerHide()
        {
            TimeSpan animTime = TimeSpan.FromMilliseconds(120);

            CircleEase ease = new CircleEase { EasingMode = EasingMode.EaseIn };
            await AnimationControl.AnimateRowHeight(gridPlayerRowDef, 120, 0, animTime, ease);
        }

        public async void AnimatePlayerShow()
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
            await AnimationControl.AnimateColumnWidth(gridLeftZoneColDef, 64, 270, animTime, ease);
        }

        private async void brdLeftZone_MouseLeave(object sender, MouseEventArgs e)
        {
            TimeSpan animTime = TimeSpan.FromMilliseconds(120);

            CircleEase ease = new CircleEase { EasingMode = EasingMode.EaseIn };
            await AnimationControl.AnimateColumnWidth(gridLeftZoneColDef, 270, 64, animTime, ease);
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

                heightAnimation.Completed += (s, e) => this.MinHeight = 550;

                this.BeginAnimation(Window.HeightProperty, heightAnimation);

                isWindowHide = !isWindowHide;

                this.Height = currentWindowHeight;
            }
        }

        private async Task AnimateToMaximizedState()
        {
            //this.RenderTransformOrigin = new Point(0.5, 0.5);

            //this.Top = SystemParameters.WorkArea.Top;
            //this.Left = SystemParameters.WorkArea.Left;

            WindowInteropHelper windowInteropHelper = new WindowInteropHelper(this);
            Screen currentScreen = Screen.FromHandle(windowInteropHelper.Handle);
            var primaryScreen = Screen.PrimaryScreen;

            //this.Top = currentScreen.WpfWorkingArea.Top;
            //this.Left = currentScreen.WpfWorkingArea.Left;

            // Сохраняем текущие размеры окна
            double startWidth = this.Width;
            double startHeight = this.Height;

            //// Получаем максимальные размеры экрана
            //double maxWidth = SystemParameters.PrimaryScreenWidth;
            //double maxHeight = SystemParameters.PrimaryScreenHeight;

            // Получаем максимальные размеры экрана
            double maxWidth = currentScreen.WpfWorkingArea.Width;
            double maxHeight = currentScreen.WpfWorkingArea.Height;

            double deltaTop = currentScreen.WpfWorkingArea.Top;
            double deltaLeft = currentScreen.WpfWorkingArea.Left;

            double screenWidth = currentScreen.WpfWorkingArea.Width;
            double screenHeight = currentScreen.WpfWorkingArea.Height;

            double targetLeft = (screenWidth - this.ActualWidth) / 2;
            double targetTop = (screenHeight - this.ActualHeight) / 2;

            if (Screen.AllScreens.Count() > 0)
            {
                if (currentScreen.Bounds.Left < primaryScreen.Bounds.Left)
                {
                    // Монитор слева от основного
                    targetLeft -= primaryScreen.Bounds.Left - currentScreen.Bounds.Left;
                }
            }

            targetLeft -= deltaLeft;
            targetTop -= deltaTop;

            DoubleAnimation xPosAnimation = new DoubleAnimation()
            {
                To = targetLeft,
                Duration = new Duration(TimeSpan.FromMilliseconds(300)),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            DoubleAnimation yPosAnimation = new DoubleAnimation()
            {
                To = targetTop,
                Duration = xPosAnimation.Duration,
                EasingFunction = xPosAnimation.EasingFunction,
            };

            this.BeginAnimation(Window.LeftProperty, xPosAnimation);
            this.BeginAnimation(Window.TopProperty, yPosAnimation);

            await Task.Delay(300);

            double centerX = this.Left + (this.Width / 2);
            double centerY = this.Top + (this.Height / 2);

            // Создаем анимацию для ширины
            DoubleAnimation widthAnimation = new DoubleAnimation()
            {
                From = startWidth,
                To = maxWidth,
                Duration = new Duration(TimeSpan.FromMilliseconds(100)),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
            };

            DoubleAnimation leftAnimation = new DoubleAnimation
            {
                From = this.Left,
                To = centerX - (maxWidth / 2),
                Duration = widthAnimation.Duration,
                EasingFunction = widthAnimation.EasingFunction
            };


            DoubleAnimation heightAnimation = new DoubleAnimation()
            {
                From = startHeight,
                To = maxHeight,
                Duration = new Duration(TimeSpan.FromMilliseconds(100)),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
            };

            DoubleAnimation upAnimation = new DoubleAnimation
            {
                To = deltaTop,
                Duration = heightAnimation.Duration,
                EasingFunction = heightAnimation.EasingFunction
            };

            // Опционально: Устанавливаем состояние окна в Maximized после анимации
            widthAnimation.Completed += (s, a) =>
            {
                this.BeginAnimation(Window.HeightProperty, heightAnimation);
                this.BeginAnimation(Window.TopProperty, upAnimation);
            };

            heightAnimation.Completed += (s, a) => this.WindowState = WindowState.Normal;

            this.BeginAnimation(Window.WidthProperty, widthAnimation);
            this.BeginAnimation(Window.LeftProperty, leftAnimation);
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
            //FrameClass.homeFrame = mainFrame;
            //FrameClass.homeFrame.Navigate(new HomePage());

            FrameClass.albumFrame = mainFrame;
            FrameClass.albumFrame.Navigate(new AlbumPage());

            CheckButtonState(btnAlbum);
        }

        private void btnHome_Click(object sender, RoutedEventArgs e)
        {
            //FrameClass.homeFrame = mainFrame;
            //FrameClass.homeFrame.Navigate(new HomePage());

            //CheckButtonState(sender);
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

        private void btnRadio_Click(object sender, RoutedEventArgs e)
        {
            FrameClass.radioFrame = mainFrame;
            FrameClass.radioFrame.Navigate(new RadioPage());

            CheckButtonState(sender);
        }

        private void btnSettings_Click(object sender, RoutedEventArgs e)
        {
            FrameClass.settingsFrame = mainFrame;
            FrameClass.settingsFrame.Navigate(new SettingsPage());

            CheckButtonState(sender);
        }

        public void CheckButtonState(object sender)
        {
            Button btn = sender as Button;

            if (btn != null)
            {
                if (btn != currentButton)
                {
                    Border child = GTVisualTreeHelper.FindChild<Border>(currentButton, "brd" + currentButton.Name.Split(new string[] { "btn" }, StringSplitOptions.RemoveEmptyEntries).First());

                    child.Background = Brushes.Transparent;

                    child = GTVisualTreeHelper.FindChild<Border>(btn, "brd" + btn.Name.Split(new string[] { "btn" }, StringSplitOptions.RemoveEmptyEntries).First());

                    child.Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 100, 100));

                    currentButton = btn;
                }
            }
        }

        private void btnLeft_Enter(object sender, MouseEventArgs e)
        {
            Button btn = sender as Button;

            if (btn != null)
            {
                Border child = GTVisualTreeHelper.FindChild<Border>(btn, "brd" + btn.Name.Split(new string[] { "btn" }, StringSplitOptions.RemoveEmptyEntries).First());

                child.Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(80, 80, 80));
            }
        }

        private void btnLeft_Leave(object sender, MouseEventArgs e)
        {
            Button btn = sender as Button;

            if (btn != null)
            {
                if (btn != currentButton)
                {
                    Border child = GTVisualTreeHelper.FindChild<Border>(btn, "brd" + btn.Name.Split(new string[] { "btn" }, StringSplitOptions.RemoveEmptyEntries).First());

                    child.Background = Brushes.Transparent;
                }
                else
                {
                    Border child = GTVisualTreeHelper.FindChild<Border>(btn, "brd" + btn.Name.Split(new string[] { "btn" }, StringSplitOptions.RemoveEmptyEntries).First());

                    child.Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 100, 100));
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
            if (playerControl.CanPlayPreviousTrack)
            {
                BitmapImage img = new BitmapImage();
                img.BeginInit();
                img.UriSource = new Uri("\\Images\\play.png", UriKind.RelativeOrAbsolute);
                img.EndInit();
                imgPlay.Source = img;

                playerControl.PlayPreviousTrack();
            }
        }

        private void btnNextTrack_Click(object sender, RoutedEventArgs e)
        {
            if (playerControl.CanPlayNextTrack || playerControl.audioControl.CurrentRepeatStatus == AudioControl.RepeatType.RepeatAll)
            {
                BitmapImage img = new BitmapImage();
                img.BeginInit();
                img.UriSource = new Uri("\\Images\\play.png", UriKind.RelativeOrAbsolute);
                img.EndInit();
                imgPlay.Source = img;
                
                playerControl.PlayNextTrack();
            }
        }

        private void btnPlayPause_Click(object sender, RoutedEventArgs e)
        {
            if (playerControl != null)
                if (playerControl.CurrentPlayingMedia == PlayerControl.MediaType.Track)
                {
                    if (playerControl.audioControl.IsPlaying)
                    {
                        playerControl.PausePlayingTrack();

                        BitmapImage img = new BitmapImage();
                        img.BeginInit();
                        img.UriSource = new Uri("pack://application:,,,/Images/pause.png");
                        img.EndInit();
                        imgPlay.Source = img;
                    }
                    else
                    {
                        playerControl.ContinuePlayingTrack();

                        BitmapImage img = new BitmapImage();
                        img.BeginInit();
                        img.UriSource = new Uri("pack://application:,,,/Images/play.png");
                        img.EndInit();
                        imgPlay.Source = img;
                    }
                }
                else if (playerControl.CurrentPlayingMedia == PlayerControl.MediaType.Radio)
                {
                    if (playerControl.radioControl.IsPlaying)
                    {
                        playerControl.PausePlayingRadio();

                        BitmapImage img = new BitmapImage();
                        img.BeginInit();
                        img.UriSource = new Uri("pack://application:,,,/Images/pause.png");
                        img.EndInit();
                        imgPlay.Source = img;
                    }
                    else
                    {
                        playerControl.ContinuePlayingRadio();

                        BitmapImage img = new BitmapImage();
                        img.BeginInit();
                        img.UriSource = new Uri("pack://application:,,,/Images/play.png");
                        img.EndInit();
                        imgPlay.Source = img;
                    }
                }
        }

        private async void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            await using (var context = new MediaPlayerContext())
            {
                context.EqualizerCustomPresets.First().GainDB1 = playerControl.audioControl.presets.Last().GainDB1;
                context.EqualizerCustomPresets.First().GainDB2 = playerControl.audioControl.presets.Last().GainDB2;
                context.EqualizerCustomPresets.First().GainDB3 = playerControl.audioControl.presets.Last().GainDB3;
                context.EqualizerCustomPresets.First().GainDB4 = playerControl.audioControl.presets.Last().GainDB4;
                context.EqualizerCustomPresets.First().GainDB5 = playerControl.audioControl.presets.Last().GainDB5;
                context.EqualizerCustomPresets.First().GainDB6 = playerControl.audioControl.presets.Last().GainDB6;
                context.EqualizerCustomPresets.First().GainDB7 = playerControl.audioControl.presets.Last().GainDB7;
                context.EqualizerCustomPresets.First().GainDB8 = playerControl.audioControl.presets.Last().GainDB8;
                context.EqualizerCustomPresets.First().GainDB9 = playerControl.audioControl.presets.Last().GainDB9;

                context.SaveChanges();
            }

            playerControl.Close();
        }

        private void playerSlider_MouseDown(object sender, MouseButtonEventArgs e)
        {
            //playerControl.audioControl.StopUpdating();

            playerControl.audioControl.CurrentPosition = playerSlider.Value;
        }

        private void playerSliderFullscreen_MouseDown(object sender, MouseButtonEventArgs e)
        {
            //playerControl.audioControl.StopUpdating();

            playerControl.audioControl.CurrentPosition = playerSliderFullscreen.Value;
        }

        private void playerSlider_MouseUp(object sender, MouseButtonEventArgs e)
        {
            //if (Equalizer.IsEqualizerEnabled)
            //{
            //    if (playerSlider.Value != playerControl.audioControl.audioFile.CurrentTime.TotalMilliseconds)
            //    {
            //        if (playerSlider.Value > playerControl.audioControl.audioFile.CurrentTime.TotalMilliseconds)
            //            playerControl.audioControl.audioFile.CurrentTime += TimeSpan.FromMilliseconds(playerSlider.Value - playerControl.audioControl.audioFile.CurrentTime.TotalMilliseconds);
            //        else if (playerSlider.Value < playerControl.audioControl.audioFile.CurrentTime.TotalMilliseconds)
            //            playerControl.audioControl.audioFile.CurrentTime -= TimeSpan.FromMilliseconds(playerControl.audioControl.audioFile.CurrentTime.TotalMilliseconds - playerSlider.Value);

            //        playerControl.audioControl.StartUpdating();
            //    }
            //}
            //else
            //{
            //    if (playerSlider.Value != playerControl.audioControl.mediaPlayer.Position.TotalMilliseconds)
            //    {
            //        if (playerSlider.Value > playerControl.audioControl.mediaPlayer.Position.TotalMilliseconds)
            //            playerControl.audioControl.mediaPlayer.Position += TimeSpan.FromMilliseconds(playerSlider.Value - playerControl.audioControl.mediaPlayer.Position.TotalMilliseconds);
            //        else if (playerSlider.Value < playerControl.audioControl.mediaPlayer.Position.TotalMilliseconds)
            //            playerControl.audioControl.mediaPlayer.Position -= TimeSpan.FromMilliseconds(playerControl.audioControl.mediaPlayer.Position.TotalMilliseconds - playerSlider.Value);

            //        playerControl.audioControl.StartUpdating();
            //    }
            //}
        }

        private void playerSlider_DragStarted(object sender, System.Windows.Controls.Primitives.DragStartedEventArgs e)
        {
            //playerControl.audioControl.StopUpdating();
        }

        private void playerSlider_DragCompleted(object sender, System.Windows.Controls.Primitives.DragCompletedEventArgs e)
        {
            //if (Equalizer.IsEqualizerEnabled)
            //{
            //    if (playerSlider.Value != playerControl.audioControl.audioFile.CurrentTime.TotalMilliseconds)
            //    {
            //        if (playerSlider.Value > playerControl.audioControl.audioFile.CurrentTime.TotalMilliseconds)
            //            playerControl.audioControl.audioFile.CurrentTime += TimeSpan.FromMilliseconds(playerSlider.Value - playerControl.audioControl.audioFile.CurrentTime.TotalMilliseconds);
            //        else if (playerSlider.Value < playerControl.audioControl.audioFile.CurrentTime.TotalMilliseconds)
            //            playerControl.audioControl.audioFile.CurrentTime -= TimeSpan.FromMilliseconds(playerControl.audioControl.audioFile.CurrentTime.TotalMilliseconds - playerSlider.Value);

            //        playerControl.audioControl.StartUpdating();
            //    }
            //}
            //else
            //{
            //    if (playerSlider.Value != playerControl.audioControl.mediaPlayer.Position.TotalMilliseconds)
            //    {
            //        if (playerSlider.Value > playerControl.audioControl.mediaPlayer.Position.TotalMilliseconds)
            //            playerControl.audioControl.mediaPlayer.Position += TimeSpan.FromMilliseconds(playerSlider.Value - playerControl.audioControl.mediaPlayer.Position.TotalMilliseconds);
            //        else if (playerSlider.Value < playerControl.audioControl.mediaPlayer.Position.TotalMilliseconds)
            //            playerControl.audioControl.mediaPlayer.Position -= TimeSpan.FromMilliseconds(playerControl.audioControl.mediaPlayer.Position.TotalMilliseconds - playerSlider.Value);

            //        playerControl.audioControl.StartUpdating();
            //    }
            //}

            playerControl.audioControl.CurrentPosition = playerSlider.Value;
        }

        private void playerSliderFullscreen_DragCompleted(object sender, System.Windows.Controls.Primitives.DragCompletedEventArgs e)
        {
            playerControl.audioControl.CurrentPosition = playerSliderFullscreen.Value;
        }

        private void playerSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (playerSlider.Value == playerSlider.Maximum - 1)
                if (playerControl.CanPlayNextTrack != null)
                {
                    BitmapImage img = new BitmapImage();
                    img.BeginInit();
                    img.UriSource = new Uri("\\Images\\play.png", UriKind.RelativeOrAbsolute);
                    img.EndInit();
                    imgPlay.Source = img;

                    playerControl.PlayNextTrack();
                }
        }

        private void playerSliderFullscreen_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (playerSliderFullscreen.Value == playerSliderFullscreen.Maximum - 1)
                if (playerControl.CanPlayNextTrack != null)
                {
                    BitmapImage img = new BitmapImage();
                    img.BeginInit();
                    img.UriSource = new Uri("\\Images\\play.png", UriKind.RelativeOrAbsolute);
                    img.EndInit();
                    imgPlay.Source = img;

                    playerControl.PlayNextTrack();
                }
        }

        private void btnRepeat_Click(object sender, RoutedEventArgs e)
        {
            BitmapImage img = new BitmapImage();
            switch (playerControl.audioControl.CurrentRepeatStatus)
            {
                case AudioControl.RepeatType.RepeatOff:
                    playerControl.audioControl.CurrentRepeatStatus = AudioControl.RepeatType.RepeatOne;
                    img.BeginInit();
                    img.UriSource = new Uri("pack://application:,,,/Images/repeat_one.png");
                    img.EndInit();
                    imgRepeatButton.Source = img;
                    break;
                case AudioControl.RepeatType.RepeatOne:
                    playerControl.audioControl.CurrentRepeatStatus = AudioControl.RepeatType.RepeatAll;
                    img.BeginInit();
                    img.UriSource = new Uri("pack://application:,,,/Images/repeat.png");
                    img.EndInit();
                    imgRepeatButton.Source = img;
                    break;
                case AudioControl.RepeatType.RepeatAll:
                    playerControl.audioControl.CurrentRepeatStatus = AudioControl.RepeatType.RepeatOff;
                    img.BeginInit();
                    img.UriSource = new Uri("pack://application:,,,/Images/repeat_off.png");
                    img.EndInit();
                    imgRepeatButton.Source = img;
                    break;
            }
        }

        private void btnRandomOrder_Click(object sender, RoutedEventArgs e)
        {
            if (AudioLists.queue?.Count != 0 && AudioLists.queue != null)
            {
                ObservableCollection<Track> randomTracks = new ObservableCollection<Track>(AudioLists.queue);

                AudioLists.queue = new ObservableCollection<Track>(ShuffleTracks(randomTracks));

                MainWindow.playerControl.PlayTrack(AudioLists.queue.First());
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

        private void volumeSlider_MouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void volumeSlider_MouseUp(object sender, MouseButtonEventArgs e)
        {

        }

        private void volumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            BitmapImage img = new BitmapImage();

            if (volumeSlider.Value > 0.5)
            {
                img.BeginInit();
                img.UriSource = new Uri("pack://application:,,,/Images/volume_high.png");
                img.EndInit();
                imgVolumeButton.Source = img;
            }
            else if (volumeSlider.Value <= 0.5 && volumeSlider.Value > 0)
            {
                img.BeginInit();
                img.UriSource = new Uri("pack://application:,,,/Images/volume_low.png");
                img.EndInit();
                imgVolumeButton.Source = img;
            }
            else if (volumeSlider.Value == 0)
            {
                img.BeginInit();
                img.UriSource = new Uri("pack://application:,,,/Images/volume_off.png");
                img.EndInit();
                imgVolumeButton.Source = img;
            }

            if (playerControl.CurrentPlayingMedia == PlayerControl.MediaType.Track)
                if (playerControl.audioControl.UseEqualizer)
                    playerControl.audioControl.audioFile.Volume = (float)volumeSlider.Value;
                else
                    playerControl.audioControl.mediaPlayer.Volume = volumeSlider.Value;
            else if (playerControl.CurrentPlayingMedia == PlayerControl.MediaType.Radio)
                playerControl.radioControl.mediaPlayer.Volume = volumeSlider.Value;
        }

        private void volumeSlider_DragStarted(object sender, System.Windows.Controls.Primitives.DragStartedEventArgs e)
        {

        }

        private void volumeSlider_DragCompleted(object sender, System.Windows.Controls.Primitives.DragCompletedEventArgs e)
        {

        }

        private void btnVolume_Click(object sender, RoutedEventArgs e)
        {
            BitmapImage img = new BitmapImage();

            if (isVolumeOn)
            {
                if (playerControl.CurrentPlayingMedia == PlayerControl.MediaType.Track || playerControl.CurrentPlayingMedia == PlayerControl.MediaType.None)
                {
                    if (playerControl.audioControl.UseEqualizer)
                        playerControl.audioControl.audioFile.Volume = 0;
                    else
                        playerControl.audioControl.mediaPlayer.Volume = 0;
                    currentVolume = volumeSlider.Value;
                    volumeSlider.Value = 0;

                    img.BeginInit();
                    img.UriSource = new Uri("pack://application:,,,/Images/volume_off.png");
                    img.EndInit();
                    imgVolumeButton.Source = img;

                    isVolumeOn = false;
                }
                else if (playerControl.CurrentPlayingMedia == PlayerControl.MediaType.Radio)
                {
                    playerControl.radioControl.mediaPlayer.Volume = 0;
                    currentVolume = volumeSlider.Value;
                    volumeSlider.Value = 0;

                    img.BeginInit();
                    img.UriSource = new Uri("pack://application:,,,/Images/volume_off.png");
                    img.EndInit();
                    imgVolumeButton.Source = img;

                    isVolumeOn = false;
                }
            }
            else
            {
                if (playerControl.CurrentPlayingMedia == PlayerControl.MediaType.Track || playerControl.CurrentPlayingMedia == PlayerControl.MediaType.None)
                {
                    if (playerControl.audioControl.UseEqualizer)
                        playerControl.audioControl.audioFile.Volume = (float)currentVolume;
                    else
                        playerControl.audioControl.mediaPlayer.Volume = currentVolume;
                    volumeSlider.Value = currentVolume;

                    if (volumeSlider.Value > 0.5)
                    {
                        img.BeginInit();
                        img.UriSource = new Uri("pack://application:,,,/Images/volume_high.png");
                        img.EndInit();
                        imgVolumeButton.Source = img;
                    }
                    else if (volumeSlider.Value <= 0.5 && volumeSlider.Value > 0)
                    {
                        img.BeginInit();
                        img.UriSource = new Uri("pack://application:,,,/Images/volume_low.png");
                        img.EndInit();
                        imgVolumeButton.Source = img;
                    }

                    isVolumeOn = true;
                }
                else if (playerControl.CurrentPlayingMedia == PlayerControl.MediaType.Radio)
                {
                    playerControl.radioControl.mediaPlayer.Volume = currentVolume;
                    volumeSlider.Value = playerControl.radioControl.mediaPlayer.Volume;

                    if (volumeSlider.Value > 0.5)
                    {
                        img.BeginInit();
                        img.UriSource = new Uri("pack://application:,,,/Images/volume_high.png");
                        img.EndInit();
                        imgVolumeButton.Source = img;
                    }
                    else if (volumeSlider.Value <= 0.5 && volumeSlider.Value > 0)
                    {
                        img.BeginInit();
                        img.UriSource = new Uri("pack://application:,,,/Images/volume_low.png");
                        img.EndInit();
                        imgVolumeButton.Source = img;
                    }

                    isVolumeOn = true;
                }
            }
        }

        private void btnContextMenu_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            popupContextMenuMore.PlacementTarget = button;
            popupContextMenuMore.Placement = System.Windows.Controls.Primitives.PlacementMode.Center;
            //contextMenuMore.VerticalOffset = -80;
            popupContextMenuMore.VerticalOffset = -(popupContextMenuMore.ActualHeight * 2 + button.ActualHeight * 2);
            popupContextMenuMore.IsOpen = true;
        }

        private void btnAddTo_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Border button = sender as Border;
            subPopupContextMenuAddTo.PlacementTarget = button;
            subPopupContextMenuAddTo.Placement = System.Windows.Controls.Primitives.PlacementMode.Right;
            //contextMenuMore.VerticalOffset = -80;
            //subPopupContextMenuAddTo.VerticalOffset = -(popupContextMenuMore.ActualHeight / 2 + button.ActualHeight / 2);
            subPopupContextMenuAddTo.IsOpen = true;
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

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            mainFrame.GoBack();
        }

        private void mainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (mainFrame.Content is ParticularPlaylistPage || mainFrame.Content is ParticularAlbumPage)
            {
                btnBack.Visibility = Visibility.Visible;
            }
            else
            {
                btnBack.Visibility = Visibility.Collapsed;
            }
        }

        private void brdAddToQueue_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (playerControl.CurrentPlayingMedia == PlayerControl.MediaType.Track)
            {
                if (playerControl.audioControl.CurrentPlayingTrack != null)
                {
                    //if (AudioLists.queue.IndexOf(playerControl.audioControl.CurrentPlayingTrack) != 0)
                    //{
                    //    MessagePopup.Show($"Трек уже находится в очереди воспроизведения");
                    //}
                    //else
                    //{
                        AudioLists.queue.Add(playerControl.audioControl.CurrentPlayingTrack);

                        MessagePopup.Show($"Трек {playerControl.audioControl.CurrentPlayingTrack.TrackName} добавлен в очередь воспроизведения");
                    //}
                }
            }
        }

        private void brdAddToNewPlaylist_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (playerControl.CurrentPlayingMedia == PlayerControl.MediaType.Track)
            {
                if (playerControl.audioControl.CurrentPlayingTrack != null)
                {
                    FrameClass.playlistFrame = mainFrame;
                    FrameClass.playlistFrame.Navigate(new PlaylistPage(playerControl.audioControl.CurrentPlayingTrack));

                    CheckButtonState(btnPlaylist);
                }
            }
        }

        private void brdAddToParticularPlaylist_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (playerControl.CurrentPlayingMedia == PlayerControl.MediaType.Track)
            {
                var lbitem = (FrameworkElement)e.OriginalSource;
                Playlist playlist = (Playlist)lbitem.DataContext;

                if (playerControl.audioControl.CurrentPlayingTrack != null)
                {
                    using (var context = new MediaPlayerContext())
                    {
                        if (context.TracksInPlaylists.Any(t => t.PlaylistId == playlist.Id && t.TrackId == playerControl.audioControl.CurrentPlayingTrack.Id))
                        {
                            MessagePopup.Show($"Трек уже существует в плейлисте {playlist.Name}");
                        }
                        else
                        {
                            int lastPosition = 0;

                            if (context.TracksInPlaylists.Any(t => t.PlaylistId == playlist.Id))
                                lastPosition = context.TracksInPlaylists.Where(t => t.PlaylistId == playlist.Id).OrderBy(t => t.TrackPositionInPlaylist).Last().TrackPositionInPlaylist + 1;

                            context.TracksInPlaylists.Add(new TracksInPlaylist(playlist.Id, playerControl.audioControl.CurrentPlayingTrack.Id, lastPosition == 0 ? 1 : lastPosition));

                            context.SaveChanges();

                            MessagePopup.Show($"Трек {playerControl.audioControl.CurrentPlayingTrack.TrackName} добавлен в плейлист {playlist.Name}");
                        }
                    }
                }
            }
        }

        private void brdEqualizer_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            popupContextMenuMore.IsOpen = false;
            subPopupContextMenuAddTo.IsOpen = false;

            Equalizer.Visibility = Visibility.Visible;
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape && Equalizer.Visibility == Visibility.Visible)
            {
                Equalizer.Visibility = Visibility.Collapsed;
            }
        }

        private void imgCurrentMedia_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            brdFullScreenPlayer.Visibility = Visibility.Visible;
            playerControl.audioControl.IsFullscreenModeOn = true;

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
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            brdFullScreenPlayer.BeginAnimation(OpacityProperty, opacityAnim);
            brdFullScreenPlayer.RenderTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
        }

        private void btnHideFullScreen_Click(object sender, RoutedEventArgs e)
        {
            var opacityAnim = new DoubleAnimation
            {
                To = 0,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            var scaleAnim = new DoubleAnimation
            {
                To = 0,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            brdFullScreenPlayer.BeginAnimation(OpacityProperty, opacityAnim);
            brdFullScreenPlayer.RenderTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);

            opacityAnim.Completed += (s, e) => brdFullScreenPlayer.Visibility = Visibility.Collapsed;

            playerControl.audioControl.IsFullscreenModeOn = false;
        }

        private void imgCurrentMediaFullscrenn_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (sender is Image image && image.Clip is RectangleGeometry geometry)
            {
                geometry.Rect = new Rect(0, 0, image.ActualWidth, image.ActualHeight);
            }
        }
    }
}