using AutoPartsApp.Controls;
using System.Windows;
using System.Windows.Controls;

namespace AutoPartsApp.Animations;

/// <summary>
/// Класс для управления анимациями загрузки
/// </summary>
public class LoadingAnimation
{
    private readonly Dictionary<FrameworkElement, LoadingOverlay> _activeOverlays;

    public LoadingAnimation()
    {
        _activeOverlays = new Dictionary<FrameworkElement, LoadingOverlay>();
    }

    /// <summary>
    /// Показать индикатор загрузки над контейнером
    /// </summary>
    public async Task ShowLoadingIndicator(FrameworkElement container, string? loadingText = null)
    {
        if (container == null) return;

        // Если уже есть активный оверлей, не создаем новый
        if (_activeOverlays.ContainsKey(container)) return;

        var overlay = CreateLoadingOverlay(loadingText);
        _activeOverlays[container] = overlay;

        // Добавляем оверлей в контейнер
        if (container is Panel panel)
        {
            panel.Children.Add(overlay);
            Panel.SetZIndex(overlay, int.MaxValue);
        }
        else if (container is Grid grid)
        {
            grid.Children.Add(overlay);
            Grid.SetRowSpan(overlay, grid.RowDefinitions.Count > 0 ? grid.RowDefinitions.Count : 1);
            Grid.SetColumnSpan(overlay, grid.ColumnDefinitions.Count > 0 ? grid.ColumnDefinitions.Count : 1);
            Panel.SetZIndex(overlay, int.MaxValue);
        }
        else if (container is ContentControl contentControl)
        {
            // Для ContentControl создаем Grid-обертку
            var wrapper = new Grid();
            var originalContent = contentControl.Content;
            
            contentControl.Content = wrapper;
            
            if (originalContent is UIElement originalElement)
            {
                wrapper.Children.Add(originalElement);
            }
            
            wrapper.Children.Add(overlay);
            Panel.SetZIndex(overlay, int.MaxValue);
        }

        await overlay.ShowAsync();
    }

    /// <summary>
    /// Скрыть индикатор загрузки с контейнера
    /// </summary>
    public async Task HideLoadingIndicator(FrameworkElement container)
    {
        if (container == null || !_activeOverlays.ContainsKey(container)) return;

        var overlay = _activeOverlays[container];
        _activeOverlays.Remove(container);

        await overlay.HideAsync();

        // Удаляем оверлей из контейнера
        if (overlay.Parent is Panel panel)
        {
            panel.Children.Remove(overlay);
        }
        else if (overlay.Parent is Grid grid)
        {
            grid.Children.Remove(overlay);
        }
    }

    /// <summary>
    /// Мгновенно скрыть все индикаторы загрузки
    /// </summary>
    public void HideAllLoadingIndicators()
    {
        var overlays = _activeOverlays.Values.ToList();
        _activeOverlays.Clear();

        foreach (var overlay in overlays)
        {
            overlay.HideInstant();
            
            if (overlay.Parent is Panel panel)
            {
                panel.Children.Remove(overlay);
            }
        }
    }

    /// <summary>
    /// Проверить, показан ли индикатор загрузки для контейнера
    /// </summary>
    public bool IsLoadingIndicatorVisible(FrameworkElement container)
    {
        return container != null && _activeOverlays.ContainsKey(container);
    }

    /// <summary>
    /// Обновить текст загрузки для активного индикатора
    /// </summary>
    public void UpdateLoadingText(FrameworkElement container, string newText)
    {
        if (container != null && _activeOverlays.ContainsKey(container))
        {
            _activeOverlays[container].LoadingText = newText;
        }
    }

    private LoadingOverlay CreateLoadingOverlay(string? loadingText)
    {
        var overlay = new LoadingOverlay();
        
        if (!string.IsNullOrEmpty(loadingText))
        {
            overlay.LoadingText = loadingText;
        }

        return overlay;
    }

    /// <summary>
    /// Очистка ресурсов
    /// </summary>
    public void Dispose()
    {
        HideAllLoadingIndicators();
    }
}