using AutoPartsApp.Models;
using System.Windows;

namespace AutoPartsApp.Services;

/// <summary>
/// Интерфейс сервиса анимаций для управления анимационными эффектами в приложении
/// </summary>
public interface IAnimationService
{
    /// <summary>
    /// Инициализация сервиса анимаций
    /// </summary>
    Task InitializeAsync();

    /// <summary>
    /// Запуск анимации вращения колеса
    /// </summary>
    void StartWheelAnimation();

    /// <summary>
    /// Остановка всех активных анимаций
    /// </summary>
    void StopAllAnimations();

    /// <summary>
    /// Применение hover эффекта к элементу
    /// </summary>
    /// <param name="element">UI элемент для применения эффекта</param>
    void ApplyHoverEffect(FrameworkElement element);

    /// <summary>
    /// Удаление hover эффекта с элемента
    /// </summary>
    /// <param name="element">UI элемент для удаления эффекта</param>
    void RemoveHoverEffect(FrameworkElement element);

    /// <summary>
    /// Анимация перехода между контентом
    /// </summary>
    /// <param name="oldContent">Старый контент</param>
    /// <param name="newContent">Новый контент</param>
    Task AnimateContentTransition(FrameworkElement oldContent, FrameworkElement newContent);

    /// <summary>
    /// Анимированный переход контента в ContentControl
    /// </summary>
    /// <param name="contentControl">ContentControl для анимации</param>
    /// <param name="newContent">Новый контент</param>
    Task AnimateContentControlTransition(System.Windows.Controls.ContentControl contentControl, object newContent);

    /// <summary>
    /// Показать индикатор загрузки
    /// </summary>
    /// <param name="container">Контейнер для индикатора</param>
    void ShowLoadingIndicator(FrameworkElement container);

    /// <summary>
    /// Показать индикатор загрузки с кастомным текстом
    /// </summary>
    /// <param name="container">Контейнер для индикатора</param>
    /// <param name="loadingText">Текст загрузки</param>
    void ShowLoadingIndicator(FrameworkElement container, string loadingText);

    /// <summary>
    /// Скрыть индикатор загрузки
    /// </summary>
    /// <param name="container">Контейнер с индикатором</param>
    void HideLoadingIndicator(FrameworkElement container);

    /// <summary>
    /// Обновить текст загрузки
    /// </summary>
    /// <param name="container">Контейнер с индикатором</param>
    /// <param name="newText">Новый текст</param>
    void UpdateLoadingText(FrameworkElement container, string newText);

    /// <summary>
    /// Получить текущую конфигурацию анимаций
    /// </summary>
    AnimationConfig GetConfig();

    /// <summary>
    /// Обновить конфигурацию анимаций
    /// </summary>
    /// <param name="config">Новая конфигурация</param>
    void UpdateConfig(AnimationConfig config);

    /// <summary>
    /// Получить метрики производительности анимаций
    /// </summary>
    AnimationMetrics GetMetrics();
}