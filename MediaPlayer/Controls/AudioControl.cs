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
                if (AudioLists.tracks != null)
                    if (!(AudioLists.tracks.IndexOf(currentPlayingTrack) - 1 <= -1))
                    {
                        return AudioLists.tracks[AudioLists.tracks.IndexOf(currentPlayingTrack) - 1];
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
                if (AudioLists.tracks != null)
                    if (!(AudioLists.tracks.IndexOf(currentPlayingTrack) == AudioLists.tracks.Count - 1))
                    {
                        return AudioLists.tracks[AudioLists.tracks.IndexOf(currentPlayingTrack) + 1];
                    }
                    else
                        return null;
                else
                    return null;
            }
        }

        public AudioControl() : base()
        {
            currentPlayingTrack = null;
            mediaPlayer.MediaEnded += MediaPlayer_MediaEnded;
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

                AudioLists.tracks[AudioLists.tracks.IndexOf(track)].IsPlaying = true;

                Play();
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

                    try
                    {
                        AudioLists.tracks[AudioLists.tracks.IndexOf(currentPlayingTrack)].IsPlaying = false;
                    }
                    catch { }

                    mediaPlayer.Open(new Uri(track.TrackPath));
                    
                    var audioFile = TagLib.File.Create(track.TrackPath);
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = audioFile.Properties.Duration.TotalMilliseconds;
                    audioFile.Dispose();

                    AudioLists.tracks[AudioLists.tracks.IndexOf(track)].IsPlaying = true;

                    Play();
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
