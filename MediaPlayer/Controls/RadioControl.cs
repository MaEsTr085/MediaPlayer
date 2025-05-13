using MediaPlayer.Classes;
using MediaPlayer.Containers;
using MediaPlayer.UserControls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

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
                mediaPlayer.Volume = ((MainWindow)Application.Current.MainWindow).volumeSlider.Value;

                ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = 0;
                ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;

                AudioLists.radioStations[AudioLists.radioStations.IndexOf(radio)].IsPlaying = true;

                Play();
                currentRadioStation = radio;
                ((MainWindow)Application.Current.MainWindow).tbMediaName.Text = currentRadioStation.RadioStationName;
                ((MainWindow)Application.Current.MainWindow).tbMediaName.Visibility = Visibility.Visible;
                ((MainWindow)Application.Current.MainWindow).imgCurrentMedia.Visibility = Visibility.Visible;
                ((MainWindow)Application.Current.MainWindow).tbArtistAlbum.Visibility = Visibility.Hidden;

                ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Visibility = Visibility.Hidden;
                ((MainWindow)Application.Current.MainWindow).tbMediaDuration.Visibility = Visibility.Hidden;

                if (AudioLists.radioStations.FirstOrDefault(r => r.RadioStationUrl == currentRadioStation.RadioStationUrl).RadioStationFavicon != null)
                    ((MainWindow)Application.Current.MainWindow).imgCurrentMedia.Source = AudioLists.radioStations.FirstOrDefault(r => r.RadioStationUrl == currentRadioStation.RadioStationUrl).RadioStationFavicon;
                else
                    ((MainWindow)Application.Current.MainWindow).imgCurrentMedia.Source = new BitmapImage(new Uri("pack://application:,,,/Images/blank_radio.png"));

                //AnimateMarqueeTextTrackName();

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
                    mediaPlayer.Volume = ((MainWindow)Application.Current.MainWindow).volumeSlider.Value;

                    ((MainWindow)Application.Current.MainWindow).playerSlider.Maximum = 0;
                    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = 0;

                    AudioLists.radioStations[AudioLists.radioStations.IndexOf(radio)].IsPlaying = true;

                    Play();
                    currentRadioStation = radio;
                    ((MainWindow)Application.Current.MainWindow).tbMediaName.Text = currentRadioStation.RadioStationName;
                    ((MainWindow)Application.Current.MainWindow).tbMediaName.Visibility = Visibility.Visible;
                    ((MainWindow)Application.Current.MainWindow).imgCurrentMedia.Visibility = Visibility.Visible;
                    ((MainWindow)Application.Current.MainWindow).tbArtistAlbum.Visibility = Visibility.Hidden;

                    ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Visibility = Visibility.Hidden;
                    ((MainWindow)Application.Current.MainWindow).tbMediaDuration.Visibility = Visibility.Hidden;

                    if (AudioLists.radioStations.FirstOrDefault(r => r.RadioStationUrl == currentRadioStation.RadioStationUrl).RadioStationFavicon != null)
                        ((MainWindow)Application.Current.MainWindow).imgCurrentMedia.Source = AudioLists.radioStations.FirstOrDefault(r => r.RadioStationUrl == currentRadioStation.RadioStationUrl).RadioStationFavicon;
                    else
                        ((MainWindow)Application.Current.MainWindow).imgCurrentMedia.Source = new BitmapImage(new Uri("pack://application:,,,/Images/blank_radio.png"));

                    //AnimateMarqueeTextTrackName();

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
