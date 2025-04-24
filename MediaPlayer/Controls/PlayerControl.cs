using MediaPlayer.Classes;
using MediaPlayer.Containers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace MediaPlayer.Controls
{
    public class PlayerControl
    {
        public AudioControl audioControl;
        public RadioControl radioControl;

        public MediaType CurrentPlayingMedia { get { return currentPlayingMedia; } }

        MediaType currentPlayingMedia;

        public enum MediaType
        {
            None,
            Track,
            Radio
        }

        public PlayerControl()
        {
            audioControl = new AudioControl();
            radioControl = new RadioControl();

            currentPlayingMedia = MediaType.None;
        }

        public bool CanPlayPreviousTrack
        {
            get
            {
                if (audioControl.PreviousTrack != null)
                    return true;
                else
                    return false;
            }
        }

        public bool CanPlayNextTrack
        {
            get
            {
                if (audioControl.NextTrack != null)
                    return true;
                else
                    return false;
            }
        }

        public void PlayTrack(Track track)
        {
            if (radioControl.CurrentPlayingRadio != null)
            {
                radioControl.Stop();
                AudioLists.radioStations.FirstOrDefault(r => r.IsPlaying == true).IsPlaying = false;
            }

            audioControl.PlayTrack(track);

            currentPlayingMedia = MediaType.Track;

            BitmapImage img = new BitmapImage();
            img.BeginInit();
            img.UriSource = new Uri("\\Images\\play.png", UriKind.RelativeOrAbsolute);
            img.EndInit();
            ((MainWindow)Application.Current.MainWindow).imgPlay.Source = img;
        }

        public void PausePlayingTrack()
        {
            audioControl.Pause();
        }

        public void ContinuePlayingTrack()
        {
            audioControl.Continue();
        }

        public void PlayPreviousTrack()
        {
            audioControl.PlayPreviousTrack();
        }

        public void PlayNextTrack()
        {
            audioControl.PlayNextTrack();
        }

        public void PlayRadio(RadioStation radio)
        {
            if (audioControl.CurrentPlayingTrack != null)
            {
                audioControl.Stop();
                AudioLists.tracks.FirstOrDefault(t => t.IsPlaying == true).IsPlaying = false;
            }

            radioControl.PlayRadio(radio);

            currentPlayingMedia = MediaType.Radio;

            BitmapImage img = new BitmapImage();
            img.BeginInit();
            img.UriSource = new Uri("\\Images\\play.png", UriKind.RelativeOrAbsolute);
            img.EndInit();
            ((MainWindow)Application.Current.MainWindow).imgPlay.Source = img;
        }

        public void PausePlayingRadio()
        {
            radioControl.Pause();
        }

        public void ContinuePlayingRadio()
        {
            radioControl.Continue();
        }

        public void Close()
        {
            try
            {
                audioControl.Close();
            }
            catch { }

            try
            {
                radioControl.Close();
            }
            catch { }

            currentPlayingMedia = MediaType.None;
        }
    }
}
