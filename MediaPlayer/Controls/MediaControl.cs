using MediaPlayer.Classes;
using MediaPlayer.Containers;
using MediaPlayer.UserControls;
using NAudio.Wave;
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
    public abstract class MediaControl
    {
        public System.Windows.Media.MediaPlayer mediaPlayer;

        protected bool isPlaying;

        protected CancellationTokenSource? _playbackTokenSource;

        protected DispatcherTimer timer;
        protected DispatcherTimer timerSlider;

        public bool IsPlaying { get { return isPlaying; } }

        public MediaControl()
        {
            mediaPlayer = new System.Windows.Media.MediaPlayer();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            //timer.Tick += timer_Tick;

            timerSlider = new DispatcherTimer();
            timerSlider.Interval = TimeSpan.FromMilliseconds(1);
            //timerSlider.Tick += timerSlider_Tick;
        }

        public abstract void Play();
        public abstract void Pause();
        public abstract void Continue();
        public abstract void Stop();
        public abstract void Close();

        //protected void timer_Tick(object sender, EventArgs e)
        //{
        //    if (Equalizer.IsEqualizerEnabled)
        //    {
        //        if (audioFile != null && audioFile.WaveFormat != null)
        //        {
        //            try
        //            {
        //                var currentTime = audioFile.CurrentTime;
        //                ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = String.Format("{0}", currentTime.ToString(@"hh\:mm\:ss"), audioFile.TotalTime.ToString(@"hh\:mm\:ss"));
        //                ((MainWindow)Application.Current.MainWindow).tbMediaDuration.Text = String.Format("{0}", audioFile.TotalTime.ToString(@"hh\:mm\:ss"));
        //            }
        //            catch (NullReferenceException) { }
        //        }
        //    }
        //    else
        //    {
        //        if (mediaPlayer.Source != null && mediaPlayer.NaturalDuration != Duration.Automatic)
        //        {
        //            Application.Current.Dispatcher.Invoke(() =>
        //            {
        //                ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = String.Format("{0}", mediaPlayer.Position.ToString(@"hh\:mm\:ss"), mediaPlayer.NaturalDuration.HasTimeSpan ? mediaPlayer.NaturalDuration.TimeSpan.ToString(@"hh\:mm\:ss") : "00:00:00");
        //                ((MainWindow)Application.Current.MainWindow).tbMediaDuration.Text = String.Format("{0}", mediaPlayer.NaturalDuration.HasTimeSpan ? mediaPlayer.NaturalDuration.TimeSpan.ToString(@"hh\:mm\:ss") : "00:00:00");
        //            });
        //        }
        //    }
        //}

        //protected void timerSlider_Tick(object sender, EventArgs e)
        //{
        //    if (Equalizer.IsEqualizerEnabled)
        //    {
        //        if (audioFile != null)
        //        {
        //            if (isPlaying)
        //            {
        //                try
        //                {
        //                    var currentTime = audioFile.CurrentTime;
        //                    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = currentTime.TotalMilliseconds;
        //                }
        //                catch (NullReferenceException) { }
        //            }
        //        }
        //    }
        //    else
        //    {
        //        if (mediaPlayer.Source != null)
        //        {
        //            if (isPlaying)
        //            {
        //                Application.Current.Dispatcher.Invoke(() =>
        //                {
        //                    ((MainWindow)Application.Current.MainWindow).playerSlider.Value = mediaPlayer.Position.TotalMilliseconds;
        //                });
        //            }
        //        }
        //    }
        //}

        //public async void StartUpdating()
        //{
        //    _playbackTokenSource = new CancellationTokenSource();
        //    var token = _playbackTokenSource.Token;

        //    var trackPositionTask = Task.Run(() => UpdateTrackPositionAndDuration(token));

        //    var sliderTask = Task.Run(() => UpdateSlider(token));

        //    await Task.WhenAll(trackPositionTask, sliderTask);
        //}

        //public void StopUpdating()
        //{
        //    _playbackTokenSource?.Cancel();
        //}

        //protected async Task UpdateSlider(CancellationToken token)
        //{
        //    while (!token.IsCancellationRequested)
        //    {
        //        if (Application.Current != null)
        //        {
        //            await Application.Current.Dispatcher.InvokeAsync(() =>
        //            {
        //                if (Equalizer.IsEqualizerEnabled)
        //                {
        //                    if (audioFile != null)
        //                    {
        //                        if (isPlaying)
        //                        {
        //                            try
        //                            {
        //                                var currentTime = audioFile.CurrentTime;
        //                                ((MainWindow)Application.Current.MainWindow).playerSlider.Value = currentTime.TotalMilliseconds;
        //                            }
        //                            catch (NullReferenceException) { }
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    if (mediaPlayer.Source != null)
        //                    {
        //                        if (isPlaying)
        //                        {
        //                            Application.Current.Dispatcher.Invoke(() =>
        //                            {
        //                                ((MainWindow)Application.Current.MainWindow).playerSlider.Value = mediaPlayer.Position.TotalMilliseconds;
        //                            });
        //                        }
        //                    }
        //                }
        //            });
        //        }

        //        await Task.Delay(100);
        //    }
        //}

        //protected async Task UpdateTrackPositionAndDuration(CancellationToken token)
        //{
        //    while (!token.IsCancellationRequested)
        //    {
        //        if (Application.Current != null)
        //        {
        //            await Application.Current.Dispatcher.InvokeAsync(() =>
        //            {
        //                if (Equalizer.IsEqualizerEnabled)
        //                {
        //                    if (audioFile != null && audioFile.WaveFormat != null)
        //                    {
        //                        try
        //                        {
        //                            var currentTime = audioFile.CurrentTime;
        //                            ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = String.Format("{0}", currentTime.ToString(@"hh\:mm\:ss"), audioFile.TotalTime.ToString(@"hh\:mm\:ss"));
        //                            ((MainWindow)Application.Current.MainWindow).tbMediaDuration.Text = String.Format("{0}", audioFile.TotalTime.ToString(@"hh\:mm\:ss"));
        //                        }
        //                        catch (NullReferenceException) { }
        //                    }
        //                }
        //                else
        //                {
        //                    if (mediaPlayer.Source != null && mediaPlayer.NaturalDuration != Duration.Automatic)
        //                    {
        //                        Application.Current.Dispatcher.Invoke(() =>
        //                        {
        //                            ((MainWindow)Application.Current.MainWindow).tbCurrentMediaPosition.Text = String.Format("{0}", mediaPlayer.Position.ToString(@"hh\:mm\:ss"), mediaPlayer.NaturalDuration.HasTimeSpan ? mediaPlayer.NaturalDuration.TimeSpan.ToString(@"hh\:mm\:ss") : "00:00:00");
        //                            ((MainWindow)Application.Current.MainWindow).tbMediaDuration.Text = String.Format("{0}", mediaPlayer.NaturalDuration.HasTimeSpan ? mediaPlayer.NaturalDuration.TimeSpan.ToString(@"hh\:mm\:ss") : "00:00:00");
        //                        });
        //                    }
        //                }
        //            });
        //        }

        //        await Task.Delay(100);
        //    }
        //}

        //protected virtual void AnimateMarqueeTextTrackName()
        //{
        //    double maxOffset = ((MainWindow)Application.Current.MainWindow).trackNameScrollViewer.ActualWidth - 250;

        //    if (maxOffset <= 0)
        //    {
        //        DoubleAnimation animationLeft = new DoubleAnimation
        //        {
        //            From = 5,
        //            To = -((MainWindow)Application.Current.MainWindow).tbTrackName.ActualWidth - 20,
        //            Duration = TimeSpan.FromSeconds(4),
        //            BeginTime = TimeSpan.FromSeconds(2)
        //        };

        //        DoubleAnimation animationRight = new DoubleAnimation
        //        {
        //            From = -((MainWindow)Application.Current.MainWindow).tbTrackName.ActualWidth - 20,
        //            To = 5,
        //            Duration = TimeSpan.FromSeconds(4),
        //            BeginTime = TimeSpan.FromSeconds(2)
        //        };

        //        animationLeft.Completed += (s, e) =>
        //        {
        //            ((MainWindow)Application.Current.MainWindow).textTranslateTrackName.X = -((MainWindow)Application.Current.MainWindow).tbTrackName.ActualWidth - 20;
        //            ((MainWindow)Application.Current.MainWindow).textTranslateTrackName.BeginAnimation(TranslateTransform.XProperty, animationRight);
        //        };

        //        animationRight.Completed += (s, e) =>
        //        {
        //            ((MainWindow)Application.Current.MainWindow).textTranslateTrackName.X = 5;
        //            ((MainWindow)Application.Current.MainWindow).textTranslateTrackName.BeginAnimation(TranslateTransform.XProperty, animationLeft);
        //        };

        //        ((MainWindow)Application.Current.MainWindow).textTranslateTrackName.BeginAnimation(TranslateTransform.XProperty, animationLeft);

        //    }
        //}

        //protected virtual void AnimateMarqueeTextTrackAlbum()
        //{
        //    double maxOffset = ((MainWindow)Application.Current.MainWindow).trackAlbumScrollViewer.ActualWidth - 250;

        //    if (maxOffset <= 0)
        //    {
        //        DoubleAnimation animationLeft = new DoubleAnimation
        //        {
        //            From = 5,
        //            To = -((MainWindow)Application.Current.MainWindow).tbTrackName.ActualWidth - 20,
        //            Duration = TimeSpan.FromSeconds(4),
        //            BeginTime = TimeSpan.FromSeconds(2)
        //        };

        //        DoubleAnimation animationRight = new DoubleAnimation
        //        {
        //            From = -((MainWindow)Application.Current.MainWindow).tbTrackName.ActualWidth - 20,
        //            To = 5,
        //            Duration = TimeSpan.FromSeconds(4),
        //            BeginTime = TimeSpan.FromSeconds(2)
        //        };

        //        animationLeft.Completed += (s, e) =>
        //        {
        //            ((MainWindow)Application.Current.MainWindow).textTranslateTrackAlbum.X = -((MainWindow)Application.Current.MainWindow).tbTrackName.ActualWidth - 20;
        //            ((MainWindow)Application.Current.MainWindow).textTranslateTrackAlbum.BeginAnimation(TranslateTransform.XProperty, animationRight);
        //        };

        //        animationRight.Completed += (s, e) =>
        //        {
        //            ((MainWindow)Application.Current.MainWindow).textTranslateTrackAlbum.X = 5;
        //            ((MainWindow)Application.Current.MainWindow).textTranslateTrackAlbum.BeginAnimation(TranslateTransform.XProperty, animationLeft);
        //        };

        //        ((MainWindow)Application.Current.MainWindow).textTranslateTrackAlbum.BeginAnimation(TranslateTransform.XProperty, animationLeft);

        //    }
        //}

        //protected virtual void AnimateMarqueeTextTrackArtist()
        //{
        //    double maxOffset = ((MainWindow)Application.Current.MainWindow).trackArtistScrollViewer.ActualWidth - 250;

        //    if (maxOffset <= 0)
        //    {
        //        DoubleAnimation animationLeft = new DoubleAnimation
        //        {
        //            From = 5,
        //            To = -((MainWindow)Application.Current.MainWindow).tbTrackName.ActualWidth - 20,
        //            Duration = TimeSpan.FromSeconds(4),
        //            BeginTime = TimeSpan.FromSeconds(2)
        //        };

        //        DoubleAnimation animationRight = new DoubleAnimation
        //        {
        //            From = -((MainWindow)Application.Current.MainWindow).tbTrackName.ActualWidth - 20,
        //            To = 5,
        //            Duration = TimeSpan.FromSeconds(4),
        //            BeginTime = TimeSpan.FromSeconds(2)
        //        };

        //        animationLeft.Completed += (s, e) =>
        //        {
        //            ((MainWindow)Application.Current.MainWindow).textTranslateTrackArtist.X = -((MainWindow)Application.Current.MainWindow).tbTrackName.ActualWidth - 20;
        //            ((MainWindow)Application.Current.MainWindow).textTranslateTrackArtist.BeginAnimation(TranslateTransform.XProperty, animationRight);
        //        };

        //        animationRight.Completed += (s, e) =>
        //        {
        //            ((MainWindow)Application.Current.MainWindow).textTranslateTrackArtist.X = 5;
        //            ((MainWindow)Application.Current.MainWindow).textTranslateTrackArtist.BeginAnimation(TranslateTransform.XProperty, animationLeft);
        //        };

        //        ((MainWindow)Application.Current.MainWindow).textTranslateTrackArtist.BeginAnimation(TranslateTransform.XProperty, animationLeft);

        //    }
        //}
    }
}
