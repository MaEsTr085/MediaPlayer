using MediaPlayer.Classes;
using MediaPlayer.Containers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaPlayer.Controls
{
    public class PlayerControl
    {
        public AudioControl audioControl;
        public RadioControl radioControl;

        public PlayerControl()
        {
            audioControl = new AudioControl();
            radioControl = new RadioControl();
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
            }

            audioControl.PlayTrack(track);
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
            }

            radioControl.PlayRadio(radio);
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
        }
    }
}
