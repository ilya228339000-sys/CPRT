# Система анимаций AutoPartsApp

## Обзор

Система анимаций предоставляет современные анимационные эффекты для WPF приложения управления автозапчастями. Включает в себя анимации вращения колеса, hover-эффекты, переходы контента, индикаторы загрузки и систему настроек производительности.

## Архитектура

### Основные компоненты

1. **IAnimationService** - Основной интерфейс для работы с анимациями
2. **AnimationService** - Реализация сервиса анимаций
3. **AnimationConfigService** - Управление настройками анимаций
4. **StoryboardFactory** - Фабрика для создания анимационных Storyboard
5. **AnimatedWheel** - Контрол анимированного колеса
6. **LoadingOverlay** - Контрол индикатора загрузки
7. **AnimatedContentControl** - ContentControl с анимированными переходами

### Диаграмма зависимостей

```
IAnimationService
    ├── AnimationService
    │   ├── AnimationConfigService
    │   ├── StoryboardFactory
    │   ├── HoverEffects
    │   ├── ScaleEffects
    │   ├── FadeEffects
    │   ├── ContentTransitionManager
    │   └── LoadingAnimation
    └── Controls
        ├── AnimatedWheel
        ├── LoadingOverlay
        └── AnimatedContentControl
```

## API Reference

### IAnimationService

Основной интерфейс для работы с анимациями.

#### Методы

```csharp
// Инициализация
Task InitializeAsync()

// Управление анимациями
void StartWheelAnimation()
void StopAllAnimations()

// Hover эффекты
void ApplyHoverEffect(FrameworkElement element)
void RemoveHoverEffect(FrameworkElement element)

// Переходы контента
Task AnimateContentTransition(FrameworkElement oldContent, FrameworkElement newContent)
Task AnimateContentControlTransition(ContentControl contentControl, object newContent)

// Индикаторы загрузки
void ShowLoadingIndicator(FrameworkElement container)
void ShowLoadingIndicator(FrameworkElement container, string loadingText)
void HideLoadingIndicator(FrameworkElement container)
void UpdateLoadingText(FrameworkElement container, string newText)

// Конфигурация
AnimationConfig GetConfig()
void UpdateConfig(AnimationConfig config)
AnimationMetrics GetMetrics()
```

### AnimationConfig

Конфигурация анимационной системы.

```csharp
public class AnimationConfig
{
    public bool AnimationsEnabled { get; set; } = true;
    public double AnimationSpeed { get; set; } = 1.0;
    public bool UseHardwareAcceleration { get; set; } = true;
    public int MaxFPS { get; set; } = 60;
    public bool ShowLoadingAnimations { get; set; } = true;
    public bool AutoOptimizePerformance { get; set; } = true;
    public double MaxCpuUsage { get; set; } = 5.0;
}
```

### AnimationMetrics

Метрики производительности анимаций.

```csharp
public class AnimationMetrics
{
    public double CurrentFPS { get; set; }
    public double CPUUsage { get; set; }
    public int ActiveAnimations { get; set; }
    public bool IsHardwareAccelerated { get; set; }
    public DateTime LastUpdated { get; set; }
}
```

## Использование

### Базовая инициализация

```csharp
// В App.xaml.cs
services.AddSingleton<AnimationConfigService>();
services.AddSingleton<IAnimationService, AnimationService>();

// В MainWindow.xaml.cs
public MainWindow(IAnimationService animationService)
{
    _animationService = animationService;
    Loaded += async (s, e) => await _animationService.InitializeAsync();
}
```

### Применение hover эффектов

```csharp
// Применение к кнопке
var button = new Button();
_animationService.ApplyHoverEffect(button);

// Удаление эффекта
_animationService.RemoveHoverEffect(button);
```

### Анимированные переходы контента

```csharp
// Для ContentControl
await _animationService.AnimateContentControlTransition(contentControl, newContent);

// Для отдельных элементов
await _animationService.AnimateContentTransition(oldElement, newElement);
```

### Индикаторы загрузки

```csharp
// Показать индикатор
_animationService.ShowLoadingIndicator(container, "Загрузка данных...");

// Обновить текст
_animationService.UpdateLoadingText(container, "Обработка...");

// Скрыть индикатор
_animationService.HideLoadingIndicator(container);
```

### Использование в ViewModels

```csharp
public class MyViewModel : BaseViewModel
{
    public async Task LoadDataAsync()
    {
        await ExecuteWithLoadingAsync(async () =>
        {
            // Ваш код загрузки данных
            await SomeDataService.LoadAsync();
        }, containerElement, "Загрузка данных...");
    }
}
```

## Настройки производительности

### Автоматическая оптимизация

Система автоматически оптимизирует производительность:

- При FPS < 20: снижает скорость анимаций и отключает неосновные эффекты
- При высоком CPU usage: останавливает некритичные анимации
- Автоматически очищает завершенные анимации
- Выполняет сборку мусора при большом количестве анимаций

### Ручная настройка

```csharp
var config = new AnimationConfig
{
    AnimationsEnabled = true,
    AnimationSpeed = 1.5,           // Ускорить анимации в 1.5 раза
    UseHardwareAcceleration = true,
    MaxFPS = 60,
    ShowLoadingAnimations = true,
    AutoOptimizePerformance = true,
    MaxCpuUsage = 5.0              // Максимум 5% CPU
};

_animationService.UpdateConfig(config);
```

