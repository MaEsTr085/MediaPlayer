using MediaPlayer.Containers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows;
using MediaPlayer.Classes;
using MediaPlayer.Model;
using System.IO;
using MediaPlayer.UserControls;
using NAudio.Wave;
using System.ComponentModel;
using TagLib.Mpeg;
using System.Windows.Threading;
using Microsoft.EntityFrameworkCore.Metadata;
using System.DirectoryServices.ActiveDirectory;

namespace MediaPlayer.Controls
{
    public class AudioControl : MediaControl, IDisposable, INotifyPropertyChanged
    {
        public WaveOutEvent outputDevice;
        public AudioFileReader audioFile;

        private Track? currentPlayingTrack;

        private EqualizerControl equalizer;

        EqualizerBand[] bands;

        public Track? CurrentPlayingTrack { get { return currentPlayingTrack; } }

        public Track? PreviousTrack
        {
            get
            {
                if (AudioLists.queue != null && AudioLists.queue.Count != 0)
                    if (!(AudioLists.queue.IndexOf(currentPlayingTrack) - 1 <= -1))
                    {
                        return AudioLists.queue[AudioLists.queue.IndexOf(currentPlayingTrack) - 1];
                    }
                    else
                        return null;
                else
                    return null;
            }
        }

        public Track? NextTrack
        {
            get
            {
                if (AudioLists.queue != null && AudioLists.queue.Count != 0)
                    if (!(AudioLists.queue.IndexOf(currentPlayingTrack) == AudioLists.queue.Count - 1))
                    {
                        return AudioLists.queue[AudioLists.queue.IndexOf(currentPlayingTrack) + 1];
                    }
                    else
                        return null;
                else
                    return null;
            }
        }

        private bool useEqualizer = false;
        private double currentPosition;
        private double totalDuration;
        private bool doNextTrack = true;
        private readonly object audioLock = new object();

