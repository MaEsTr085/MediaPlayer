using System;
using System.Collections.Generic;
using System.Linq;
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
    }
}
