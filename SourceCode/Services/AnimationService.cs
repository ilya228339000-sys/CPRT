using AutoPartsApp.Animations;
using AutoPartsApp.Models;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace AutoPartsApp.Services;

/// <summary>
/// Основной сервис для управления анимациями в приложении
/// </summary>
public class AnimationService : IAnimationService
{
    private readonly AnimationConfigService _configService;
    private StoryboardFactory _storyboardFactory;
    private readonly Dictionary<FrameworkElement, List<Storyboard>> _activeAnimations;
    private readonly PerformanceCounter? _cpuCounter;
    private readonly System.Windows.Threading.DispatcherTimer _performanceTimer;
    private AnimationMetrics _currentMetrics;
    private DateTime _lastFrameTime;
    private int _frameCount;
    private HoverEffects? _hoverEffects;
    private ScaleEffects? _scaleEffects;
    private ContentTransitionManager? _contentTransitionManager;
    private FadeEffects? _fadeEffects;
    private LoadingAnimation? _loadingAnimation;

    public AnimationService(AnimationConfigService configService)
    {
        _configService = configService;
        _storyboardFactory = new StoryboardFactory();
        _activeAnimations = new Dictionary<FrameworkElement, List<Storyboard>>();
        _currentMetrics = new AnimationMetrics();
        _lastFrameTime = DateTime.Now;

        // Инициализация счетчика производительности
        try
        {
            _cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            _cpuCounter.NextValue(); // Первый вызов для инициализации
        }
        catch
        {
            _cpuCounter = null;
        }

        // Таймер для мониторинга производительности
        _performanceTimer = new System.Windows.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _performanceTimer.Tick += UpdatePerformanceMetrics;

        // Подписка на события рендеринга для подсчета FPS
        CompositionTarget.Rendering += OnRendering;
    }

    public async Task InitializeAsync()
    {
        var config = await _configService.LoadConfigAsync();
        _storyboardFactory = new StoryboardFactory(config.AnimationSpeed);
        _hoverEffects = new HoverEffects(_storyboardFactory);
        _scaleEffects = new ScaleEffects(_storyboardFactory);
        _contentTransitionManager = new ContentTransitionManager(_storyboardFactory);
        _fadeEffects = new FadeEffects(_storyboardFactory);
        _loadingAnimation = new LoadingAnimation();

        if (config.AnimationsEnabled)
        {
            EnableHardwareAcceleration(config.UseHardwareAcceleration);
            _performanceTimer.Start();
        }
    }

    public void StartWheelAnimation()
    {
        if (!_configService.Current.AnimationsEnabled) return;

        // Находим все AnimatedWheel контролы в приложении и запускаем их анимацию
        if (Application.Current?.MainWindow != null)
        {
            var wheels = FindVisualChildren<Controls.AnimatedWheel>(Application.Current.MainWindow);
            foreach (var wheel in wheels)
            {
                wheel.IsAnimating = true;
                wheel.AnimationSpeed = _configService.Current.AnimationSpeed;
            }
        }
    }

    public void StopAllAnimations()
    {
        foreach (var animationList in _activeAnimations.Values)
        {
            foreach (var storyboard in animationList)
            {
                storyboard.Stop();
            }
        }
        _activeAnimations.Clear();
        _currentMetrics.ActiveAnimations = 0;
    }

    public void ApplyHoverEffect(FrameworkElement element)
    {
        if (!_configService.Current.AnimationsEnabled || element == null || _hoverEffects == null) return;

        _hoverEffects.ApplyHoverEffect(element);
        
        // Также применяем эффект масштабирования при нажатии
        if (_scaleEffects != null)
        {
            _scaleEffects.ApplyPressEffect(element);
        }
    }

    public void RemoveHoverEffect(FrameworkElement element)
    {
        if (element == null) return;

        _hoverEffects?.RemoveHoverEffect(element);
        _scaleEffects?.RemovePressEffect(element);

        if (_activeAnimations.ContainsKey(element))
        {
            foreach (var storyboard in _activeAnimations[element])
            {
                storyboard.Stop();
            }
            _activeAnimations.Remove(element);
        }
    }

    public async Task AnimateContentTransition(FrameworkElement oldContent, FrameworkElement newContent)
    {
        if (!_configService.Current.AnimationsEnabled)
        {
            // Мгновенный переход без анимации
            if (oldContent != null)
                oldContent.Visibility = Visibility.Collapsed;
            if (newContent != null)
            {
                newContent.Visibility = Visibility.Visible;
                newContent.Opacity = 1.0;
            }
            return;
        }

        if (_fadeEffects != null)
        {
            await _fadeEffects.CrossFade(oldContent, newContent);
        }
    }

