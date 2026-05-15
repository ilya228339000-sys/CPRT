using System.Windows;
using System.Windows.Media.Animation;

namespace AutoPartsApp.Animations;

/// <summary>
/// Константы и параметры для анимаций
/// </summary>
public static class AnimationParameters
{
    // Анимация колеса
    public static readonly TimeSpan WheelRotationDuration = TimeSpan.FromSeconds(4);
    public static readonly RepeatBehavior WheelRepeat = RepeatBehavior.Forever;

    // Hover эффекты
    public static readonly TimeSpan HoverDuration = TimeSpan.FromMilliseconds(200);
    public static readonly IEasingFunction HoverEasing = new QuadraticEase { EasingMode = EasingMode.EaseOut };

    // Масштабирование при нажатии
    public static readonly TimeSpan ScaleDuration = TimeSpan.FromMilliseconds(100);
    public static readonly double ScaleDownFactor = 0.95;
    public static readonly IEasingFunction ScaleEasing = new QuadraticEase { EasingMode = EasingMode.EaseInOut };

    // Fade переходы
    public static readonly TimeSpan FadeDuration = TimeSpan.FromMilliseconds(300);
    public static readonly TimeSpan FadeOutDuration = TimeSpan.FromMilliseconds(150);
    public static readonly IEasingFunction FadeEasing = new QuadraticEase { EasingMode = EasingMode.EaseOut };

    // Индикаторы загрузки
    public static readonly TimeSpan LoadingSpinDuration = TimeSpan.FromSeconds(1);
    public static readonly TimeSpan LoadingFadeOut = TimeSpan.FromMilliseconds(200);
    public static readonly RepeatBehavior LoadingRepeat = RepeatBehavior.Forever;

    // Цвета для hover эффектов
    public static readonly string HoverColor = "#E3F2FD";
    public static readonly string DefaultColor = "Transparent";

    // Производительность
    public static readonly int MinFPS = 20;
    public static readonly int TargetFPS = 30;
    public static readonly double MaxCpuThreshold = 5.0;
}