using MediaPlayer.Classes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace MediaPlayer.Controls
{
    public class PlayerControl
    {
        public List<string>? files;
        public ObservableCollection<Track>? tracks;
        public ObservableCollection<RadioStation>? radioStations;
        public List<Album>? albums;
        private bool isPlaying;
        private Track? currentPlayingTrack;
        private RadioStation? currentRadioStation;

        DispatcherTimer timer;
        public DispatcherTimer timerSlider;

        public System.Windows.Media.MediaPlayer mediaPlayer;

        public bool IsPlaying { get { return isPlaying; } }

        public Track? CurrentPlayingTrack { get { return currentPlayingTrack; } }

        public RadioStation? CurrentPlayingRadio { get { return currentRadioStation; } }

        public Track? PreviousTrack { get
            {
                if (tracks != null)
                    if (!(tracks.IndexOf(currentPlayingTrack) - 1 <= -1))
                    {
                        return tracks[tracks.IndexOf(currentPlayingTrack) - 1];
                    }
                    else
                        return null;
                else
                    return null;
            } }

        public Track? NextTrack { get
            {
                if (tracks != null)
                    if (!(tracks.IndexOf(currentPlayingTrack) == tracks.Count - 1))
                    {
                        return tracks[tracks.IndexOf(currentPlayingTrack) + 1];
                    }
                    else
                        return null;
                else
                    return null;
            } }

        

        private CancellationTokenSource? _playbackTokenSource;


        public PlayerControl()
        {
            files = new List<string>();
            tracks = new ObservableCollection<Track>();
            radioStations = new ObservableCollection<RadioStation>();
            albums = new List<Album>();

            currentPlayingTrack = null;

            mediaPlayer = new System.Windows.Media.MediaPlayer();
            mediaPlayer.MediaEnded += MediaPlayer_MediaEnded;

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += timer_Tick;

            timerSlider = new DispatcherTimer();
            timerSlider.Interval = TimeSpan.FromMilliseconds(1);
            timerSlider.Tick += timerSlider_Tick;
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            if (mediaPlayer.Source != null)
            {
                if (mediaPlayer.NaturalDuration != Duration.Automatic)
                {
                    ((MainWindow)Application.Current.MainWindow).tbCurrentTrackPosition.Text = String.Format("{0}", mediaPlayer.Position.ToString(@"hh\:mm\:ss"), mediaPlayer.NaturalDuration.TimeSpan.ToString(@"hh\:mm\:ss"));
                    ((MainWindow)Application.Current.MainWindow).tbTrackDuration.Text = String.Format("{0}", mediaPlayer.NaturalDuration.TimeSpan.ToString(@"hh\:mm\:ss"));
                }
            }
            else
                MessageBox.Show("Трек не выбран");
        }

        private void timerSlider_Tick(object sender, EventArgs e)
        {
            if (mediaPlayer.Source != null)
            {
                if (isPlaying)
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = mediaPlayer.Position.TotalMilliseconds;
            }
            else
                MessageBox.Show("Трек не выбран");
        }

        public void GetAlbums()
        {
            albums = new List<Album>();

            List<string> albumsName = new List<string>();

            foreach (var file in files)
            {
                var audioFile = TagLib.File.Create(file);

                if (audioFile != null && (FileFormats.formats.IndexOf(audioFile.MimeType.Replace("taglib/", "")) != -1))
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
        }

        public void GetFilesList(string directoryPath)
        {
            List<string> files_temp = new List<string>();

            foreach (var file in GetFiles(directoryPath))
            {
                string file_format = file.Split(new char[] { '.' }, StringSplitOptions.RemoveEmptyEntries).Last();
                if (file_format == "mp3" ||
                    file_format == "m4a")
                {
                    files_temp.Add(file);
                }
            }

            files = files_temp;
        }

        public void GetTrackList()
        {
            tracks = new ObservableCollection<Track>();

            foreach (var file in files)
            {
                var audioFile = TagLib.File.Create(file);

                if (audioFile != null && (audioFile.MimeType == "taglib/mp3" || audioFile.MimeType == "taglib/m4a"))
                {
                    tracks.Add(new Track(audioFile.Tag.Title, string.Join("/", audioFile.Tag.Performers), audioFile.Tag.Album, audioFile.Tag.Year.ToString(), (audioFile.Tag.Genres.Length > 0 ? string.Join(", ", audioFile.Tag.Genres) : "Неизвестно"), String.Format("{0}", audioFile.Properties.Duration.ToString(@"mm\:ss")),
                        audioFile.Tag.Track, audioFile.Name));
                }
            }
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

        public async void StartUpdating()
        {
            _playbackTokenSource = new CancellationTokenSource();
            var token = _playbackTokenSource.Token;

            var trackPositionTask = Task.Run(() => UpdateTrackPositionAndDuration(token));

            var sliderTask = Task.Run(() => UpdateSlider(token));

            await Task.WhenAll(trackPositionTask, sliderTask);
        }

        public void StopUpdating()
        {
            _playbackTokenSource?.Cancel();
        }

        private void MediaPlayer_MediaEnded(object sender, EventArgs e)
        {
            if (NextTrack != null)
            {
                BitmapImage img = new BitmapImage();
                img.BeginInit();
                img.UriSource = new Uri("\\Images\\play.png", UriKind.RelativeOrAbsolute);
                img.EndInit();
                ((MainWindow)Application.Current.MainWindow).imgPlay.Source = img;

                PlayNextTrack();
            }
        }

        //public void StopUpdatingTrackPositionAndDuration()
        //{
        //    try
        //    {
        //        _timerCurrentTrackPositionTokenSource.Cancel();

        //        timerCurrentTrackPosition.Wait();
        //    }
        //    catch (AggregateException ae)
        //    {

        //    }
        //    finally
        //    {
        //        _timerCurrentTrackPositionTokenSource.Dispose();
        //    }
        //}

        //public async void StartUpdatingSliderValue(bool isWorking = true)
        //{
        //    while (isWorking)
        //    {
        //        UpdateSliderValue();

        //        await Task.Delay(1);
        //    }
        //}

        private async Task UpdateSlider(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                if (Application.Current != null)
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        if (mediaPlayer.Source != null)
                        {
                            if (isPlaying)
                            {
                                Application.Current.Dispatcher.Invoke(() =>
                                {
                                    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = mediaPlayer.Position.TotalMilliseconds;
                                });
                            }
                        }
                    });
                }

                await Task.Delay(100);
            }
        }

        private async Task UpdateTrackPositionAndDuration(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                if (Application.Current != null)
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        if (mediaPlayer.Source != null)
                        {
                            if (mediaPlayer.NaturalDuration != Duration.Automatic)
                            {
                                ((MainWindow)Application.Current.MainWindow).tbCurrentTrackPosition.Text = String.Format("{0}", mediaPlayer.Position.ToString(@"hh\:mm\:ss"), mediaPlayer.NaturalDuration.HasTimeSpan ? mediaPlayer.NaturalDuration.TimeSpan.ToString(@"hh\:mm\:ss") : "00:00:00");
                                ((MainWindow)Application.Current.MainWindow).tbTrackDuration.Text = String.Format("{0}", mediaPlayer.NaturalDuration.HasTimeSpan ? mediaPlayer.NaturalDuration.TimeSpan.ToString(@"hh\:mm\:ss") : "00:00:00");
                            }
                        }
                    });
                }

                await Task.Delay(100);
            }
        }

        //private void UpdateTrackPositionAndDurationUI()
        //{
        //    if (mediaPlayer.Source != null)
        //    {
        //        if (mediaPlayer.NaturalDuration != Duration.Automatic)
        //        {
        //            // Обновляем текстовые блоки. Вызов через Dispatcher, если не в UI потоке
        //            Application.Current.Dispatcher.Invoke(() =>
        //            {
        //                ((MainWindow)Application.Current.MainWindow).tbCurrentTrackPosition.Text = String.Format("{0}", mediaPlayer.Position.ToString(@"hh\:mm\:ss"), mediaPlayer.NaturalDuration.TimeSpan.ToString(@"hh\:mm\:ss"));
        //                ((MainWindow)Application.Current.MainWindow).tbTrackDuration.Text = String.Format("{0}", mediaPlayer.NaturalDuration.TimeSpan.ToString(@"hh\:mm\:ss"));
        //            });
        //        }
        //    }
        //}

        public void PlayTrack(Track track)
        {
            if (currentRadioStation != null)
            {
                mediaPlayer.Stop();
                mediaPlayer.Close();
                currentRadioStation = null;
            }

            if (currentPlayingTrack == null) {
                mediaPlayer.Open(new Uri(track.TrackPath));

                var audioFile = TagLib.File.Create(track.TrackPath);
                ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = audioFile.Properties.Duration.TotalMilliseconds;
                audioFile.Dispose();

                tracks[tracks.IndexOf(track)].IsPlaying = true;

                mediaPlayer.Play();
                StartUpdating();
                currentPlayingTrack = track;
                ((MainWindow)Application.Current.MainWindow).tbTrackName.Text = currentPlayingTrack.TrackName;
                ((MainWindow)Application.Current.MainWindow).tbTrackName.Visibility = Visibility.Visible;
                ((MainWindow)Application.Current.MainWindow).tbTrackAlbum.Text = currentPlayingTrack.Album;
                ((MainWindow)Application.Current.MainWindow).tbTrackAlbum.Visibility = Visibility.Visible;
                ((MainWindow)Application.Current.MainWindow).tbTrackArtist.Text = currentPlayingTrack.Artist;
                ((MainWindow)Application.Current.MainWindow).tbTrackArtist.Visibility = Visibility.Visible;

                AnimateMarqueeTextTrackName();
                AnimateMarqueeTextTrackAlbum();
                AnimateMarqueeTextTrackArtist();

                isPlaying = !isPlaying;
            }
            else
            {
                if (currentPlayingTrack != track)
                {
                    StopUpdating();
                    mediaPlayer.Stop();
                    mediaPlayer.Close();

                    tracks[tracks.IndexOf(currentPlayingTrack)].IsPlaying = false;

                    mediaPlayer.Open(new Uri(track.TrackPath));

                    var audioFile = TagLib.File.Create(track.TrackPath);
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = audioFile.Properties.Duration.TotalMilliseconds;
                    audioFile.Dispose();

                    tracks[tracks.IndexOf(track)].IsPlaying = true;

                    mediaPlayer.Play();
                    StartUpdating();
                    currentPlayingTrack = track;
                    ((MainWindow)Application.Current.MainWindow).tbTrackName.Text = currentPlayingTrack.TrackName;
                    ((MainWindow)Application.Current.MainWindow).tbTrackName.Visibility = Visibility.Visible;

                    AnimateMarqueeTextTrackName();
                    AnimateMarqueeTextTrackAlbum();
                    AnimateMarqueeTextTrackArtist();

                    if (!isPlaying)
                        isPlaying = !isPlaying;
                }
            }
        }

        public void PausePlayingTrack()
        {
            mediaPlayer.Pause();
            StopUpdating();
            isPlaying = !isPlaying;
        }

        public void ContinuePlayingTrack()
        {
            StartUpdating();
            mediaPlayer.Play();
            isPlaying = !isPlaying;
        }

        public void PlayPreviousTrack()
        {
            if (PreviousTrack != null)
            {
                ((MainWindow)Application.Current.MainWindow).tbCurrentTrackPosition.Text = "00:00:00";
                ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                PlayTrack(PreviousTrack);
            }
        }

        public void PlayNextTrack()
        {
            if (NextTrack != null)
            {
                ((MainWindow)Application.Current.MainWindow).tbCurrentTrackPosition.Text = "00:00:00";
                ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                PlayTrack(NextTrack);
            }
        }

        public void PlayRadio(RadioStation radio)
        {
            if (currentPlayingTrack != null)
            {
                mediaPlayer.Stop();
                mediaPlayer.Close();
                currentPlayingTrack = null;
            }

            if (currentRadioStation == null)
            {
                mediaPlayer.Open(new Uri(radio.RadioStationUrl));

                ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = 1;
                ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 1;

                radioStations[radioStations.IndexOf(radio)].IsPlaying = true;

                mediaPlayer.Play();
                currentRadioStation = radio;
                ((MainWindow)Application.Current.MainWindow).tbTrackName.Text = currentRadioStation.RadioStationName;
                ((MainWindow)Application.Current.MainWindow).tbTrackName.Visibility = Visibility.Visible;
                ((MainWindow)Application.Current.MainWindow).tbTrackAlbum.Visibility = Visibility.Hidden;
                ((MainWindow)Application.Current.MainWindow).tbTrackArtist.Visibility = Visibility.Hidden;
                
                AnimateMarqueeTextTrackName();

                isPlaying = !isPlaying;
            }
            else
            {
                if (currentRadioStation != radio)
                {
                    mediaPlayer.Stop();
                    mediaPlayer.Close();

                    foreach (var rs in radioStations)
                        if (rs.RadioStationUrl == currentRadioStation.RadioStationUrl)
                            rs.IsPlaying = false;

                    mediaPlayer.Open(new Uri(radio.RadioStationUrl));

                    ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = 1;
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 1;

                    radioStations[radioStations.IndexOf(radio)].IsPlaying = true;

                    mediaPlayer.Play();
                    currentRadioStation = radio;
                    ((MainWindow)Application.Current.MainWindow).tbTrackName.Text = currentRadioStation.RadioStationName;
                    ((MainWindow)Application.Current.MainWindow).tbTrackName.Visibility = Visibility.Visible;
                    ((MainWindow)Application.Current.MainWindow).tbTrackAlbum.Visibility = Visibility.Hidden;
                    ((MainWindow)Application.Current.MainWindow).tbTrackArtist.Visibility = Visibility.Hidden;

                    AnimateMarqueeTextTrackName();

                    if (!isPlaying)
                        isPlaying = !isPlaying;
                }
            }
        }

        public void PausePlayingRadio()
        {
            mediaPlayer.Pause();
            isPlaying = !isPlaying;
        }

        public void ContinuePlayingRadio()
        {
            mediaPlayer.Play();
            isPlaying = !isPlaying;
        }

        public void Close()
        {
            StopUpdating();
            mediaPlayer.Stop();
            mediaPlayer.Close();
        }

        private void AnimateMarqueeTextTrackName()
        {
            double maxOffset = ((MainWindow)Application.Current.MainWindow).trackNameScrollViewer.ActualWidth - 250;

            if (maxOffset <= 0)
            {
                DoubleAnimation animationLeft = new DoubleAnimation
                {
                    From = 5,
                    To = -((MainWindow)Application.Current.MainWindow).tbTrackName.ActualWidth - 20,
                    Duration = TimeSpan.FromSeconds(4),
                    BeginTime = TimeSpan.FromSeconds(2)
                };

                DoubleAnimation animationRight = new DoubleAnimation
                {
                    From = -((MainWindow)Application.Current.MainWindow).tbTrackName.ActualWidth - 20,
                    To = 5,
                    Duration = TimeSpan.FromSeconds(4),
                    BeginTime = TimeSpan.FromSeconds(2)
                };

                animationLeft.Completed += (s, e) =>
                {
                    ((MainWindow)Application.Current.MainWindow).textTranslateTrackName.X = -((MainWindow)Application.Current.MainWindow).tbTrackName.ActualWidth - 20;
                    ((MainWindow)Application.Current.MainWindow).textTranslateTrackName.BeginAnimation(TranslateTransform.XProperty, animationRight);
                };

                animationRight.Completed += (s, e) =>
                {
                    ((MainWindow)Application.Current.MainWindow).textTranslateTrackName.X = 5;
                    ((MainWindow)Application.Current.MainWindow).textTranslateTrackName.BeginAnimation(TranslateTransform.XProperty, animationLeft);
                };

                ((MainWindow)Application.Current.MainWindow).textTranslateTrackName.BeginAnimation(TranslateTransform.XProperty, animationLeft);

            }
        }

        private void AnimateMarqueeTextTrackAlbum()
        {
            double maxOffset = ((MainWindow)Application.Current.MainWindow).trackAlbumScrollViewer.ActualWidth - 250;

            if (maxOffset <= 0)
            {
                DoubleAnimation animationLeft = new DoubleAnimation
                {
                    From = 5,
                    To = -((MainWindow)Application.Current.MainWindow).tbTrackName.ActualWidth - 20,
                    Duration = TimeSpan.FromSeconds(4),
                    BeginTime = TimeSpan.FromSeconds(2)
                };

                DoubleAnimation animationRight = new DoubleAnimation
                {
                    From = -((MainWindow)Application.Current.MainWindow).tbTrackName.ActualWidth - 20,
                    To = 5,
                    Duration = TimeSpan.FromSeconds(4),
                    BeginTime = TimeSpan.FromSeconds(2)
                };

                animationLeft.Completed += (s, e) =>
                {
                    ((MainWindow)Application.Current.MainWindow).textTranslateTrackAlbum.X = -((MainWindow)Application.Current.MainWindow).tbTrackName.ActualWidth - 20;
                    ((MainWindow)Application.Current.MainWindow).textTranslateTrackAlbum.BeginAnimation(TranslateTransform.XProperty, animationRight);
                };

                animationRight.Completed += (s, e) =>
                {
                    ((MainWindow)Application.Current.MainWindow).textTranslateTrackAlbum.X = 5;
                    ((MainWindow)Application.Current.MainWindow).textTranslateTrackAlbum.BeginAnimation(TranslateTransform.XProperty, animationLeft);
                };

                ((MainWindow)Application.Current.MainWindow).textTranslateTrackAlbum.BeginAnimation(TranslateTransform.XProperty, animationLeft);

            }
        }

        private void AnimateMarqueeTextTrackArtist()
        {
            double maxOffset = ((MainWindow)Application.Current.MainWindow).trackArtistScrollViewer.ActualWidth - 250;

            if (maxOffset <= 0)
            {
                DoubleAnimation animationLeft = new DoubleAnimation
                {
                    From = 5,
                    To = -((MainWindow)Application.Current.MainWindow).tbTrackName.ActualWidth - 20,
                    Duration = TimeSpan.FromSeconds(4),
                    BeginTime = TimeSpan.FromSeconds(2)
                };

                DoubleAnimation animationRight = new DoubleAnimation
                {
                    From = -((MainWindow)Application.Current.MainWindow).tbTrackName.ActualWidth - 20,
                    To = 5,
                    Duration = TimeSpan.FromSeconds(4),
                    BeginTime = TimeSpan.FromSeconds(2)
                };

                animationLeft.Completed += (s, e) =>
                {
                    ((MainWindow)Application.Current.MainWindow).textTranslateTrackArtist.X = -((MainWindow)Application.Current.MainWindow).tbTrackName.ActualWidth - 20;
                    ((MainWindow)Application.Current.MainWindow).textTranslateTrackArtist.BeginAnimation(TranslateTransform.XProperty, animationRight);
                };

                animationRight.Completed += (s, e) =>
                {
                    ((MainWindow)Application.Current.MainWindow).textTranslateTrackArtist.X = 5;
                    ((MainWindow)Application.Current.MainWindow).textTranslateTrackArtist.BeginAnimation(TranslateTransform.XProperty, animationLeft);
                };

                ((MainWindow)Application.Current.MainWindow).textTranslateTrackArtist.BeginAnimation(TranslateTransform.XProperty, animationLeft);

            }
        }
    }
}
