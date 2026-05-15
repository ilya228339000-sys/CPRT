using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace AutoPartsApp.Animations;

/// <summary>
/// Класс для управления эффектами масштабирования
/// </summary>
public class ScaleEffects
{
    private readonly StoryboardFactory _storyboardFactory;

    public ScaleEffects(StoryboardFactory storyboardFactory)
    {
        _storyboardFactory = storyboardFactory;
    }

    /// <summary>
    /// Применение эффекта масштабирования при нажатии
    /// </summary>
    public void ApplyPressEffect(FrameworkElement element)
    {
        if (element == null) return;

        SetupElementTransforms(element);

        element.PreviewMouseLeftButtonDown += OnMouseDown;
        element.PreviewMouseLeftButtonUp += OnMouseUp;
        element.MouseLeave += OnMouseLeave; // Сброс при уходе мыши
    }

    /// <summary>
    /// Удаление эффекта масштабирования
    /// </summary>
    public void RemovePressEffect(FrameworkElement element)
    {
        if (element == null) return;

        element.PreviewMouseLeftButtonDown -= OnMouseDown;
        element.PreviewMouseLeftButtonUp -= OnMouseUp;
        element.MouseLeave -= OnMouseLeave;
    }

    /// <summary>
    /// Анимация масштабирования вниз
    /// </summary>
    public void ScaleDown(FrameworkElement element)
    {
        if (element == null) return;

        var scaleDown = _storyboardFactory.CreateScaleDown();
        Storyboard.SetTarget(scaleDown, element);
        scaleDown.Begin();
    }

    /// <summary>
    /// Анимация масштабирования вверх
    /// </summary>
    public void ScaleUp(FrameworkElement element)
    {
        if (element == null) return;

        var scaleUp = _storyboardFactory.CreateScaleUp();
        Storyboard.SetTarget(scaleUp, element);
        scaleUp.Begin();
    }

    private void OnMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement element)
        {
            ScaleDown(element);
        }
    }

    private void OnMouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement element)
        {
            ScaleUp(element);
        }
    }

    private void OnMouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (sender is FrameworkElement element)
        {
            // Возвращаем нормальный размер при уходе мыши
            ScaleUp(element);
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
}