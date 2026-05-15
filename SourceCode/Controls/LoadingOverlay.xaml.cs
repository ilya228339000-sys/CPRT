using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace AutoPartsApp.Controls;

/// <summary>
/// Контрол оверлея загрузки с анимированным спиннером
/// </summary>
public partial class LoadingOverlay : UserControl
{
    private Storyboard? _spinnerStoryboard;
    private DispatcherTimer? _additionalTextTimer;
    private bool _isShowing;

    public static readonly DependencyProperty LoadingTextProperty =
        DependencyProperty.Register(nameof(LoadingText), typeof(string), typeof(LoadingOverlay),
            new PropertyMetadata("Загрузка...", OnLoadingTextChanged));

    public static readonly DependencyProperty AdditionalTextProperty =
        DependencyProperty.Register(nameof(AdditionalText), typeof(string), typeof(LoadingOverlay),
            new PropertyMetadata("Загрузка данных...", OnAdditionalTextChanged));

    public static readonly DependencyProperty ShowAdditionalTextDelayProperty =
        DependencyProperty.Register(nameof(ShowAdditionalTextDelay), typeof(TimeSpan), typeof(LoadingOverlay),
            new PropertyMetadata(TimeSpan.FromSeconds(5)));

    /// <summary>
    /// Основной текст загрузки
    /// </summary>
    public string LoadingText
    {
        get => (string)GetValue(LoadingTextProperty);
        set => SetValue(LoadingTextProperty, value);
    }

    /// <summary>
    /// Дополнительный текст, показываемый через задержку
    /// </summary>
    public string AdditionalText
    {
        get => (string)GetValue(AdditionalTextProperty);
        set => SetValue(AdditionalTextProperty, value);
    }

    /// <summary>
    /// Задержка перед показом дополнительного текста
    /// </summary>
    public TimeSpan ShowAdditionalTextDelay
    {
        get => (TimeSpan)GetValue(ShowAdditionalTextDelayProperty);
        set => SetValue(ShowAdditionalTextDelayProperty, value);
    }

    public LoadingOverlay()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (_isShowing)
        {
            StartSpinnerAnimation();
        }
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        StopSpinnerAnimation();
        StopAdditionalTextTimer();
    }

    /// <summary>
    /// Показать индикатор загрузки
    /// </summary>
    public async Task ShowAsync()
    {
        if (_isShowing) return;

        _isShowing = true;
        Visibility = Visibility.Visible;
        Opacity = 0;

        // Fade-in анимация
        var fadeIn = new DoubleAnimation
        {
            From = 0,
            To = 1,
            Duration = TimeSpan.FromMilliseconds(200),
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
        };

        var tcs = new TaskCompletionSource<bool>();
        fadeIn.Completed += (s, e) => tcs.SetResult(true);

        BeginAnimation(OpacityProperty, fadeIn);
        StartSpinnerAnimation();
        StartAdditionalTextTimer();

        await tcs.Task;
    }

    /// <summary>
    /// Скрыть индикатор загрузки
    /// </summary>
    public async Task HideAsync()
    {
        if (!_isShowing) return;

        StopAdditionalTextTimer();
        HideAdditionalText();

        // Fade-out анимация
        var fadeOut = new DoubleAnimation
        {
            From = 1,
            To = 0,
            Duration = TimeSpan.FromMilliseconds(200),
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
        };

        var tcs = new TaskCompletionSource<bool>();
        fadeOut.Completed += (s, e) =>
        {
            Visibility = Visibility.Collapsed;
            StopSpinnerAnimation();
            _isShowing = false;
            tcs.SetResult(true);
        };

        BeginAnimation(OpacityProperty, fadeOut);
        await tcs.Task;
    }

    /// <summary>
    /// Мгновенное скрытие без анимации
    /// </summary>
    public void HideInstant()
    {
        _isShowing = false;
        Visibility = Visibility.Collapsed;
        Opacity = 1;
        StopSpinnerAnimation();
        StopAdditionalTextTimer();
        HideAdditionalText();
    }

    private void StartSpinnerAnimation()
    {
        if (_spinnerStoryboard != null) return;

        _spinnerStoryboard = new Storyboard();
        var rotateAnimation = new DoubleAnimation
        {
            From = 0,
            To = 360,
            Duration = TimeSpan.FromSeconds(1),
            RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = null // Линейная анимация
        };

        Storyboard.SetTarget(rotateAnimation, SpinnerRotation);
        Storyboard.SetTargetProperty(rotateAnimation, new PropertyPath(nameof(SpinnerRotation.Angle)));

        _spinnerStoryboard.Children.Add(rotateAnimation);
        _spinnerStoryboard.Begin();
    }

    private void StopSpinnerAnimation()
    {
        _spinnerStoryboard?.Stop();
        _spinnerStoryboard = null;
    }

    private void StartAdditionalTextTimer()
    {
        if (ShowAdditionalTextDelay <= TimeSpan.Zero) return;

        _additionalTextTimer = new DispatcherTimer
        {
            Interval = ShowAdditionalTextDelay
        };
        _additionalTextTimer.Tick += (s, e) =>
        {
            ShowAdditionalText();
            _additionalTextTimer?.Stop();
        };
        _additionalTextTimer.Start();
    }

    private void StopAdditionalTextTimer()
    {
        _additionalTextTimer?.Stop();
        _additionalTextTimer = null;
    }

    private void ShowAdditionalText()
    {
        AdditionalTextBlock.Visibility = Visibility.Visible;
        
        var fadeIn = new DoubleAnimation
        {
            From = 0,
            To = 1,
            Duration = TimeSpan.FromMilliseconds(300)
        };
        
        AdditionalTextBlock.BeginAnimation(OpacityProperty, fadeIn);
    }

    private void HideAdditionalText()
    {
        AdditionalTextBlock.Visibility = Visibility.Collapsed;
        AdditionalTextBlock.Opacity = 0;
    }

    private static void OnLoadingTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is LoadingOverlay overlay)
        {
            overlay.LoadingTextBlock.Text = e.NewValue?.ToString() ?? "Загрузка...";
        }
    }

    private static void OnAdditionalTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is LoadingOverlay overlay)
        {
            overlay.AdditionalTextBlock.Text = e.NewValue?.ToString() ?? "Загрузка данных...";
        }
    }
}