using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace AutoPartsApp.Controls;

/// <summary>
/// Контрол анимированного колеса
/// </summary>
public partial class AnimatedWheel : UserControl
{
    private bool _isAnimating;

    public static readonly DependencyProperty IsAnimatingProperty =
        DependencyProperty.Register(nameof(IsAnimating), typeof(bool), typeof(AnimatedWheel),
            new PropertyMetadata(true, OnIsAnimatingChanged));

    public static readonly DependencyProperty AnimationSpeedProperty =
        DependencyProperty.Register(nameof(AnimationSpeed), typeof(double), typeof(AnimatedWheel),
            new PropertyMetadata(1.0, OnAnimationSpeedChanged));

    public static readonly DependencyProperty WheelSizeProperty =
        DependencyProperty.Register(nameof(WheelSize), typeof(double), typeof(AnimatedWheel),
            new PropertyMetadata(60.0, OnWheelSizeChanged));

    /// <summary>
    /// Включена ли анимация
    /// </summary>
    public bool IsAnimating
    {
        get => (bool)GetValue(IsAnimatingProperty);
        set => SetValue(IsAnimatingProperty, value);
    }

    /// <summary>
    /// Скорость анимации (множитель)
    /// </summary>
    public double AnimationSpeed
    {
        get => (double)GetValue(AnimationSpeedProperty);
        set => SetValue(AnimationSpeedProperty, value);
    }

    /// <summary>
    /// Размер колеса
    /// </summary>
    public double WheelSize
    {
        get => (double)GetValue(WheelSizeProperty);
        set => SetValue(WheelSizeProperty, value);
    }

    public AnimatedWheel()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (IsAnimating)
        {
            StartAnimation();
        }
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        StopAnimation();
    }

    private static void OnIsAnimatingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is AnimatedWheel wheel)
        {
            if ((bool)e.NewValue)
                wheel.StartAnimation();
            else
                wheel.StopAnimation();
        }
    }

    private static void OnAnimationSpeedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is AnimatedWheel wheel && wheel._isAnimating)
        {
            wheel.StopAnimation();
            wheel.StartAnimation();
        }
    }

    private static void OnWheelSizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is AnimatedWheel wheel)
        {
            var size = (double)e.NewValue;
            wheel.Width = size;
            wheel.Height = size;
            wheel.UpdateWheelSize(size);
        }
    }

    /// <summary>
    /// Запуск анимации вращения
    /// </summary>
    public void StartAnimation()
    {
        if (_isAnimating) return;

        var rotateAnimation = new DoubleAnimation
        {
            From = 0,
            To = 360,
            Duration = TimeSpan.FromSeconds(4.0 / Math.Max(0.1, AnimationSpeed)),
            RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = null
        };

        WheelRotation.BeginAnimation(RotateTransform.AngleProperty, rotateAnimation);
        _isAnimating = true;
    }

    /// <summary>
    /// Остановка анимации
    /// </summary>
    public void StopAnimation()
    {
        if (!_isAnimating) return;

        WheelRotation.BeginAnimation(RotateTransform.AngleProperty, null);
        _isAnimating = false;
    }

    /// <summary>
    /// Получение текущего угла поворота
    /// </summary>
    public double GetRotationAngle()
    {
        return WheelRotation.Angle;
    }

    private void UpdateWheelSize(double size)
    {
        // Обновляем размеры всех элементов пропорционально
        var scale = size / 60.0;
        
        WheelBase.Width = size;
        WheelBase.Height = size;
        
        var centerPoint = size / 2;
        WheelRotation.CenterX = centerPoint;
        WheelRotation.CenterY = centerPoint;

        // Обновляем Canvas и его элементы
        var canvas = (Canvas)FindName("Canvas");
        if (canvas != null)
        {
            canvas.Width = size;
            canvas.Height = size;
        }
    }
}