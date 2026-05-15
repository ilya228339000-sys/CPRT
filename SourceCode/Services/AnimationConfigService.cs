using AutoPartsApp.Models;
using System.IO;
using System.Text.Json;

namespace AutoPartsApp.Services;

/// <summary>
/// Сервис для управления конфигурацией анимаций
/// </summary>
public class AnimationConfigService
{
    private readonly string _configPath;
    private AnimationConfig _currentConfig;

    public AnimationConfigService()
    {
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var appFolder = Path.Combine(appDataPath, "AutoPartsApp");
        Directory.CreateDirectory(appFolder);
        _configPath = Path.Combine(appFolder, "animation-config.json");
        
        _currentConfig = new AnimationConfig();
    }

    /// <summary>
    /// Текущая конфигурация анимаций
    /// </summary>
    public AnimationConfig Current => _currentConfig;

    /// <summary>
    /// Загрузка конфигурации из файла
    /// </summary>
    public async Task<AnimationConfig> LoadConfigAsync()
    {
        try
        {
            if (File.Exists(_configPath))
            {
                var json = await File.ReadAllTextAsync(_configPath);
                var config = JsonSerializer.Deserialize<AnimationConfig>(json);
                if (config != null)
                {
                    _currentConfig = config;
                    ValidateConfig(_currentConfig);
                }
            }
        }
        catch (Exception ex)
        {
            // Логируем ошибку и используем настройки по умолчанию
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки конфигурации анимаций: {ex.Message}");
            _currentConfig = new AnimationConfig();
        }

        return _currentConfig;
    }

    /// <summary>
    /// Сохранение конфигурации в файл
    /// </summary>
    public async Task SaveConfigAsync(AnimationConfig config)
    {
        try
        {
            ValidateConfig(config);
            _currentConfig = config;
            
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            
            var json = JsonSerializer.Serialize(config, options);
            await File.WriteAllTextAsync(_configPath, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка сохранения конфигурации анимаций: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Валидация конфигурации
    /// </summary>
    private void ValidateConfig(AnimationConfig config)
    {
        // Проверяем корректность значений
        if (config.AnimationSpeed <= 0 || config.AnimationSpeed > 5.0)
            config.AnimationSpeed = 1.0;

        if (config.MaxFPS < 15 || config.MaxFPS > 120)
            config.MaxFPS = 60;

        if (config.MaxCpuUsage < 1.0 || config.MaxCpuUsage > 20.0)
            config.MaxCpuUsage = 5.0;
    }

    /// <summary>
    /// Сброс к настройкам по умолчанию
    /// </summary>
    public async Task ResetToDefaultAsync()
    {
        _currentConfig = new AnimationConfig();
        await SaveConfigAsync(_currentConfig);
    }
}