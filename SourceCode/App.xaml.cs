using AutoPartsApp.Data;
using AutoPartsApp.Models;
using AutoPartsApp.Repositories;
using AutoPartsApp.Services;
using AutoPartsApp.ViewModels;
using AutoPartsApp.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Threading;

namespace AutoPartsApp;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;
    public static IConfiguration Configuration { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DispatcherUnhandledException += (_, ex) =>
        {
            MessageBox.Show($"Необработанное исключение:\n{ex.Exception.Message}\n\n{ex.Exception.StackTrace}",
                "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            ex.Handled = true;
        };

        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        Configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var services = new ServiceCollection();
        ConfigureServices(services);
        Services = services.BuildServiceProvider();

        // Запускаем инициализацию БД в фоне, затем открываем окно в UI-потоке
        Task.Run(async () =>
        {
            try
            {
                var db = Services.GetRequiredService<AppDbContext>();
                await db.Database.EnsureCreatedAsync();
                await DbSeeder.SeedAsync(db);
            }
            catch (Exception ex)
            {
                var inner = ex;
                while (inner.InnerException != null) inner = inner.InnerException;
                Dispatcher.Invoke(() =>
                    MessageBox.Show($"Ошибка при инициализации БД:\n{inner.Message}",
                        "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning));
            }

            Dispatcher.Invoke(() =>
            {
                var loginWindow = Services.GetRequiredService<LoginWindow>();
                loginWindow.Closed += (_, _) =>
                {
                    if (Windows.OfType<MainWindow>().FirstOrDefault() == null)
                        Shutdown();
                };
                loginWindow.Show();
            });
        });
    }

    private void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(Configuration);

        var connStr = Configuration.GetConnectionString("DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=";

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connStr),
            ServiceLifetime.Transient);

        // Repositories
        services.AddTransient<IRepository<Part>, PartRepository>();
        services.AddTransient<IRepository<Supplier>, SupplierRepository>();
        services.AddTransient<IRepository<Order>, OrderRepository>();
        services.AddTransient<StockRepository>();

        // Services
        services.AddSingleton<AuthService>();
        services.AddSingleton<ThemeService>();
        services.AddSingleton<NotificationService>();
        services.AddSingleton<AnimationConfigService>();
        services.AddSingleton<IAnimationService, AnimationService>();
        services.AddSingleton<ProfileService>();

        // ViewModels
        services.AddTransient<PartsViewModel>();
        services.AddTransient<SuppliersViewModel>();
        services.AddTransient<OrdersViewModel>();
        services.AddTransient<StockViewModel>();
        services.AddTransient<ThemeViewModel>();
        services.AddTransient<AdminViewModel>();
        services.AddTransient<CustomerOrderViewModel>();
        services.AddTransient<NotificationsViewModel>();
        services.AddTransient<ProfileViewModel>();
        services.AddTransient<MainViewModel>();
        services.AddTransient<LoginViewModel>();

        // Views
        services.AddTransient<LoginWindow>();
        services.AddTransient<MainWindow>();
    }
}
