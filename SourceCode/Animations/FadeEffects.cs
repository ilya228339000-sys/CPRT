using System.Windows;
using System.Windows.Media.Animation;

namespace AutoPartsApp.Animations;

/// <summary>
/// Класс для управления fade эффектами
/// </summary>
public class FadeEffects
{
    private readonly StoryboardFactory _storyboardFactory;

    public FadeEffects(StoryboardFactory storyboardFactory)
    {
        _storyboardFactory = storyboardFactory;
    }

    /// <summary>
    /// Fade-in анимация для элемента
    /// </summary>
    public async Task FadeIn(FrameworkElement element, TimeSpan? duration = null)
    {
        if (element == null) return;

        element.Opacity = 0;
        element.Visibility = Visibility.Visible;

        var fadeIn = duration.HasValue 
            ? CreateCustomFadeIn(duration.Value)
            : _storyboardFactory.CreateFadeIn();
        
        Storyboard.SetTarget(fadeIn, element);
        
        var tcs = new TaskCompletionSource<bool>();
        fadeIn.Completed += (s, e) => tcs.SetResult(true);
        
        fadeIn.Begin();
        await tcs.Task;
    }

    /// <summary>
    /// Fade-out анимация для элемента
    /// </summary>
    public async Task FadeOut(FrameworkElement element, TimeSpan? duration = null)
    {
        if (element == null) return;

        var fadeOut = duration.HasValue 
            ? CreateCustomFadeOut(duration.Value)
            : _storyboardFactory.CreateFadeOut();
        
        Storyboard.SetTarget(fadeOut, element);
        
        var tcs = new TaskCompletionSource<bool>();
        fadeOut.Completed += (s, e) =>
        {
            element.Visibility = Visibility.Collapsed;
            tcs.SetResult(true);
        };
        
        fadeOut.Begin();
        await tcs.Task;
    }

    /// <summary>
    /// Fade-in/out переход между элементами
    /// </summary>
    public async Task CrossFade(FrameworkElement fromElement, FrameworkElement toElement, TimeSpan? duration = null)
    {
        if (toElement == null) return;

        var effectiveDuration = duration ?? AnimationParameters.FadeDuration;
        
        // Запускаем fade-out и fade-in одновременно
        var fadeOutTask = fromElement != null ? FadeOut(fromElement, effectiveDuration) : Task.CompletedTask;
        var fadeInTask = FadeIn(toElement, effectiveDuration);

        await Task.WhenAll(fadeOutTask, fadeInTask);
    }

    /// <summary>
    /// Пульсирующий эффект
    /// </summary>
    public void Pulse(FrameworkElement element, int pulseCount = 3)
    {
        if (element == null) return;

        var storyboard = new Storyboard();
        var opacityAnimation = new DoubleAnimation
        {
            From = 1.0,
            To = 0.3,
            Duration = TimeSpan.FromMilliseconds(300),
            RepeatBehavior = new RepeatBehavior(pulseCount),
            AutoReverse = true,
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
        };

        Storyboard.SetTarget(opacityAnimation, element);
        Storyboard.SetTargetProperty(opacityAnimation, new PropertyPath("Opacity"));

        storyboard.Children.Add(opacityAnimation);
        storyboard.Begin();
    }

    /// <summary>
    /// Мерцающий эффект для привлечения внимания
    /// </summary>
    public void Blink(FrameworkElement element, TimeSpan duration)
    {
        if (element == null) return;

        var storyboard = new Storyboard();
        var opacityAnimation = new DoubleAnimation
        {
            From = 1.0,
            To = 0.0,
            Duration = TimeSpan.FromMilliseconds(200),
            RepeatBehavior = new RepeatBehavior(duration),
            AutoReverse = true
        };

        Storyboard.SetTarget(opacityAnimation, element);
        Storyboard.SetTargetProperty(opacityAnimation, new PropertyPath("Opacity"));

        storyboard.Children.Add(opacityAnimation);
        storyboard.Begin();
    }

    private Storyboard CreateCustomFadeIn(TimeSpan duration)
    {
        var storyboard = new Storyboard();
        var opacityAnimation = new DoubleAnimation
        {
            From = 0.0,
            To = 1.0,
            Duration = duration,
            EasingFunction = AnimationParameters.FadeEasing
        };

        Storyboard.SetTargetProperty(opacityAnimation, new PropertyPath("Opacity"));
        storyboard.Children.Add(opacityAnimation);
        return storyboard;
    }

    private Storyboard CreateCustomFadeOut(TimeSpan duration)
    {
        var storyboard = new Storyboard();
        var opacityAnimation = new DoubleAnimation
        {
            From = 1.0,
            To = 0.0,
            Duration = duration,
            EasingFunction = AnimationParameters.FadeEasing
        };

        Storyboard.SetTargetProperty(opacityAnimation, new PropertyPath("Opacity"));
        storyboard.Children.Add(opacityAnimation);
        return storyboard;
    }
}