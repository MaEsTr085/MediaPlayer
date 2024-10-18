using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;

namespace MediaPlayer.Controls
{
    public class ColumnDefinitionDoubleAnimationAdapter : Control
    {
        public static readonly DependencyProperty WidthProperty = DependencyProperty.Register(nameof(Width), typeof(double), typeof(ColumnDefinitionDoubleAnimationAdapter), new PropertyMetadata((double)0, WidthChanged));

        private static void WidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var columnDefinitionDoubleAnimationAdapter = (ColumnDefinitionDoubleAnimationAdapter)d;
            columnDefinitionDoubleAnimationAdapter.Width = (double)e.NewValue;
        }

        private ColumnDefinition _ColumnDefinition;

        public ColumnDefinitionDoubleAnimationAdapter(ColumnDefinition columnDefinition)
        {
            _ColumnDefinition = columnDefinition;
        }

        public double Width
        {
            get
            {
                return (double)GetValue(WidthProperty);
            }
            set
            {
                SetValue(WidthProperty, value);
                _ColumnDefinition.Width = new GridLength(value);
            }
        }
    }
}
