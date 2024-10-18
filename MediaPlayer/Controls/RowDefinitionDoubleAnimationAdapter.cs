using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace MediaPlayer.Controls
{
    class RowDefinitionDoubleAnimationAdapter : Control
    {
        public static readonly DependencyProperty HeightProperty = DependencyProperty.Register(nameof(Height), typeof(double), typeof(RowDefinitionDoubleAnimationAdapter), new PropertyMetadata((double)0, HeightChanged));

        private static void HeightChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var rowDefinitionDoubleAnimationAdapter = (RowDefinitionDoubleAnimationAdapter)d;
            rowDefinitionDoubleAnimationAdapter.Height = (double)e.NewValue;
        }

        private RowDefinition _RowDefinition;

        public RowDefinitionDoubleAnimationAdapter(RowDefinition rowDefinition)
        {
            _RowDefinition = rowDefinition;
        }

        public double Height
        {
            get
            {
                return (double)GetValue(HeightProperty);
            }
            set
            {
                SetValue(HeightProperty, value);
                _RowDefinition.Height = new GridLength(value);
            }
        }
    }
}
