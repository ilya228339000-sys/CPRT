using AutoPartsApp.Data;
using AutoPartsApp.Services;
using AutoPartsApp.ViewModels;
using AutoPartsApp.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;
using System.Windows.Media;

namespace AutoPartsApp;

public partial class MainWindow : Window
{
    private readonly IAnimationService _animationService;

    public MainWindow(MainViewModel viewModel, IAnimationService animationService)
    {
        InitializeComponent();
        DataContext = viewModel;
        _animationService = animationService;
        Tag = animationService; // Передаем сервис через Tag для биндинга
        
        Loaded += OnWindowLoaded;
    }

    private async void OnWindowLoaded(object sender, RoutedEventArgs e)
    {
        // Инициализируем анимационный сервис
        await _animationService.InitializeAsync();
        
        // Запускаем анимацию колеса
        _animationService.StartWheelAnimation();
        
        // Применяем hover эффекты к кнопкам навигации
        ApplyHoverEffectsToNavigationButtons();
        
        // Запускаем загрузку данных после полного отображения окна
        if (DataContext is MainViewModel viewModel)
        {
            Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background,
                async () => await viewModel.InitialLoadAsync());
        }
    }

    private void ApplyHoverEffectsToNavigationButtons()
    {
        // Находим все кнопки навигации и применяем к ним hover эффекты
        var buttons = FindVisualChildren<System.Windows.Controls.Button>(this)
            .Where(b => b.Style == (Style)FindResource("NavButtonStyle"));

        foreach (var button in buttons)
        {
            _animationService.ApplyHoverEffect(button);
        }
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

    private async void RetryConnection_Click(object sender, RoutedEventArgs e)
    {
        var db = App.Services.GetRequiredService<AppDbContext>();
        try
        {
            var ok = await db.Database.CanConnectAsync();
            MessageBox.Show(ok
                ? "Подключение восстановлено."
                : "Не удалось подключиться. Проверьте, что PostgreSQL запущен.",
                ok ? "Успех" : "Ошибка", MessageBoxButton.OK,
                ok ? MessageBoxImage.Information : MessageBoxImage.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка подключения:\n{ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        var auth = App.Services.GetRequiredService<AuthService>();
        auth.Logout();

        var loginWindow = App.Services.GetRequiredService<LoginWindow>();
        loginWindow.Closed += (_, _) =>
        {
            if (Application.Current.Windows.OfType<MainWindow>().FirstOrDefault() == null)
                Application.Current.Shutdown();
        };
        loginWindow.Show();
        Close();
    }

    private void ForceClose_Click(object sender, RoutedEventArgs e)
    {
        // Мгновенное закрытие приложения без сохранения данных
        try
        {
            // Принудительно завершаем все процессы приложения
            Application.Current.Shutdown();
        }
        catch
        {
            // Если обычное закрытие не сработало, используем Environment.Exit
            Environment.Exit(0);
        }
    }
}