### Мониторинг производительности

```csharp
var metrics = _animationService.GetMetrics();
Console.WriteLine($"FPS: {metrics.CurrentFPS:F1}");
Console.WriteLine($"Active animations: {metrics.ActiveAnimations}");
Console.WriteLine($"CPU usage: {metrics.CPUUsage:F1}%");
Console.WriteLine($"Hardware accelerated: {metrics.IsHardwareAccelerated}");
```

## Стили и шаблоны

### Анимированные стили кнопок

```xml
<!-- В AnimatedStyles.xaml -->
<Style x:Key="AnimatedNavButtonStyle" TargetType="Button">
    <Setter Property="RenderTransform">
        <Setter.Value>
            <TransformGroup>
                <ScaleTransform ScaleX="1" ScaleY="1"/>
                <RotateTransform Angle="0"/>
            </TransformGroup>
        </Setter.Value>
    </Setter>
    <!-- Триггеры для hover и press эффектов -->
</Style>
```

### Использование AnimatedContentControl

```xml
<controls:AnimatedContentControl Content="{Binding CurrentView}" 
                               AnimationService="{Binding AnimationService}"/>
```

### Анимированное колесо

```xml
<controls:AnimatedWheel Width="60" Height="60" 
                       IsAnimating="True" 
                       AnimationSpeed="1.0"/>
```

## Обработка ошибок

### Типичные проблемы и решения

1. **Анимации не работают**
   - Проверьте, что `AnimationsEnabled = true`
   - Убедитесь, что сервис инициализирован
   - Проверьте наличие аппаратного ускорения

2. **Низкая производительность**
   - Включите автооптимизацию
   - Снизьте скорость анимаций
   - Уменьшите количество одновременных анимаций

3. **Анимации прерываются**
   - Проверьте, что элементы не удаляются из визуального дерева
   - Убедитесь, что не вызывается `StopAllAnimations()`

### Логирование

```csharp
// Включение диагностики
System.Diagnostics.Debug.WriteLine($"Animation metrics: {metrics}");
```

## Требования к системе

### Минимальные требования

- .NET 8.0 или выше
- WPF Framework
- Windows 10 или выше
- DirectX 9.0c совместимая видеокарта (для аппаратного ускорения)

### Рекомендуемые требования

- Современная видеокарта с поддержкой DirectX 11+
- 4+ ГБ оперативной памяти
- Многоядерный процессор

## Лучшие практики

### Производительность

1. **Используйте аппаратное ускорение** когда это возможно
2. **Ограничивайте количество одновременных анимаций** (не более 10-15)
3. **Очищайте неиспользуемые анимации** с помощью `RemoveHoverEffect()`
4. **Мониторьте метрики производительности** регулярно

### Пользовательский опыт

1. **Предоставляйте возможность отключения анимаций** для пользователей
2. **Используйте подходящие easing функции** для естественности
3. **Не злоупотребляйте анимациями** - они должны улучшать UX, а не отвлекать
4. **Тестируйте на слабых системах** для обеспечения совместимости

### Разработка

1. **Используйте DI контейнер** для управления зависимостями
2. **Пишите тесты** для критичной функциональности
3. **Документируйте кастомные анимации** и их параметры
4. **Следуйте принципам SOLID** при расширении системы

## Расширение системы

### Добавление новых типов анимаций

```csharp
// 1. Создайте новый класс эффектов
public class CustomEffects
{
    private readonly StoryboardFactory _factory;
    
    public CustomEffects(StoryboardFactory factory)
    {
        _factory = factory;
    }
    
    public void ApplyCustomEffect(FrameworkElement element)
    {
        // Ваша логика анимации
    }
}

// 2. Зарегистрируйте в AnimationService
// 3. Добавьте методы в IAnimationService при необходимости
```

### Создание кастомных контролов

```csharp
public class CustomAnimatedControl : UserControl
{
    public static readonly DependencyProperty IsAnimatingProperty = 
        DependencyProperty.Register(nameof(IsAnimating), typeof(bool), 
        typeof(CustomAnimatedControl), new PropertyMetadata(false, OnIsAnimatingChanged));
    
    // Реализация анимационной логики
}
```

## Troubleshooting

### Диагностические команды

```csharp
// Проверка состояния системы
var metrics = animationService.GetMetrics();
var config = animationService.GetConfig();

// Сброс к настройкам по умолчанию
await configService.ResetToDefaultAsync();

// Принудительная остановка всех анимаций
animationService.StopAllAnimations();
```

### Часто задаваемые вопросы

**Q: Почему анимации тормозят на слабых системах?**
A: Включите автооптимизацию и снизьте максимальное использование CPU в настройках.

**Q: Можно ли отключить анимации полностью?**
A: Да, установите `AnimationsEnabled = false` в конфигурации.

**Q: Как добавить свои easing функции?**
A: Создайте класс, наследующий от `EasingFunctionBase`, и используйте его в `StoryboardFactory`.

**Q: Поддерживаются ли анимации на виртуальных машинах?**
A: Да, но рекомендуется отключить аппаратное ускорение для лучшей совместимости.