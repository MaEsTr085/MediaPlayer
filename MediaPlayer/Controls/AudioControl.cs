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
using System.Diagnostics.CodeAnalysis;

namespace MediaPlayer.Controls
{
    public class AudioControl : MediaControl, IDisposable, INotifyPropertyChanged
    {
        public WaveOutEvent outputDevice;
        public AudioFileReader audioFile;

        private Track? currentPlayingTrack;

        private EqualizerControl equalizer;

        EqualizerBand[] bands;

        public ObservableCollection<EqualizerPreset> presets;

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

        public Track? NextTrackWithRepeatingAll
        {
            get
            {
                if (AudioLists.queue != null && AudioLists.queue.Count != 0)
                    if (AudioLists.queue.IndexOf(currentPlayingTrack) == AudioLists.queue.Count - 1)
                    {
                        return AudioLists.queue[0];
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
        private volatile bool isDisposing;
        private bool isFullscreenModeOn = false;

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

        public bool IsFullscreenModeOn
        {
            get
            {
                return isFullscreenModeOn;
            }
            set
            {
                isFullscreenModeOn = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsFullscreenModeOn)));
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

            presets = new();
            presets.Add(new EqualizerPreset("По умолчанию", 0, 0, 0, 0, 0, 0, 0, 0, 0));
            presets.Add(new EqualizerPreset("Рок", 6, 4, 2, 0, -2, 0, 2, 4, 6));
            presets.Add(new EqualizerPreset("Классический", 5, 3, 2, 1, -2, 3, 4, 4, 4));
            presets.Add(new EqualizerPreset("Джаз", 6, 4, 2, 0, -2, 0, 2, 6, 8));
            presets.Add(new EqualizerPreset("Акустический", 5, 3, 2, 2, 2, 3, 4, 4, 4));
            presets.Add(new EqualizerPreset("Поп", -3, -1, 1, 3, 5, 3, 1, -1, -3));

            using (var context = new MediaPlayerContext())
                presets.Add(new EqualizerPreset("Свой", context.EqualizerCustomPresets.First().GainDB1, context.EqualizerCustomPresets.First().GainDB2, context.EqualizerCustomPresets.First().GainDB3,
                    context.EqualizerCustomPresets.First().GainDB4, context.EqualizerCustomPresets.First().GainDB5, context.EqualizerCustomPresets.First().GainDB6, context.EqualizerCustomPresets.First().GainDB7,
                    context.EqualizerCustomPresets.First().GainDB8, context.EqualizerCustomPresets.First().GainDB9));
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
                ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Maximum = TotalDuration;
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
                bool isValid = false;
                double newPos = 0;

                if (useEqualizer)
                {
                    lock (audioLock)
                    {
                        if (audioFile != null && !isDisposing && outputDevice?.PlaybackState == PlaybackState.Playing)
                        {
                            newPos = audioFile.CurrentTime.TotalSeconds;
                            isValid = true;
                        }
                    }
                    //var newPos = audioFile?.CurrentTime.TotalSeconds ?? 0;

                    if (isValid && Math.Abs(currentPosition - newPos) > 0.1)
                    {
                        Application.Current.Dispatcher.InvokeAsync(() =>
                        {
                            currentPosition = newPos;
                            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentPosition)));

                            ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Value = CurrentPosition;
                            ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = String.Format("{0}", TimeSpan.FromSeconds(CurrentPosition).ToString(@"hh\:mm\:ss"), TimeSpan.FromSeconds(TotalDuration).ToString(@"hh\:mm\:ss"));
                            ((MainWindow)Application.Current.MainWindow).playerSlider.Value = CurrentPosition;
                        });
                    }
                }
                else
                {
                    lock (audioLock)
                    {
                        if (mediaPlayer != null)
                        {
                            newPos = mediaPlayer.Position.TotalSeconds;
                            isValid = true;
                        }
                    }

                    if (isValid && Math.Abs(currentPosition - newPos) > 0.1)
                    {
                        Application.Current.Dispatcher.InvokeAsync(() =>
                        {
                            currentPosition = newPos;
                            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentPosition)));

                            ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Value = CurrentPosition;
                            ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = String.Format("{0}", TimeSpan.FromSeconds(CurrentPosition).ToString(@"hh\:mm\:ss"), TimeSpan.FromSeconds(TotalDuration).ToString(@"hh\:mm\:ss"));
                            ((MainWindow)Application.Current.MainWindow).playerSlider.Value = CurrentPosition;
                        });
                    }
                }
            }
            catch (ObjectDisposedException)
            {
                // Файл был удалён, игнорируем
            }
            catch (NullReferenceException)
            {
                // Объект ещё не готов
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
                
                if (isPlaying)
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

                if(isPlaying)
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
            if (isDisposing) return;

            if (doNextTrack && e.Exception == null)
            {
                PlayNext();
            }
        }

        private void PlayNext()
        {
            if (NextTrack is not null || CurrentRepeatStatus != RepeatType.RepeatOff || (CurrentRepeatStatus == RepeatType.RepeatAll && NextTrackWithRepeatingAll != null))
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
                ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Maximum = TotalDuration;

                UpdateUI(track);

                isPlaying = !isPlaying;

                this.useEqualizer = true;
            }
            else
            {
                if (currentPlayingTrack != track || CurrentRepeatStatus == RepeatType.RepeatOne)
                {
                    try
                    {
                        AudioLists.queue[AudioLists.queue.IndexOf(currentPlayingTrack)].IsPlaying = false;
                    }
                    catch { }

                    outputDevice?.Pause();

                    lock (audioLock)
                    {
                        isDisposing = true;
                        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(isDisposing)));

                        if (outputDevice != null)
                        {
                            outputDevice.PlaybackStopped -= OnPlaybackStopped;
                            outputDevice.Stop();
                            outputDevice.Dispose();
                            outputDevice = null;
                        }

                        if (audioFile != null)
                        {
                            audioFile.Dispose();
                            audioFile = null;
                        }

                        outputDevice = new WaveOutEvent
                        {
                            DesiredLatency = 250,
                            NumberOfBuffers = 4
                        };

                        outputDevice.PlaybackStopped += OnPlaybackStopped;

                        audioFile = new AudioFileReader(track.TrackPath);
                        audioFile.Volume = (float)((MainWindow)Application.Current.MainWindow).volumeSlider.Value;
                        equalizer = new EqualizerControl(this.audioFile, this.bands);
                        outputDevice.Init(equalizer);

                        isDisposing = false;
                        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(isDisposing)));
                    }
                    //StopUpdating();

                    UpdateTotalDuration();
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = TotalDuration;
                    ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Value = 0;
                    ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Maximum = TotalDuration;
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
                ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Maximum = audioFile.Properties.Duration.TotalMilliseconds;
                audioFile.Dispose();

                UpdateUI(track);

                isPlaying = !isPlaying;
            }
            else
            {
                if (currentPlayingTrack != track || CurrentRepeatStatus == RepeatType.RepeatOne)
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
                    ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Value = 0;
                    ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Maximum = audioFile.Properties.Duration.TotalMilliseconds;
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

            ((MainWindow)Application.Current.MainWindow).tbMediaNameFullscreen.Text = currentPlayingTrack.TrackName;
            ((MainWindow)Application.Current.MainWindow).tbMediaNameFullscreen.Visibility = Visibility.Visible;
            ((MainWindow)Application.Current.MainWindow).tbArtistAlbumFullscreen.Text = currentPlayingTrack.Artist + " | " + currentPlayingTrack.Album;
            ((MainWindow)Application.Current.MainWindow).tbArtistAlbumFullscreen.Visibility = Visibility.Visible;

            ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Visibility = Visibility.Visible;
            ((MainWindow)Application.Current.MainWindow).tbMediaDuration.Visibility = Visibility.Visible;

            if (AudioLists.albums.FirstOrDefault(a => a.Name == currentPlayingTrack.Album).AlbumImage != null)
            {
                ((MainWindow)Application.Current.MainWindow).imgCurrentMedia.Source = AudioLists.albums.FirstOrDefault(a => a.Name == currentPlayingTrack.Album).AlbumImage;
                ((MainWindow)Application.Current.MainWindow).imgCurrentMediaFullscrenn.Source = AudioLists.albums.FirstOrDefault(a => a.Name == currentPlayingTrack.Album).AlbumImage;
            }
            else
            {
                ((MainWindow)Application.Current.MainWindow).imgCurrentMedia.Source = new BitmapImage(new Uri("pack://application:,,,/Images/blank_cover.png"));
                ((MainWindow)Application.Current.MainWindow).imgCurrentMediaFullscrenn.Source = new BitmapImage(new Uri("pack://application:,,,/Images/blank_cover.png"));
            }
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
                if (UseEqualizer)
                {
                    ToggleEqualizer(false);

                    ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = "00:00:00";
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                    ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Value = 0;
                    PlayTrack(PreviousTrack);

                    ToggleEqualizer(true);
                }
                else
                {
                    ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = "00:00:00";
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                    ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Value = 0;
                    PlayTrack(PreviousTrack);
                }
            }
        }

        public void PlayNextTrack()
        {
            if (CurrentRepeatStatus == RepeatType.RepeatOne)
            {
                if (UseEqualizer)
                {
                    ToggleEqualizer(false);

                    ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = "00:00:00";
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                    ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Value = 0;
                    PlayTrack(CurrentPlayingTrack);

                    ToggleEqualizer(true);
                }
                else
                {
                    ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = "00:00:00";
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                    ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Value = 0;
                    PlayTrack(CurrentPlayingTrack);
                    UpdateTotalDuration();
                }
            }
            else if (CurrentRepeatStatus == RepeatType.RepeatAll)
            {
                if (NextTrackWithRepeatingAll != null)
                {
                    if (UseEqualizer)
                    {
                        ToggleEqualizer(false);

                        ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = "00:00:00";
                        ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                        ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Value = 0;
                        PlayTrack(NextTrackWithRepeatingAll);

                        ToggleEqualizer(true);
                    }
                    else
                    {
                        ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = "00:00:00";
                        ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                        ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Value = 0;
                        PlayTrack(NextTrackWithRepeatingAll);
                    }
                }
                else
                {
                    if (UseEqualizer)
                    {
                        ToggleEqualizer(false);

                        ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = "00:00:00";
                        ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                        ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Value = 0;
                        PlayTrack(NextTrack);

                        ToggleEqualizer(true);
                    }
                    else
                    {
                        ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = "00:00:00";
                        ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                        ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Value = 0;
                        PlayTrack(NextTrack);
                    }
                }
            }
            else
            {
                if (NextTrack != null)
                {
                    if (UseEqualizer)
                    {
                        ToggleEqualizer(false);

                        ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = "00:00:00";
                        ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                        ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Value = 0;
                        PlayTrack(NextTrack);

                        ToggleEqualizer(true);
                    }
                    else
                    {
                        ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = "00:00:00";
                        ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                        ((MainWindow)Application.Current.MainWindow).playerSliderFullscreen.Value = 0;
                        PlayTrack(NextTrack);
                    }
                }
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