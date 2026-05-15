using AutoPartsApp.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;
using System.Windows.Controls;

namespace AutoPartsApp.Views;

public partial class LoginWindow : Window
{
    public LoginWindow(LoginViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;

        vm.LoginSucceeded += OpenMainWindow;
        vm.AdminLoginSucceeded += OpenMainWindow;
    }

    private void OpenMainWindow()
    {
        var mainWindow = App.Services.GetRequiredService<MainWindow>();
        mainWindow.Show();
        Close();
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm)
            vm.Password = ((PasswordBox)sender).Password;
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
