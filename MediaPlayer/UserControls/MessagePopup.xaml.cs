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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MediaPlayer.UserControls
{
    /// <summary>
    /// Логика взаимодействия для MessagePopup.xaml
    /// </summary>
    public partial class MessagePopup : UserControl
    {
        bool isHovered = false;
        bool isCanceled = false;

        public MessagePopup()
        {
            InitializeComponent();
        }

        public void Show(string message, int displayTime = 3000)
        {
            Visibility = Visibility.Visible;
            MessageText.Text = message;

            var opacityAnim = new DoubleAnimation
            {
                To = 1,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            var scaleAnim = new DoubleAnimation
            {
                To = 1,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new ElasticEase { EasingMode = EasingMode.EaseOut, Oscillations = 1 }
            };

            PopupBorder.BeginAnimation(OpacityProperty, opacityAnim);
            PopupBorder.RenderTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
            PopupBorder.RenderTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);

            // Автоматическое скрытие через указанное время
            Task.Delay(displayTime).ContinueWith(_ =>
            {
                isCanceled = true;

                if (!isHovered)
                    Dispatcher.Invoke(() => Hide());
            });
        }

        public void Hide()
        {
            var opacityAnim = new DoubleAnimation
            {
                To = 0,
                Duration = TimeSpan.FromMilliseconds(200),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };

            opacityAnim.Completed += (s, e) => Visibility = Visibility.Collapsed;

            PopupBorder.BeginAnimation(OpacityProperty, opacityAnim);
        }

        private void PopupBorder_MouseEnter(object sender, MouseEventArgs e)
        {
            isHovered = true;
        }

        private void PopupBorder_MouseLeave(object sender, MouseEventArgs e)
        {
            isHovered = false;

            if (isCanceled)
                Dispatcher.Invoke(() => Hide());
        }
    }
}
