using NAudio.MediaFoundation;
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
            //List<string> presets = new List<string>();

            //presets.Add("По умолчанию");
            //presets.Add("Rock");
            //presets.Add("Pop");
            //presets.Add("Jazz");



            cmbEqualizerPresets.ItemsSource = MainWindow.playerControl.audioControl.presets;
            cmbEqualizerPresets.SelectedIndex = 0;
            cmbEqualizerPresets.DisplayMemberPath = "Name";
        }

        private void cmbEqualizerPresets_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbEqualizerPresets.SelectedIndex == cmbEqualizerPresets.Items.Count - 1)
            {
                MainWindow.playerControl.audioControl.presets.Last().GainDB1 = (float)sl0.Value;
                MainWindow.playerControl.audioControl.presets.Last().GainDB2 = (float)sl1.Value;
                MainWindow.playerControl.audioControl.presets.Last().GainDB3 = (float)sl2.Value;
                MainWindow.playerControl.audioControl.presets.Last().GainDB4 = (float)sl3.Value;
                MainWindow.playerControl.audioControl.presets.Last().GainDB5 = (float)sl4.Value;
                MainWindow.playerControl.audioControl.presets.Last().GainDB6 = (float)sl5.Value;
                MainWindow.playerControl.audioControl.presets.Last().GainDB7 = (float)sl6.Value;
                MainWindow.playerControl.audioControl.presets.Last().GainDB8 = (float)sl7.Value;
                MainWindow.playerControl.audioControl.presets.Last().GainDB9 = (float)sl8.Value;
            }

            sl0.Value = MainWindow.playerControl.audioControl.presets[cmbEqualizerPresets.SelectedIndex].GainDB1;
            MainWindow.playerControl.audioControl.SetBandGain(0, (float)Math.Round(sl0.Value, 2));

            sl1.Value = MainWindow.playerControl.audioControl.presets[cmbEqualizerPresets.SelectedIndex].GainDB2;
            MainWindow.playerControl.audioControl.SetBandGain(1, (float)Math.Round(sl1.Value, 2));

            sl2.Value = MainWindow.playerControl.audioControl.presets[cmbEqualizerPresets.SelectedIndex].GainDB3;
            MainWindow.playerControl.audioControl.SetBandGain(2, (float)Math.Round(sl2.Value, 2));

            sl3.Value = MainWindow.playerControl.audioControl.presets[cmbEqualizerPresets.SelectedIndex].GainDB4;
            MainWindow.playerControl.audioControl.SetBandGain(3, (float)Math.Round(sl3.Value, 2));

            sl4.Value = MainWindow.playerControl.audioControl.presets[cmbEqualizerPresets.SelectedIndex].GainDB5;
            MainWindow.playerControl.audioControl.SetBandGain(4, (float)Math.Round(sl4.Value, 2));

            sl5.Value = MainWindow.playerControl.audioControl.presets[cmbEqualizerPresets.SelectedIndex].GainDB6;
            MainWindow.playerControl.audioControl.SetBandGain(5, (float)Math.Round(sl5.Value, 2));

            sl6.Value = MainWindow.playerControl.audioControl.presets[cmbEqualizerPresets.SelectedIndex].GainDB7;
            MainWindow.playerControl.audioControl.SetBandGain(6, (float)Math.Round(sl6.Value, 2));

            sl7.Value = MainWindow.playerControl.audioControl.presets[cmbEqualizerPresets.SelectedIndex].GainDB8;
            MainWindow.playerControl.audioControl.SetBandGain(7, (float)Math.Round(sl7.Value, 2));

            sl8.Value = MainWindow.playerControl.audioControl.presets[cmbEqualizerPresets.SelectedIndex].GainDB9;
            MainWindow.playerControl.audioControl.SetBandGain(8, (float)Math.Round(sl8.Value, 2));
        }

        private void EqualizerSlider_DragStarted(object sender, System.Windows.Controls.Primitives.DragStartedEventArgs e)
        {
            isDraggind = true;

            cmbEqualizerPresets.SelectionChanged -= cmbEqualizerPresets_SelectionChanged;
            cmbEqualizerPresets.SelectedIndex = cmbEqualizerPresets.Items.Count - 1;
            cmbEqualizerPresets.SelectionChanged += cmbEqualizerPresets_SelectionChanged;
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
            //cmbEqualizerPresets.SelectedIndex = cmbEqualizerPresets.Items.Count - 1;

            var slider = (Slider)sender;
            int band = int.Parse(slider.Tag.ToString());

            if (!isDraggind)
            {
                MainWindow.playerControl.audioControl.SetBandGain(band, (float)Math.Round(slider.Value, 2));
            }

            if (cmbEqualizerPresets.SelectedIndex == cmbEqualizerPresets.Items.Count - 1)
            {
                MainWindow.playerControl.audioControl.presets.Last().GainDB1 = (float)sl0.Value;
                MainWindow.playerControl.audioControl.presets.Last().GainDB2 = (float)sl1.Value;
                MainWindow.playerControl.audioControl.presets.Last().GainDB3 = (float)sl2.Value;
                MainWindow.playerControl.audioControl.presets.Last().GainDB4 = (float)sl3.Value;
                MainWindow.playerControl.audioControl.presets.Last().GainDB5 = (float)sl4.Value;
                MainWindow.playerControl.audioControl.presets.Last().GainDB6 = (float)sl5.Value;
                MainWindow.playerControl.audioControl.presets.Last().GainDB7 = (float)sl6.Value;
                MainWindow.playerControl.audioControl.presets.Last().GainDB8 = (float)sl7.Value;
                MainWindow.playerControl.audioControl.presets.Last().GainDB9 = (float)sl8.Value;
            }

            //cmbEqualizerPresets.SelectionChanged += cmbEqualizerPresets_SelectionChanged;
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
