using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace RestaurantPOS.Desktop.Controls;

/// <summary>Cross-fades and slides main shell content when the view model changes.</summary>
public sealed class AnimatedContentControl : ContentControl
{
    private Storyboard? _enterStoryboard;

    public AnimatedContentControl()
    {
        Loaded += (_, _) => PlayEnterAnimation();
    }

    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);

        if (newContent is null)
        {
            return;
        }

        if (!IsLoaded)
        {
            Opacity = 1;
            RenderTransform = Transform.Identity;
            return;
        }

        PlayEnterAnimation();
    }

    private void PlayEnterAnimation()
    {
        if (Content is null)
        {
            return;
        }

        Opacity = 0;
        RenderTransformOrigin = new Point(0.5, 0.5);
        RenderTransform = new TranslateTransform { X = 28 };

        _enterStoryboard?.Stop();
        _enterStoryboard = new Storyboard
        {
            Children =
            {
                new DoubleAnimation
                {
                    To = 1,
                    Duration = TimeSpan.FromMilliseconds(220),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                },
                new DoubleAnimation
                {
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(320),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                },
            },
        };

        Storyboard.SetTarget(_enterStoryboard.Children[0], this);
        Storyboard.SetTargetProperty(_enterStoryboard.Children[0], new PropertyPath(OpacityProperty));

        Storyboard.SetTarget(_enterStoryboard.Children[1], this);
        Storyboard.SetTargetProperty(
            _enterStoryboard.Children[1],
            new PropertyPath("(UIElement.RenderTransform).(TranslateTransform.X)"));

        _enterStoryboard.Begin();
    }

    protected override void OnContentTemplateChanged(DataTemplate? oldContentTemplate, DataTemplate? newContentTemplate)
    {
        base.OnContentTemplateChanged(oldContentTemplate, newContentTemplate);
        Opacity = 1;
        RenderTransform = Transform.Identity;
    }
}