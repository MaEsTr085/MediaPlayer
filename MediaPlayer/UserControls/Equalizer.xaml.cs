using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MediaPlayer.UserControls
{
    /// <summary>
    /// Логика взаимодействия для Equalizer.xaml
    /// </summary>
    public partial class Equalizer : UserControl
    {
        bool isDraggind = false;
        private bool isEqualizerEnabled = false;
        public static bool IsEqualizerEnabled { get; }

        public Equalizer()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            List<string> presets = new List<string>();

            presets.Add("По умолчанию");
            presets.Add("Rock");
            presets.Add("Pop");
            presets.Add("Jazz");

            cmbEqualizerPresets.ItemsSource = presets;
            cmbEqualizerPresets.SelectedIndex = 0;
        }

        private void EqualizerSlider_DragStarted(object sender, System.Windows.Controls.Primitives.DragStartedEventArgs e)
        {
            isDraggind = true;
        }

        private void EqualizerSlider_DragCompleted(object sender, System.Windows.Controls.Primitives.DragCompletedEventArgs e)
        {
            var slider = (Slider)sender;
            int band = int.Parse(slider.Tag.ToString());

            MainWindow.playerControl.audioControl.SetBandGain(band, (float)Math.Round(slider.Value, 2));

            isDraggind = false;
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            var slider = (Slider)sender;
            int band = int.Parse(slider.Tag.ToString());

            if (!isDraggind)
            {
                MainWindow.playerControl.audioControl.SetBandGain(band, (float)Math.Round(slider.Value, 2));
            }
        }

        private void tgButtonEqualizerEnabled_Checked(object sender, RoutedEventArgs e)
        {
            if (MainWindow.playerControl.CurrentPlayingMedia == Controls.PlayerControl.MediaType.Track)
            {
                MainWindow.playerControl.audioControl.ToggleEqualizer(true);
                MainWindow.playerControl.audioControl.UseEqualizer = true;
            }
            else if (MainWindow.playerControl.CurrentPlayingMedia == Controls.PlayerControl.MediaType.None)
            {
                MainWindow.playerControl.audioControl.UseEqualizer = true;
            }
            else if (MainWindow.playerControl.CurrentPlayingMedia == Controls.PlayerControl.MediaType.Radio)
                e.Handled = true;
        }

        private void tgButtonEqualizerEnabled_Unchecked(object sender, RoutedEventArgs e)
        {
            if (MainWindow.playerControl.CurrentPlayingMedia == Controls.PlayerControl.MediaType.Track)
            {
                MainWindow.playerControl.audioControl.ToggleEqualizer(false);
                MainWindow.playerControl.audioControl.UseEqualizer = false;
            }
            else if (MainWindow.playerControl.CurrentPlayingMedia == Controls.PlayerControl.MediaType.None)
            {
                MainWindow.playerControl.audioControl.UseEqualizer = false;
            }
            else if (MainWindow.playerControl.CurrentPlayingMedia == Controls.PlayerControl.MediaType.Radio)
                e.Handled = true;
        }
    }
}