    /// <summary>
    /// Анимированный переход контента в ContentControl
    /// </summary>
    public async Task AnimateContentControlTransition(System.Windows.Controls.ContentControl contentControl, object newContent)
    {
        if (!_configService.Current.AnimationsEnabled)
        {
            _contentTransitionManager?.InstantTransition(contentControl, newContent);
            return;
        }

        if (_contentTransitionManager != null)
        {
            await _contentTransitionManager.AnimateContentTransition(contentControl, newContent);
        }
    }

    public void ShowLoadingIndicator(FrameworkElement container)
    {
        if (!_configService.Current.ShowLoadingAnimations || container == null || _loadingAnimation == null) return;

        _ = Task.Run(async () =>
        {
            await Application.Current.Dispatcher.InvokeAsync(async () =>
            {
                await _loadingAnimation.ShowLoadingIndicator(container);
            });
        });
    }

    public void HideLoadingIndicator(FrameworkElement container)
    {
        if (container == null || _loadingAnimation == null) return;

        _ = Task.Run(async () =>
        {
            await Application.Current.Dispatcher.InvokeAsync(async () =>
            {
                await _loadingAnimation.HideLoadingIndicator(container);
            });
        });
    }

    /// <summary>
    /// Показать индикатор загрузки с кастомным текстом
    /// </summary>
    public void ShowLoadingIndicator(FrameworkElement container, string loadingText)
    {
        if (!_configService.Current.ShowLoadingAnimations || container == null || _loadingAnimation == null) return;

        _ = Task.Run(async () =>
        {
            await Application.Current.Dispatcher.InvokeAsync(async () =>
            {
                await _loadingAnimation.ShowLoadingIndicator(container, loadingText);
            });
        });
    }

    /// <summary>
    /// Обновить текст загрузки
    /// </summary>
    public void UpdateLoadingText(FrameworkElement container, string newText)
    {
        if (container == null || _loadingAnimation == null) return;

        Application.Current.Dispatcher.InvokeAsync(() =>
        {
            _loadingAnimation.UpdateLoadingText(container, newText);
        });
    }

    public AnimationConfig GetConfig()
    {
        return _configService.Current;
    }

    public void UpdateConfig(AnimationConfig config)
    {
        _configService.SaveConfigAsync(config);
        _storyboardFactory = new StoryboardFactory(config.AnimationSpeed);
        _hoverEffects = new HoverEffects(_storyboardFactory);
        _scaleEffects = new ScaleEffects(_storyboardFactory);
        _contentTransitionManager = new ContentTransitionManager(_storyboardFactory);
        _fadeEffects = new FadeEffects(_storyboardFactory);
        _loadingAnimation = new LoadingAnimation();

        if (config.AnimationsEnabled && !_performanceTimer.IsEnabled)
        {
            _performanceTimer.Start();
        }
        else if (!config.AnimationsEnabled && _performanceTimer.IsEnabled)
        {
            _performanceTimer.Stop();
            StopAllAnimations();
        }

        EnableHardwareAcceleration(config.UseHardwareAcceleration);
    }

    public AnimationMetrics GetMetrics()
    {
        return _currentMetrics;
    }

    private void EnableHardwareAcceleration(bool enable)
    {
        try
        {
            if (Application.Current?.MainWindow != null)
            {
                // В WPF нет прямого способа управления рендерингом на уровне окна
                // Оставляем заглушку для совместимости
                _currentMetrics.IsHardwareAccelerated = enable;
            }
        }
        catch
        {
            _currentMetrics.IsHardwareAccelerated = false;
        }
    }

    private void OnRendering(object? sender, EventArgs e)
    {
        _frameCount++;
        var now = DateTime.Now;
        var elapsed = now - _lastFrameTime;

        if (elapsed.TotalSeconds >= 1.0)
        {
            _currentMetrics.CurrentFPS = _frameCount / elapsed.TotalSeconds;
            _frameCount = 0;
            _lastFrameTime = now;

            // Автоматическая оптимизация производительности
            if (_configService.Current.AutoOptimizePerformance)
            {
                OptimizePerformance();
            }
        }
    }

