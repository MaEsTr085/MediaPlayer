using MediaPlayer.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace MediaPlayer.Controls
{
    public class PlayerControl
    {
        public List<string>? files;
        public List<Track>? tracks;
        private bool isPlaying;
        private Track? currentPlayingTrack;

        DispatcherTimer timer;
        public DispatcherTimer timerSlider;

        public System.Windows.Media.MediaPlayer mediaPlayer;

        public bool IsPlaying { get { return isPlaying; } }

        public Track? CurrentPlayingTrack { get { return currentPlayingTrack; } }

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
                    if (!(tracks.IndexOf(currentPlayingTrack) + 1 <= -1))
                    {
                        return tracks[tracks.IndexOf(currentPlayingTrack) + 1];
                    }
                    else
                        return null;
                else
                    return null;
            } }

        public PlayerControl()
        {
            files = new List<string>();
            tracks = new List<Track>();

            currentPlayingTrack = null;

            mediaPlayer = new System.Windows.Media.MediaPlayer();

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
            tracks = new List<Track>();

            foreach (var file in files)
            {
                var audioFile = TagLib.File.Create(file);

                if (audioFile != null && (audioFile.MimeType == "taglib/mp3" || audioFile.MimeType == "taglib/m4a"))
                {
                    tracks.Add(new Track(audioFile.Tag.Title, string.Join("/", audioFile.Tag.Performers), audioFile.Tag.Album, audioFile.Tag.Year.ToString(), (audioFile.Tag.Genres.Length > 0 ? string.Join(", ", audioFile.Tag.Genres) : "Неизвестно"), String.Format("{0}", audioFile.Properties.Duration.ToString(@"mm\:ss")),
                        audioFile.Name));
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

        public async void StartUpdatingTrackPositionAndDuration(bool isWorking = true)
        {
            while (isWorking)
            {
                UpdateTrackPositionAndDuration();

                await Task.Delay(1);
            }
        }

        public async void StartUpdatingSliderValue(bool isWorking = true)
        {
            while (isWorking)
            {
                UpdateSliderValue();

                await Task.Delay(1);
            }
        }

        private void UpdateSliderValue()
        {
            if (mediaPlayer.Source != null)
            {
                if (isPlaying)
                {
                    // Обновление слайдера через Dispatcher
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        ((MainWindow)Application.Current.MainWindow).playerSlider.Value = mediaPlayer.Position.TotalMilliseconds;
                    });
                }
            }
            else
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    MessageBox.Show("Трек не выбран");
                });
            }
        }

        private void UpdateTrackPositionAndDuration()
        {
            if (mediaPlayer.Source != null)
            {
                if (mediaPlayer.NaturalDuration != Duration.Automatic)
                {
                    // Обновляем текстовые блоки. Вызов через Dispatcher, если не в UI потоке
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        ((MainWindow)Application.Current.MainWindow).tbCurrentTrackPosition.Text = String.Format("{0}", mediaPlayer.Position.ToString(@"hh\:mm\:ss"), mediaPlayer.NaturalDuration.TimeSpan.ToString(@"hh\:mm\:ss"));
                        ((MainWindow)Application.Current.MainWindow).tbTrackDuration.Text = String.Format("{0}", mediaPlayer.NaturalDuration.TimeSpan.ToString(@"hh\:mm\:ss"));
                    });
                }
            }
            else
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    MessageBox.Show("Трек не выбран");
                });
            }
        }

        public void PlayTrack(Track track)
        {
            //if (AlbumPage.currentSelectedTrack != currentPlayingTrack)
            //{
            //    timer.Stop();
            //    timerSlider.Stop();
            //    mediaPlayer.Stop();
            //    mediaPlayer.Close();

            //    mediaPlayer.Open(new Uri(AlbumPage.currentSelectedTrack.TrackPath));

            //    var audioFile = TagLib.File.Create(AlbumPage.currentSelectedTrack.TrackPath);
            //    playerSlider.Maximum = audioFile.Properties.Duration.TotalMilliseconds;
            //    audioFile.Dispose();

            //    timer.Start();
            //    timerSlider.Start();
            //}

            //if (!isPlaying)
            //{
            //    if (playerSlider.Value > mediaPlayer.Position.TotalMilliseconds)
            //        mediaPlayer.Position += TimeSpan.FromMilliseconds(playerSlider.Value - mediaPlayer.Position.TotalMilliseconds);
            //    else if (playerSlider.Value < mediaPlayer.Position.TotalMilliseconds)
            //        mediaPlayer.Position -= TimeSpan.FromMilliseconds(mediaPlayer.Position.TotalMilliseconds - playerSlider.Value);

            //    mediaPlayer.Play();
            //    timerSlider.Start();
            //    tbTrackName.Text = AlbumPage.currentSelectedTrack.TrackName;
            //    tbTrackName.Visibility = Visibility.Visible;
            //    BitmapImage img = new BitmapImage();
            //    img.BeginInit();
            //    img.UriSource = new Uri("\\Images\\play.png", UriKind.RelativeOrAbsolute);
            //    img.EndInit();
            //    imgPlay.Source = img;
            //    currentPlayingTrack = AlbumPage.currentSelectedTrack;
            //    isPlaying = !isPlaying;
            //}
            //else
            //{
            //    mediaPlayer.Pause();
            //    timerSlider.Stop();
            //    BitmapImage img = new BitmapImage();
            //    img.BeginInit();
            //    img.UriSource = new Uri("\\Images\\pause.png", UriKind.RelativeOrAbsolute);
            //    img.EndInit();
            //    imgPlay.Source = img;
            //    currentPlayingTrack = AlbumPage.currentSelectedTrack;
            //    isPlaying = !isPlaying;
            //}

            if (currentPlayingTrack == null) {
                mediaPlayer.Open(new Uri(track.TrackPath));

                var audioFile = TagLib.File.Create(track.TrackPath);
                ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = audioFile.Properties.Duration.TotalMilliseconds;
                audioFile.Dispose();

                mediaPlayer.Play();
                StartUpdatingTrackPositionAndDuration();
                StartUpdatingSliderValue();
                currentPlayingTrack = track;
                ((MainWindow)Application.Current.MainWindow).tbTrackName.Text = currentPlayingTrack.TrackName;
                ((MainWindow)Application.Current.MainWindow).tbTrackName.Visibility = Visibility.Visible;
                isPlaying = !isPlaying;
            }
            else
            {
                if (currentPlayingTrack != track)
                {
                    StartUpdatingTrackPositionAndDuration(false);
                    StartUpdatingSliderValue(false);
                    mediaPlayer.Stop();
                    mediaPlayer.Close();

                    mediaPlayer.Open(new Uri(track.TrackPath));

                    var audioFile = TagLib.File.Create(track.TrackPath);
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = audioFile.Properties.Duration.TotalMilliseconds;
                    audioFile.Dispose();

                    mediaPlayer.Play();
                    StartUpdatingTrackPositionAndDuration();
                    StartUpdatingSliderValue();
                    currentPlayingTrack = track;
                    ((MainWindow)Application.Current.MainWindow).tbTrackName.Text = currentPlayingTrack.TrackName;
                    ((MainWindow)Application.Current.MainWindow).tbTrackName.Visibility = Visibility.Visible;
                    if (!isPlaying)
                        isPlaying = !isPlaying;
                }
            }
        }

        public void PausePlayingTrack()
        {
            mediaPlayer.Pause();
            StartUpdatingTrackPositionAndDuration(false);
            StartUpdatingSliderValue(false);
            isPlaying = !isPlaying;
        }

        public void ContinuePlayingTrack()
        {
            StartUpdatingTrackPositionAndDuration();
            StartUpdatingSliderValue();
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

        public void Close()
        {
            StartUpdatingTrackPositionAndDuration(false);
            StartUpdatingSliderValue(false);
            mediaPlayer.Stop();
            mediaPlayer.Close();
        }
    }
}