        public bool UseEqualizer 
        { 
            get
            {
                return useEqualizer;
            }
            set
            {
                useEqualizer = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(UseEqualizer)));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public double CurrentPosition
        {
            get => currentPosition;
            set
            {
                if (Math.Abs(currentPosition - value) > 0.1)
                {
                    currentPosition = value;
                    UpdateSourcePosition();
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentPosition)));
                }
            }
        }

        public double TotalDuration
        {
            get => totalDuration;
            private set
            {
                totalDuration = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TotalDuration)));
            }
        }

        private readonly DispatcherTimer positionUpdateTimer = new DispatcherTimer();

        private RepeatType currentRepeatStatus;

        public enum RepeatType
        {
            RepeatOff,
            RepeatOne,
            RepeatAll
        }

        public RepeatType CurrentRepeatStatus { get; set; }

        public AudioControl() : base()
        {
            outputDevice = new WaveOutEvent
            {
                DesiredLatency = 250,
                NumberOfBuffers = 4
            };

            currentPlayingTrack = null;
            currentRepeatStatus = RepeatType.RepeatOff;

            mediaPlayer.MediaEnded += MediaPlayer_MediaEnded;

            mediaPlayer.MediaOpened += (s, e) => UpdateTotalDuration();

            //frequencies = new float[] { 60, 170, 310, 600, 1000, 3000, 6000, 12000, 16000 };

            bands = new[]
            {
                new EqualizerBand { Frequency = 60f, Bandwidth = 1.0f, GainDB = 0 },
                new EqualizerBand { Frequency = 170f, Bandwidth = 1.0f, GainDB = 0 },
                new EqualizerBand { Frequency = 310f, Bandwidth = 1.0f, GainDB = 0 },
                new EqualizerBand { Frequency = 600f, Bandwidth = 1.0f, GainDB = 0 },
                new EqualizerBand { Frequency = 1000f, Bandwidth = 1.0f, GainDB = 0 },
                new EqualizerBand { Frequency = 3000f, Bandwidth = 1.0f, GainDB = 0 },
                new EqualizerBand { Frequency = 6000f, Bandwidth = 1.0f, GainDB = 0 },
                new EqualizerBand { Frequency = 12000f, Bandwidth = 1.0f, GainDB = 0 },
                new EqualizerBand { Frequency = 16000f, Bandwidth = 1.0f, GainDB = 0 }
            };

            positionUpdateTimer.Interval = TimeSpan.FromSeconds(1);
            positionUpdateTimer.Tick += (s, e) => UpdateFromSource();
            positionUpdateTimer.Start();
        }

        private void UpdateSourcePosition()
        {
            var time = TimeSpan.FromSeconds(CurrentPosition);

            if (useEqualizer && audioFile != null)
            {
                audioFile.CurrentTime = time;
            }
            else if (mediaPlayer != null)
            {
                mediaPlayer.Position = time;
            }
        }

        private void UpdateTotalDuration()
        {
            TotalDuration = useEqualizer
                ? (audioFile?.TotalTime.TotalSeconds ?? 0)
                : (mediaPlayer.NaturalDuration.HasTimeSpan
                    ? mediaPlayer.NaturalDuration.TimeSpan.TotalSeconds
                    : 0);

            Application.Current.Dispatcher.Invoke(new Action(() =>
            {
                ((MainWindow)Application.Current.MainWindow).tbMediaDuration.Text = String.Format("{0}", TimeSpan.FromSeconds(TotalDuration).ToString(@"hh\:mm\:ss"));
                ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = TotalDuration;
            }));
        }

        public void UpdateFromSource()
        {
            //CurrentPosition = useEqualizer
            //    ? (audioFile?.CurrentTime.TotalSeconds ?? 0)
            //    : (mediaPlayer?.Position.TotalSeconds ?? 0);

            //Application.Current.Dispatcher.Invoke(new Action(() =>
            //{
            //    ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = String.Format("{0}", TimeSpan.FromSeconds(CurrentPosition).ToString(@"hh\:mm\:ss"), TimeSpan.FromSeconds(TotalDuration).ToString(@"hh\:mm\:ss"));
            //    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = CurrentPosition;
            //}));

            try
            {
                //if (outputDevice?.PlaybackState != PlaybackState.Playing) return;

                var newPos = useEqualizer
                    ? audioFile?.CurrentTime.TotalSeconds ?? 0
                    : mediaPlayer?.Position.TotalSeconds ?? 0;

                if (Math.Abs(currentPosition - newPos) > 0.1)
                {
                    Application.Current.Dispatcher.InvokeAsync(() =>
                    {
                        currentPosition = newPos;
                        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentPosition)));

                        ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = String.Format("{0}", TimeSpan.FromSeconds(CurrentPosition).ToString(@"hh\:mm\:ss"), TimeSpan.FromSeconds(TotalDuration).ToString(@"hh\:mm\:ss"));
                        ((MainWindow)Application.Current.MainWindow).playerSlider.Value = CurrentPosition;
                    });
                }
            }
            catch { /* Игнорируем ошибки */ }
        }

        public void ToggleEqualizer(bool useEqualizer)
        {
            if (useEqualizer == this.useEqualizer) return;

            if (useEqualizer && mediaPlayer != null)
            {
                outputDevice.PlaybackStopped += OnPlaybackStopped;
                audioFile = new AudioFileReader(mediaPlayer.Source.ToString());
                audioFile.CurrentTime = mediaPlayer.Position;
                audioFile.Volume = (float)mediaPlayer.Volume;
                equalizer = new EqualizerControl(audioFile, bands);

                mediaPlayer.Stop();

                outputDevice.Init(equalizer);
                outputDevice.Play();
            }
            else if (!useEqualizer && audioFile != null)
            {
                doNextTrack = false;
                mediaPlayer.Open(new Uri(audioFile.FileName));
                mediaPlayer.Position = audioFile.CurrentTime;
                mediaPlayer.Volume = audioFile.Volume;

                outputDevice.PlaybackStopped -= OnPlaybackStopped;
                outputDevice.Stop();
                outputDevice.Dispose();

                outputDevice = new WaveOutEvent
                {
                    DesiredLatency = 250,
                    NumberOfBuffers = 4
                };

                doNextTrack = true;

                mediaPlayer.Play();
            }

            this.useEqualizer = useEqualizer;

            UpdateTotalDuration();
        }

        private void MediaPlayer_MediaEnded(object sender, EventArgs e)
        {
            PlayNext();
        }

        private void OnPlaybackStopped(object sender, StoppedEventArgs e)
        {
            if (doNextTrack && e.Exception == null)
            {
                PlayNext();
            }
        }

        private void PlayNext()
        {
            if (NextTrack is not null)
            {
                BitmapImage img = new BitmapImage();
                img.BeginInit();
                img.UriSource = new Uri("\\Images\\play.png", UriKind.RelativeOrAbsolute);
                img.EndInit();
                ((MainWindow)Application.Current.MainWindow).imgPlay.Source = img;

                PlayNextTrack();
            }
        }

        public void PlayTrack(Track track)
        {
            if (useEqualizer)
            {
                PlayTrackWithEqualizer(track);
            }
            else
            {
                PlayTrackWithoutEqualizer(track);
            }
        }

        private void PlayTrackWithEqualizer(Track track)
        {
            mediaPlayer?.Stop();

            if (currentPlayingTrack == null)
            {
                outputDevice.PlaybackStopped += OnPlaybackStopped;

                this.audioFile = new AudioFileReader(track.TrackPath);
                this.audioFile.Volume = (float)((MainWindow)Application.Current.MainWindow).volumeSlider.Value;
                equalizer = new EqualizerControl(this.audioFile, this.bands);
                outputDevice.Init(equalizer);

                UpdateTotalDuration();
                ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = TotalDuration;

                UpdateUI(track);

                isPlaying = !isPlaying;

                this.useEqualizer = true;
            }
            else
            {
                if (currentPlayingTrack != track)
                {
                    //StopUpdating();
                    outputDevice?.Stop();
                    outputDevice?.Dispose();

                    outputDevice = new WaveOutEvent
                    {
                        DesiredLatency = 250,
                        NumberOfBuffers = 4
                    };

                    var oldFile = audioFile;
                    Task.Run(() => oldFile?.Dispose());

                    try
                    {
                        AudioLists.queue[AudioLists.queue.IndexOf(currentPlayingTrack)].IsPlaying = false;
                    }
                    catch { }

                    outputDevice.PlaybackStopped += OnPlaybackStopped;

                    this.audioFile = new AudioFileReader(track.TrackPath);
                    this.audioFile.Volume = (float)((MainWindow)Application.Current.MainWindow).volumeSlider.Value;
                    equalizer = new EqualizerControl(this.audioFile, this.bands);
                    outputDevice.Init(equalizer);

                    UpdateTotalDuration();
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = TotalDuration;
                    audioFile.Dispose();

                    UpdateUI(track);

                    if (!isPlaying)
                        isPlaying = !isPlaying;
                }
            }
        }

        private void PlayTrackWithoutEqualizer(Track track)
        {
            outputDevice?.Stop();

            if (currentPlayingTrack == null)
            {
                mediaPlayer.Open(new Uri(track.TrackPath));
                mediaPlayer.Volume = ((MainWindow)Application.Current.MainWindow).volumeSlider.Value;

                UpdateTotalDuration();
                var audioFile = TagLib.File.Create(track.TrackPath);
                ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = audioFile.Properties.Duration.TotalMilliseconds;
                audioFile.Dispose();

                UpdateUI(track);

                isPlaying = !isPlaying;
            }
            else
            {
                if (currentPlayingTrack != track)
                {
                    //StopUpdating();
                    mediaPlayer.Stop();

                    try
                    {
                        AudioLists.queue[AudioLists.queue.IndexOf(currentPlayingTrack)].IsPlaying = false;
                    }
                    catch { }

                    mediaPlayer.Open(new Uri(track.TrackPath));
                    mediaPlayer.Volume = ((MainWindow)Application.Current.MainWindow).volumeSlider.Value;

                    UpdateTotalDuration();
                    var audioFile = TagLib.File.Create(track.TrackPath);
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = audioFile.Properties.Duration.TotalMilliseconds;
                    audioFile.Dispose();

                    UpdateUI(track);

                    if (!isPlaying)
                        isPlaying = !isPlaying;
                }
            }
        }

        private void UpdateUI(Track track)
        {
            AudioLists.queue[AudioLists.queue.IndexOf(track)].IsPlaying = true;

            Play();
            //StartUpdating();
            currentPlayingTrack = track;
            ((MainWindow)Application.Current.MainWindow).tbMediaName.Text = currentPlayingTrack.TrackName;
            ((MainWindow)Application.Current.MainWindow).tbMediaName.Visibility = Visibility.Visible;
            ((MainWindow)Application.Current.MainWindow).tbArtistAlbum.Text = currentPlayingTrack.Artist + " | " + currentPlayingTrack.Album;
            ((MainWindow)Application.Current.MainWindow).tbArtistAlbum.Visibility = Visibility.Visible;
            ((MainWindow)Application.Current.MainWindow).imgCurrentMedia.Visibility = Visibility.Visible;

            ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Visibility = Visibility.Visible;
            ((MainWindow)Application.Current.MainWindow).tbMediaDuration.Visibility = Visibility.Visible;

            if (AudioLists.albums.FirstOrDefault(a => a.Name == currentPlayingTrack.Album).AlbumImage != null)
                ((MainWindow)Application.Current.MainWindow).imgCurrentMedia.Source = AudioLists.albums.FirstOrDefault(a => a.Name == currentPlayingTrack.Album).AlbumImage;
            else
                ((MainWindow)Application.Current.MainWindow).imgCurrentMedia.Source = new BitmapImage(new Uri("pack://application:,,,/Images/blank_cover.png"));
        }

        public void EnableEqualizer(Track track)
        {
            //StopUpdating();

            audioFile = new AudioFileReader(track.TrackPath);
            audioFile.CurrentTime = mediaPlayer.Position;
            audioFile.Volume = (float)((MainWindow)Application.Current.MainWindow).volumeSlider.Value;
            equalizer = new EqualizerControl(audioFile, bands);
            outputDevice.Init(equalizer);

            mediaPlayer?.Stop();

            outputDevice?.Play();

            //StartUpdating();
        }

        public void DisableEqualizer(Track track)
        {
            //StopUpdating();

            mediaPlayer.Open(new Uri(track.TrackPath));
            mediaPlayer.Volume = ((MainWindow)Application.Current.MainWindow).volumeSlider.Value;
            mediaPlayer.Position = audioFile.CurrentTime;

            outputDevice.PlaybackStopped -= OnPlaybackStopped;
            outputDevice?.Stop();
            outputDevice.PlaybackStopped += OnPlaybackStopped;

            mediaPlayer?.Play();

            //StartUpdating();
        }

        public void SetBandGain(int band, float gainDb)
        {
            equalizer?.SetBandGain(band, gainDb);
        }

        public void PlayPreviousTrack()
        {
            if (PreviousTrack != null)
            {
                ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = "00:00:00";
                ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                PlayTrack(PreviousTrack);
            }
        }

        public void PlayNextTrack()
        {
            if (NextTrack != null)
            {
                ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = "00:00:00";
                ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                PlayTrack(NextTrack);
            }
        }

        public override void Play()
        {
            if (useEqualizer && audioFile != null)
                this.outputDevice?.Play();
            else
                mediaPlayer?.Play();
        }

        public override void Pause()
        {
            if (useEqualizer && audioFile != null)
                this.outputDevice?.Pause();
            else
                mediaPlayer?.Pause();

            //StopUpdating();
            isPlaying = !isPlaying;
        }

        public override void Continue()
        {
            if (useEqualizer && audioFile != null)
                this.outputDevice?.Play();
            else
                mediaPlayer?.Play();

            //StartUpdating();
            isPlaying = !isPlaying;
        }

        public override void Stop()
        {
            if (useEqualizer && audioFile != null)
                this.outputDevice?.Stop();
            else
                mediaPlayer?.Stop();

            //StopUpdating();
        }

        public override void Close()
        {
            if (useEqualizer)
            {
                outputDevice?.Stop();
                outputDevice?.Dispose();
            }
            else
            {
                mediaPlayer?.Stop();
                mediaPlayer?.Close();
            }

            //StopUpdating();
        }

        public void Dispose()
        {
            outputDevice?.Dispose();
            audioFile?.Dispose();
        }

    }
}