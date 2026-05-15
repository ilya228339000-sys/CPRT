using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace AutoPartsApp.Animations;

/// <summary>
/// Менеджер для управления переходами между контентом
/// </summary>
public class ContentTransitionManager
{
    private readonly StoryboardFactory _storyboardFactory;
    private readonly Dictionary<ContentControl, Storyboard> _activeTransitions;

    public ContentTransitionManager(StoryboardFactory storyboardFactory)
    {
        _storyboardFactory = storyboardFactory;
        _activeTransitions = new Dictionary<ContentControl, Storyboard>();
    }

    /// <summary>
    /// Анимированный переход между контентом
    /// </summary>
    public async Task AnimateContentTransition(ContentControl contentControl, object newContent)
    {
        if (contentControl == null) return;

        // Прерываем предыдущую анимацию если она есть
        if (_activeTransitions.ContainsKey(contentControl))
        {
            _activeTransitions[contentControl].Stop();
            _activeTransitions.Remove(contentControl);
        }

        var oldContent = contentControl.Content as FrameworkElement;
        
        // Если старого контента нет, просто показываем новый с fade-in
        if (oldContent == null)
        {
            contentControl.Content = newContent;
            if (newContent is FrameworkElement newElement)
            {
                await FadeInContent(newElement);
            }
            return;
        }

        // Fade-out старого контента
        await FadeOutContent(oldContent);
        
        // Устанавливаем новый контент
        contentControl.Content = newContent;
        
        // Fade-in нового контента
        if (newContent is FrameworkElement newFrameworkElement)
        {
            await FadeInContent(newFrameworkElement);
        }
    }

    /// <summary>
    /// Fade-out анимация для элемента
    /// </summary>
    private async Task FadeOutContent(FrameworkElement element)
    {
        var fadeOut = _storyboardFactory.CreateFadeOut();
        Storyboard.SetTarget(fadeOut, element);
        
        var tcs = new TaskCompletionSource<bool>();
        fadeOut.Completed += (s, e) => tcs.SetResult(true);
        
        fadeOut.Begin();
        await tcs.Task;
    }

    /// <summary>
    /// Fade-in анимация для элемента
    /// </summary>
    private async Task FadeInContent(FrameworkElement element)
    {
        element.Opacity = 0;
        
        var fadeIn = _storyboardFactory.CreateFadeIn();
        Storyboard.SetTarget(fadeIn, element);
        
        var tcs = new TaskCompletionSource<bool>();
        fadeIn.Completed += (s, e) => tcs.SetResult(true);
        
        fadeIn.Begin();
        await tcs.Task;
    }

    /// <summary>
    /// Мгновенный переход без анимации
    /// </summary>
    public void InstantTransition(ContentControl contentControl, object newContent)
    {
        if (contentControl == null) return;

        // Прерываем активную анимацию
        if (_activeTransitions.ContainsKey(contentControl))
        {
            _activeTransitions[contentControl].Stop();
            _activeTransitions.Remove(contentControl);
        }

        contentControl.Content = newContent;
        
        if (newContent is FrameworkElement element)
        {
            element.Opacity = 1.0;
        }
    }

    /// <summary>
    /// Очистка ресурсов
    /// </summary>
    public void Dispose()
    {
        foreach (var storyboard in _activeTransitions.Values)
        {
            storyboard.Stop();
        }
        _activeTransitions.Clear();
    }
}