namespace AutoPartsApp.Models;

/// <summary>
/// Конфигурация анимационной системы
/// </summary>
public class AnimationConfig
{
    /// <summary>
    /// Включены ли анимации
    /// </summary>
    public bool AnimationsEnabled { get; set; } = true;

    /// <summary>
    /// Скорость анимаций (множитель)
    /// </summary>
    public double AnimationSpeed { get; set; } = 1.0;

    /// <summary>
    /// Использовать аппаратное ускорение
    /// </summary>
    public bool UseHardwareAcceleration { get; set; } = true;

    /// <summary>
    /// Максимальная частота кадров
    /// </summary>
    public int MaxFPS { get; set; } = 60;

    /// <summary>
    /// Показывать анимации загрузки
    /// </summary>
    public bool ShowLoadingAnimations { get; set; } = true;

    /// <summary>
    /// Автоматическая оптимизация производительности
    /// </summary>
    public bool AutoOptimizePerformance { get; set; } = true;

    /// <summary>
    /// Максимальное использование CPU для анимаций (в процентах)
    /// </summary>
    public double MaxCpuUsage { get; set; } = 5.0;
}

/// <summary>
/// Метрики производительности анимационной системы
/// </summary>
public class AnimationMetrics
{
    /// <summary>
    /// Текущая частота кадров
    /// </summary>
    public double CurrentFPS { get; set; }

    /// <summary>
    /// Использование CPU анимациями
    /// </summary>
    public double CPUUsage { get; set; }

    /// <summary>
    /// Количество активных анимаций
    /// </summary>
    public int ActiveAnimations { get; set; }

    /// <summary>
    /// Используется ли аппаратное ускорение
    /// </summary>
    public bool IsHardwareAccelerated { get; set; }

    /// <summary>
    /// Время последнего обновления метрик
    /// </summary>
    public DateTime LastUpdated { get; set; } = DateTime.Now;
}