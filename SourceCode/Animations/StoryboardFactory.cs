using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace AutoPartsApp.Animations;

/// <summary>
/// Фабрика для создания анимационных Storyboard объектов
/// </summary>
public class StoryboardFactory
{
    private readonly double _speedMultiplier;

    public StoryboardFactory(double speedMultiplier = 1.0)
    {
        _speedMultiplier = Math.Max(0.1, Math.Min(5.0, speedMultiplier));
    }

    /// <summary>
    /// Создание анимации вращения колеса
    /// </summary>
    public Storyboard CreateWheelRotation()
    {
        var storyboard = new Storyboard();
        var rotateAnimation = new DoubleAnimation
        {
            From = 0,
            To = 360,
            Duration = TimeSpan.FromMilliseconds(AnimationParameters.WheelRotationDuration.TotalMilliseconds / _speedMultiplier),
            RepeatBehavior = AnimationParameters.WheelRepeat,
            EasingFunction = null // Линейная анимация
        };

        Storyboard.SetTargetProperty(rotateAnimation,
            new PropertyPath("(UIElement.RenderTransform).(RotateTransform.Angle)"));

        storyboard.Children.Add(rotateAnimation);
        return storyboard;
    }

    /// <summary>
    /// Создание hover-in анимации
    /// </summary>
    public Storyboard CreateHoverIn()
    {
        var storyboard = new Storyboard();
        var colorAnimation = new ColorAnimation
        {
            To = (Color)ColorConverter.ConvertFromString(AnimationParameters.HoverColor),
            Duration = TimeSpan.FromMilliseconds(AnimationParameters.HoverDuration.TotalMilliseconds / _speedMultiplier),
            EasingFunction = AnimationParameters.HoverEasing
        };

        Storyboard.SetTargetProperty(colorAnimation,
            new PropertyPath("(Panel.Background).(SolidColorBrush.Color)"));

        storyboard.Children.Add(colorAnimation);
        return storyboard;
    }

    /// <summary>
    /// Создание hover-out анимации
    /// </summary>
    public Storyboard CreateHoverOut()
    {
        var storyboard = new Storyboard();
        var colorAnimation = new ColorAnimation
        {
            To = Colors.Transparent,
            Duration = TimeSpan.FromMilliseconds(AnimationParameters.HoverDuration.TotalMilliseconds / _speedMultiplier),
            EasingFunction = AnimationParameters.HoverEasing
        };

        Storyboard.SetTargetProperty(colorAnimation,
            new PropertyPath("(Panel.Background).(SolidColorBrush.Color)"));

        storyboard.Children.Add(colorAnimation);
        return storyboard;
    }

    /// <summary>
    /// Создание анимации масштабирования вниз
    /// </summary>
    public Storyboard CreateScaleDown()
    {
        var storyboard = new Storyboard();

        var scaleXAnimation = new DoubleAnimation
        {
            To = AnimationParameters.ScaleDownFactor,
            Duration = TimeSpan.FromMilliseconds(AnimationParameters.ScaleDuration.TotalMilliseconds / _speedMultiplier),
            EasingFunction = AnimationParameters.ScaleEasing
        };

        var scaleYAnimation = new DoubleAnimation
        {
            To = AnimationParameters.ScaleDownFactor,
            Duration = TimeSpan.FromMilliseconds(AnimationParameters.ScaleDuration.TotalMilliseconds / _speedMultiplier),
            EasingFunction = AnimationParameters.ScaleEasing
        };

        Storyboard.SetTargetProperty(scaleXAnimation,
            new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[0].(ScaleTransform.ScaleX)"));
        Storyboard.SetTargetProperty(scaleYAnimation,
            new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[0].(ScaleTransform.ScaleY)"));

        storyboard.Children.Add(scaleXAnimation);
        storyboard.Children.Add(scaleYAnimation);
        return storyboard;
    }

    /// <summary>
    /// Создание анимации масштабирования вверх
    /// </summary>
    public Storyboard CreateScaleUp()
    {
        var storyboard = new Storyboard();

        var scaleXAnimation = new DoubleAnimation
        {
            To = 1.0,
            Duration = TimeSpan.FromMilliseconds(AnimationParameters.ScaleDuration.TotalMilliseconds / _speedMultiplier),
            EasingFunction = AnimationParameters.ScaleEasing
        };

        var scaleYAnimation = new DoubleAnimation
        {
            To = 1.0,
            Duration = TimeSpan.FromMilliseconds(AnimationParameters.ScaleDuration.TotalMilliseconds / _speedMultiplier),
            EasingFunction = AnimationParameters.ScaleEasing
        };

        Storyboard.SetTargetProperty(scaleXAnimation,
            new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[0].(ScaleTransform.ScaleX)"));
        Storyboard.SetTargetProperty(scaleYAnimation,
            new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[0].(ScaleTransform.ScaleY)"));

        storyboard.Children.Add(scaleXAnimation);
        storyboard.Children.Add(scaleYAnimation);
        return storyboard;
    }

    /// <summary>
    /// Создание fade-in анимации
    /// </summary>
    public Storyboard CreateFadeIn()
    {
        var storyboard = new Storyboard();
        var opacityAnimation = new DoubleAnimation
        {
            From = 0.0,
            To = 1.0,
            Duration = TimeSpan.FromMilliseconds(AnimationParameters.FadeDuration.TotalMilliseconds / _speedMultiplier),
            EasingFunction = AnimationParameters.FadeEasing
        };

        Storyboard.SetTargetProperty(opacityAnimation,
            new PropertyPath("Opacity"));

        storyboard.Children.Add(opacityAnimation);
        return storyboard;
    }

    /// <summary>
    /// Создание fade-out анимации
    /// </summary>
    public Storyboard CreateFadeOut()
    {
        var storyboard = new Storyboard();
        var opacityAnimation = new DoubleAnimation
        {
            From = 1.0,
            To = 0.0,
            Duration = TimeSpan.FromMilliseconds(AnimationParameters.FadeOutDuration.TotalMilliseconds / _speedMultiplier),
            EasingFunction = AnimationParameters.FadeEasing
        };

        Storyboard.SetTargetProperty(opacityAnimation,
            new PropertyPath("Opacity"));

        storyboard.Children.Add(opacityAnimation);
        return storyboard;
    }

    /// <summary>
    /// Создание анимации вращения для индикатора загрузки
    /// </summary>
    public Storyboard CreateLoadingSpinner()
    {
        var storyboard = new Storyboard();
        var rotateAnimation = new DoubleAnimation
        {
            From = 0,
            To = 360,
            Duration = TimeSpan.FromMilliseconds(AnimationParameters.LoadingSpinDuration.TotalMilliseconds / _speedMultiplier),
            RepeatBehavior = AnimationParameters.LoadingRepeat,
            EasingFunction = null // Линейная анимация
        };

        Storyboard.SetTargetProperty(rotateAnimation,
            new PropertyPath("(UIElement.RenderTransform).(RotateTransform.Angle)"));

        storyboard.Children.Add(rotateAnimation);
        return storyboard;
    }
}