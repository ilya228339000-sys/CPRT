using AutoPartsApp.Models;
using AutoPartsApp.Services;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;
using System.Windows.Threading;

namespace AutoPartsApp.ViewModels;

public class ThemeViewModel : BaseViewModel
{
    private readonly ThemeService _themeService;
    private readonly IAnimationService _animationService;
    private readonly DispatcherTimer _metricsTimer;
    
    // Настройки анимаций
    private bool _animationsEnabled;
    private double _animationSpeed;
    private bool _useHardwareAcceleration;
    private bool _showLoadingAnimations;
    private bool _autoOptimizePerformance;
    
    // Метрики производительности
    private double _currentFPS;
    private int _activeAnimations;

    public AppTheme CurrentTheme => _themeService.Current;

    public bool IsLight => _themeService.Current == AppTheme.Light;
    public bool IsDark  => _themeService.Current == AppTheme.Dark;
    public bool IsPink  => _themeService.Current == AppTheme.Pink;

    // Свойства настроек анимаций
    public bool AnimationsEnabled
    {
        get => _animationsEnabled;
        set => SetField(ref _animationsEnabled, value);
    }

    public double AnimationSpeed
    {
        get => _animationSpeed;
        set => SetField(ref _animationSpeed, value);
    }

    public bool UseHardwareAcceleration
    {
        get => _useHardwareAcceleration;
        set => SetField(ref _useHardwareAcceleration, value);
    }

    public bool ShowLoadingAnimations
    {
        get => _showLoadingAnimations;
        set => SetField(ref _showLoadingAnimations, value);
    }

    public bool AutoOptimizePerformance
    {
        get => _autoOptimizePerformance;
        set => SetField(ref _autoOptimizePerformance, value);
    }

    // Свойства метрик производительности
    public double CurrentFPS
    {
        get => _currentFPS;
        set => SetField(ref _currentFPS, value);
    }

    public int ActiveAnimations
    {
        get => _activeAnimations;
        set => SetField(ref _activeAnimations, value);
    }

    public ICommand SetLightCommand { get; }
    public ICommand SetDarkCommand  { get; }
    public ICommand SetPinkCommand  { get; }
    public ICommand ApplyAnimationSettingsCommand { get; }
    public ICommand ResetAnimationSettingsCommand { get; }

    public ThemeViewModel(ThemeService themeService, IAnimationService animationService)
    {
        _themeService = themeService;
        _animationService = animationService;
        
        SetLightCommand = new RelayCommand(() => Apply(AppTheme.Light));
        SetDarkCommand  = new RelayCommand(() => Apply(AppTheme.Dark));
        SetPinkCommand  = new RelayCommand(() => Apply(AppTheme.Pink));
        ApplyAnimationSettingsCommand = new RelayCommand(ApplyAnimationSettings);
        ResetAnimationSettingsCommand = new RelayCommand(ResetAnimationSettings);

        // Загружаем текущие настройки анимаций
        LoadAnimationSettings();

        // Таймер для обновления метрик производительности
        _metricsTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _metricsTimer.Tick += UpdateMetrics;
        _metricsTimer.Start();
    }

    private void Apply(AppTheme theme)
    {
        _themeService.Apply(theme);
        OnPropertyChanged(nameof(CurrentTheme));
        OnPropertyChanged(nameof(IsLight));
        OnPropertyChanged(nameof(IsDark));
        OnPropertyChanged(nameof(IsPink));
    }

    private void LoadAnimationSettings()
    {
        var config = _animationService.GetConfig();
        AnimationsEnabled = config.AnimationsEnabled;
        AnimationSpeed = config.AnimationSpeed;
        UseHardwareAcceleration = config.UseHardwareAcceleration;
        ShowLoadingAnimations = config.ShowLoadingAnimations;
        AutoOptimizePerformance = config.AutoOptimizePerformance;
    }

    private void ApplyAnimationSettings()
    {
        var config = new AnimationConfig
        {
            AnimationsEnabled = AnimationsEnabled,
            AnimationSpeed = AnimationSpeed,
            UseHardwareAcceleration = UseHardwareAcceleration,
            ShowLoadingAnimations = ShowLoadingAnimations,
            AutoOptimizePerformance = AutoOptimizePerformance,
            MaxFPS = 60,
            MaxCpuUsage = 5.0
        };

        _animationService.UpdateConfig(config);
    }

    private void ResetAnimationSettings()
    {
        var defaultConfig = new AnimationConfig();
        AnimationsEnabled = defaultConfig.AnimationsEnabled;
        AnimationSpeed = defaultConfig.AnimationSpeed;
        UseHardwareAcceleration = defaultConfig.UseHardwareAcceleration;
        ShowLoadingAnimations = defaultConfig.ShowLoadingAnimations;
        AutoOptimizePerformance = defaultConfig.AutoOptimizePerformance;
        
        ApplyAnimationSettings();
    }

    private void UpdateMetrics(object? sender, EventArgs e)
    {
        var metrics = _animationService.GetMetrics();
        CurrentFPS = metrics.CurrentFPS;
        ActiveAnimations = metrics.ActiveAnimations;
    }

    public void Dispose()
    {
        _metricsTimer?.Stop();
    }
}
