using MediaPlayer.Classes;
using MediaPlayer.Containers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MediaPlayer.Controls
{
    public class RadioControl : MediaControl
    {
        private RadioStation? currentRadioStation;

        public RadioStation? CurrentPlayingRadio { get { return currentRadioStation; } }

        public RadioControl() : base()
        {
            currentRadioStation = null;
        }

        public void PlayRadio(RadioStation radio)
        {
            if (currentRadioStation == null)
            {
                mediaPlayer.Open(new Uri(radio.RadioStationUrl));

                ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = 1;
                ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 1;

                AudioLists.radioStations[AudioLists.radioStations.IndexOf(radio)].IsPlaying = true;

                Play();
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

                    foreach (var rs in AudioLists.radioStations)
                        if (rs.RadioStationUrl == currentRadioStation.RadioStationUrl)
                            rs.IsPlaying = false;

                    mediaPlayer.Open(new Uri(radio.RadioStationUrl));

                    ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = 1;
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 1;

                    AudioLists.radioStations[AudioLists.radioStations.IndexOf(radio)].IsPlaying = true;

                    Play();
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

        public override void Play()
        {
            mediaPlayer.Play();
        }

        public override void Pause()
        {
            mediaPlayer.Pause();
            isPlaying = !isPlaying;
        }

        public override void Continue()
        {
            mediaPlayer.Play();
            isPlaying = !isPlaying;
        }

        public override void Stop()
        {
            mediaPlayer.Stop();
        }

        public override void Close()
        {
            mediaPlayer.Stop();
            mediaPlayer.Close();
        }
    }
}
