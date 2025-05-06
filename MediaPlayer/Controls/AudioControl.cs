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

namespace MediaPlayer.Controls
{
    public class AudioControl : MediaControl
    {
        private Track? currentPlayingTrack;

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
            currentPlayingTrack = null;
            mediaPlayer.MediaEnded += MediaPlayer_MediaEnded;
            currentRepeatStatus = RepeatType.RepeatOff;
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

        public void PlayTrack(Track track) // Пересмотреть проблему с многими потоками
        {
            if (currentPlayingTrack == null)
            {
                mediaPlayer.Open(new Uri(track.TrackPath));

                var audioFile = TagLib.File.Create(track.TrackPath);
                ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = audioFile.Properties.Duration.TotalMilliseconds;
                audioFile.Dispose();

                AudioLists.queue[AudioLists.queue.IndexOf(track)].IsPlaying = true;

                Play();
                StartUpdating();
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

                //AnimateMarqueeTextTrackName();
                //AnimateMarqueeTextTrackAlbum();
                //AnimateMarqueeTextTrackArtist();

                isPlaying = !isPlaying;
            }
            else
            {
                if (currentPlayingTrack != track)
                {
                    StopUpdating();
                    mediaPlayer.Stop();

                    try
                    {
                        AudioLists.queue[AudioLists.queue.IndexOf(currentPlayingTrack)].IsPlaying = false;
                    }
                    catch { }

                    mediaPlayer.Open(new Uri(track.TrackPath));
                    
                    var audioFile = TagLib.File.Create(track.TrackPath);
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = audioFile.Properties.Duration.TotalMilliseconds;
                    audioFile.Dispose();

                    AudioLists.queue[AudioLists.queue.IndexOf(track)].IsPlaying = true;

                    Play();
                    StartUpdating();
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

                    //AnimateMarqueeTextTrackName();
                    //AnimateMarqueeTextTrackAlbum();
                    //AnimateMarqueeTextTrackArtist();

                    if (!isPlaying)
                        isPlaying = !isPlaying;
                }
            }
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
            mediaPlayer.Play();
        }

        public override void Pause()
        {
            mediaPlayer.Pause();
            StopUpdating();
            isPlaying = !isPlaying;
        }

        public override void Continue()
        {
            StartUpdating();
            mediaPlayer.Play();
            isPlaying = !isPlaying;
        }

        public override void Stop()
        {
            StopUpdating();
            mediaPlayer.Stop();
        }

        public override void Close()
        {
            StopUpdating();
            mediaPlayer.Stop();
            mediaPlayer.Close();
        }
    }
}
