using AutoPartsApp.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace AutoPartsApp.Controls;

/// <summary>
/// ContentControl с анимированными переходами между контентом
/// </summary>
public class AnimatedContentControl : ContentControl
{
    private IAnimationService? _animationService;

    public static readonly DependencyProperty AnimationServiceProperty =
        DependencyProperty.Register(nameof(AnimationService), typeof(IAnimationService), typeof(AnimatedContentControl),
            new PropertyMetadata(null, OnAnimationServiceChanged));

    /// <summary>
    /// Сервис анимаций для переходов
    /// </summary>
    public IAnimationService? AnimationService
    {
        get => (IAnimationService?)GetValue(AnimationServiceProperty);
        set => SetValue(AnimationServiceProperty, value);
    }

    protected override void OnContentChanged(object oldContent, object newContent)
    {
        // Всегда вызываем базовый метод чтобы WPF корректно обновил контент
        base.OnContentChanged(oldContent, newContent);
    }

    private static void OnAnimationServiceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is AnimatedContentControl control)
        {
            control._animationService = e.NewValue as IAnimationService;
        }
    }

    public AnimatedContentControl()
    {
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        // Если AnimationService не установлен, пытаемся найти его в DataContext или ресурсах
        if (_animationService == null)
        {
            _animationService = TryFindAnimationService();
        }
    }

    private IAnimationService? TryFindAnimationService()
    {
        // Пытаемся получить сервис из App.Services
        try
        {
            return App.Services?.GetRequiredService<IAnimationService>();
        }
        catch
        {
            return null;
        }
    }
}