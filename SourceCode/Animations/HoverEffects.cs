using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace AutoPartsApp.Animations;

/// <summary>
/// Класс для управления hover эффектами
/// </summary>
public class HoverEffects
{
    private readonly StoryboardFactory _storyboardFactory;

    public HoverEffects(StoryboardFactory storyboardFactory)
    {
        _storyboardFactory = storyboardFactory;
    }

    /// <summary>
    /// Применение hover эффекта к элементу
    /// </summary>
    public void ApplyHoverEffect(FrameworkElement element)
    {
        if (element == null) return;

        // Настройка RenderTransform если его нет
        SetupElementTransforms(element);

        // Настройка фона если его нет
        SetupElementBackground(element);

        // Добавляем обработчики событий мыши
        element.MouseEnter += OnMouseEnter;
        element.MouseLeave += OnMouseLeave;
    }

    /// <summary>
    /// Удаление hover эффекта с элемента
    /// </summary>
    public void RemoveHoverEffect(FrameworkElement element)
    {
        if (element == null) return;

        element.MouseEnter -= OnMouseEnter;
        element.MouseLeave -= OnMouseLeave;
    }

    private void OnMouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (sender is FrameworkElement element)
        {
            var hoverIn = _storyboardFactory.CreateHoverIn();
            Storyboard.SetTarget(hoverIn, element);
            hoverIn.Begin();
        }
    }

    private void OnMouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (sender is FrameworkElement element)
        {
            var hoverOut = _storyboardFactory.CreateHoverOut();
            Storyboard.SetTarget(hoverOut, element);
            hoverOut.Begin();
        }
    }

    private void SetupElementTransforms(FrameworkElement element)
    {
        if (element.RenderTransform == null || element.RenderTransform == Transform.Identity)
        {
            var transformGroup = new TransformGroup();
            transformGroup.Children.Add(new ScaleTransform(1, 1));
            transformGroup.Children.Add(new RotateTransform(0));
            element.RenderTransform = transformGroup;
            element.RenderTransformOrigin = new Point(0.5, 0.5);
        }
    }

    private void SetupElementBackground(FrameworkElement element)
    {
        // Проверяем, есть ли уже фон
        var backgroundProperty = element.GetType().GetProperty("Background");
        if (backgroundProperty != null)
        {
            var currentBackground = backgroundProperty.GetValue(element);
            if (currentBackground == null)
            {
                backgroundProperty.SetValue(element, new SolidColorBrush(Colors.Transparent));
            }
        }
    }
}