    private void UpdatePerformanceMetrics(object? sender, EventArgs e)
    {
        try
        {
            if (_cpuCounter != null)
            {
                _currentMetrics.CPUUsage = _cpuCounter.NextValue();
            }

            _currentMetrics.ActiveAnimations = _activeAnimations.Values.Sum(list => list.Count);
            _currentMetrics.LastUpdated = DateTime.Now;
        }
        catch
        {
            // Игнорируем ошибки мониторинга
        }
    }

    private void OptimizePerformance()
    {
        var config = _configService.Current;

        // Если FPS слишком низкий
        if (_currentMetrics.CurrentFPS < AnimationParameters.MinFPS)
        {
            // Снижаем качество анимаций
            if (config.AnimationSpeed > 0.5)
            {
                config.AnimationSpeed *= 0.8;
                _storyboardFactory = new StoryboardFactory(config.AnimationSpeed);
            }

            // Отключаем неосновные анимации при критически низком FPS
            if (_currentMetrics.CurrentFPS < 15)
            {
                config.ShowLoadingAnimations = false;
            }
        }

        // Если CPU usage слишком высокий
        if (_currentMetrics.CPUUsage > config.MaxCpuUsage)
        {
            // Уменьшаем сложность анимаций
            if (_activeAnimations.Count > 3)
            {
                // Останавливаем некритичные анимации
                var elementsToStop = _activeAnimations.Keys.Take(_activeAnimations.Count / 2).ToList();
                foreach (var element in elementsToStop)
                {
                    RemoveHoverEffect(element);
                }
            }
        }

        // Автоматическая очистка завершенных анимаций
        CleanupCompletedAnimations();

        // Оптимизация памяти при большом количестве анимаций
        if (_activeAnimations.Count > 50)
        {
            GC.Collect(0, GCCollectionMode.Optimized);
        }
    }

    /// <summary>
    /// Очистка завершенных анимаций для освобождения памяти
    /// </summary>
    private void CleanupCompletedAnimations()
    {
        var elementsToRemove = new List<FrameworkElement>();

        foreach (var kvp in _activeAnimations)
        {
            var element = kvp.Key;
            var storyboards = kvp.Value;

            // Удаляем завершенные storyboards
            var completedStoryboards = storyboards.Where(sb => 
                sb.GetCurrentState() == ClockState.Stopped || 
                sb.GetCurrentState() == ClockState.Filling).ToList();

            foreach (var completed in completedStoryboards)
            {
                storyboards.Remove(completed);
            }

            // Если у элемента нет активных анимаций, удаляем его из словаря
            if (!storyboards.Any())
            {
                elementsToRemove.Add(element);
            }
        }

        foreach (var element in elementsToRemove)
        {
            _activeAnimations.Remove(element);
        }
    }

    /// <summary>
    /// Проверка доступности аппаратного ускорения
    /// </summary>
    private bool IsHardwareAccelerationAvailable()
    {
        try
        {
            var renderCapability = RenderCapability.Tier;
            return renderCapability > 0;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Адаптивная настройка качества анимаций на основе производительности
    /// </summary>
    private void AdaptAnimationQuality()
    {
        var config = _configService.Current;
        
        if (_currentMetrics.CurrentFPS < 20)
        {
            // Критически низкая производительность - минимальное качество
            config.AnimationSpeed = Math.Max(0.5, config.AnimationSpeed * 0.7);
            config.ShowLoadingAnimations = false;
        }
        else if (_currentMetrics.CurrentFPS < 30)
        {
            // Низкая производительность - снижаем качество
            config.AnimationSpeed = Math.Max(0.7, config.AnimationSpeed * 0.9);
        }
        else if (_currentMetrics.CurrentFPS > 50 && config.AnimationSpeed < 1.0)
        {
            // Хорошая производительность - можем увеличить качество
            config.AnimationSpeed = Math.Min(1.0, config.AnimationSpeed * 1.1);
            config.ShowLoadingAnimations = true;
        }
    }

    public void Dispose()
    {
        _performanceTimer?.Stop();
        CompositionTarget.Rendering -= OnRendering;
        _cpuCounter?.Dispose();
        StopAllAnimations();
        _contentTransitionManager?.Dispose();
        _loadingAnimation?.Dispose();
    }

    /// <summary>
    /// Поиск всех дочерних элементов указанного типа
    /// </summary>
    private static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
    {
        if (depObj == null) yield break;

        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
        {
            var child = VisualTreeHelper.GetChild(depObj, i);
            
            if (child is T t)
                yield return t;

            foreach (var childOfChild in FindVisualChildren<T>(child))
                yield return childOfChild;
        }
    }
}