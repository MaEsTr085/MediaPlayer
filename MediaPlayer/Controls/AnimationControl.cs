using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows;

namespace MediaPlayer.Controls
{
    public static class AnimationControl
    {
        private static bool isAnimating = false;

        public async static Task AnimateColumnWidth(ColumnDefinition columnDefinition, double from, double to, TimeSpan duration, IEasingFunction ease)
        {
            //var taskCompletionSource = new TaskCompletionSource<bool>();

            //var storyboard = new Storyboard();

            //var animation = new DoubleAnimation();
            //animation.EasingFunction = ease;
            //animation.Duration = new Duration(duration);
            //storyboard.Children.Add(animation);
            //animation.From = from;
            //animation.To = to;
            //animation.BeginTime = TimeSpan.FromMilliseconds(150);

            //var columnDefinitionDoubleAnimationAdapter = new ColumnDefinitionDoubleAnimationAdapter(columnDefinition);

            //Storyboard.SetTarget(animation, columnDefinitionDoubleAnimationAdapter);
            //Storyboard.SetTargetProperty(animation, new PropertyPath(ColumnDefinitionDoubleAnimationAdapter.WidthProperty));

            //storyboard.Completed += (a, b) =>
            //{
            //    taskCompletionSource.SetResult(true);
            //};

            //storyboard.Begin();

            //await taskCompletionSource.Task;

            var tcs = new TaskCompletionSource<bool>();

            // Отменяем предыдущие анимации
            columnDefinition.BeginAnimation(ColumnDefinition.WidthProperty, null);

            var storyboard = new Storyboard();
            var animation = new DoubleAnimation
            {
                From = from,
                To = to,
                Duration = duration,
                EasingFunction = ease,
                BeginTime = TimeSpan.Zero,
                FillBehavior = FillBehavior.Stop
            };

            var adapter = new ColumnDefinitionDoubleAnimationAdapter(columnDefinition);

            Storyboard.SetTarget(animation, adapter);
            Storyboard.SetTargetProperty(animation, new PropertyPath(ColumnDefinitionDoubleAnimationAdapter.WidthProperty));

            storyboard.Children.Add(animation);
            storyboard.Completed += (s, e) => tcs.TrySetResult(true);

            storyboard.Begin();
            await tcs.Task;

            // Фиксируем конечное значение
            columnDefinition.Width = new GridLength(to, GridUnitType.Pixel);
        }

        public async static Task AnimateRowHeight(RowDefinition rowDefinition, double from, double to, TimeSpan duration, IEasingFunction ease)
        {
            var taskCompletionSource = new TaskCompletionSource<bool>();

            var storyboard = new Storyboard();

            var animation = new DoubleAnimation();
            animation.EasingFunction = ease;
            animation.Duration = new Duration(duration);
            storyboard.Children.Add(animation);
            animation.From = from;
            animation.To = to;

            var rowDefinitionDoubleAnimationAdapter = new RowDefinitionDoubleAnimationAdapter(rowDefinition);

            Storyboard.SetTarget(animation, rowDefinitionDoubleAnimationAdapter);
            Storyboard.SetTargetProperty(animation, new PropertyPath(RowDefinitionDoubleAnimationAdapter.HeightProperty));

            storyboard.Completed += (a, b) =>
            {
                taskCompletionSource.SetResult(true);
            };

            storyboard.Begin();

            await taskCompletionSource.Task;
        }
    }
}
