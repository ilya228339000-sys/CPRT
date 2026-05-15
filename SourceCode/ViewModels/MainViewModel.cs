using AutoPartsApp.Models;
using AutoPartsApp.Services;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Windows.Input;

namespace AutoPartsApp.ViewModels;

public class MainViewModel : BaseViewModel
{
    private BaseViewModel? _currentView;

    private readonly PartsViewModel _partsViewModel;
    private readonly SuppliersViewModel _suppliersViewModel;
    private readonly OrdersViewModel _ordersViewModel;
    private readonly StockViewModel _stockViewModel;
    private readonly ThemeViewModel _themeViewModel;
    private readonly AdminViewModel _adminViewModel;
    private readonly CustomerOrderViewModel _customerOrderViewModel;
    private readonly NotificationsViewModel _notificationsViewModel;
    private readonly NotificationService _notificationService;
    private readonly AuthService _auth;
    private readonly IAnimationService _animationService;
    private readonly ProfileViewModel _profileViewModel;

    public BaseViewModel? CurrentView
    {
        get => _currentView;
        set => SetField(ref _currentView, value);
    }

    public bool IsEmployee => _auth.CurrentUser?.Role == UserRole.Employee;
    public bool IsCustomer => _auth.CurrentUser?.Role == UserRole.Customer;
    public bool IsAdmin    => _auth.CurrentUser?.Role == UserRole.Admin;

    public int NotificationCount => _notificationService.UnreadCount;

    public string WelcomeText
    {
        get
        {
            var role = _auth.CurrentUser?.Role switch
            {
                UserRole.Employee => "Сотрудник",
                UserRole.Admin    => "Администратор",
                _                 => "Клиент"
            };
            return $"Привет, {_auth.CurrentUser?.Username} ({role})";
        }
    }

    public ICommand ShowPartsCommand { get; }
    public ICommand ShowSuppliersCommand { get; }
    public ICommand ShowOrdersCommand { get; }
    public ICommand ShowStockCommand { get; }
    public ICommand ShowThemeCommand { get; }
    public ICommand ShowAdminCommand { get; }
    public ICommand ShowCustomerOrderCommand { get; }
    public ICommand ShowNotificationsCommand { get; }
    public ICommand ShowProfileCommand { get; }
    public ICommand ForceCloseCommand { get; }

    public MainViewModel(
        PartsViewModel partsViewModel,
        SuppliersViewModel suppliersViewModel,
        OrdersViewModel ordersViewModel,
        StockViewModel stockViewModel,
        ThemeViewModel themeViewModel,
        AdminViewModel adminViewModel,
        CustomerOrderViewModel customerOrderViewModel,
        NotificationsViewModel notificationsViewModel,
        NotificationService notificationService,
        AuthService auth,
        IAnimationService animationService,
        ProfileViewModel profileViewModel)
    {
        _partsViewModel = partsViewModel;
        _suppliersViewModel = suppliersViewModel;
        _ordersViewModel = ordersViewModel;
        _stockViewModel = stockViewModel;
        _themeViewModel = themeViewModel;
        _adminViewModel = adminViewModel;
        _customerOrderViewModel = customerOrderViewModel;
        _notificationsViewModel = notificationsViewModel;
        _notificationService = notificationService;
        _auth = auth;
        _animationService = animationService;
        _profileViewModel = profileViewModel;

        _notificationService.NotificationsChanged += () =>
            OnPropertyChanged(nameof(NotificationCount));

        // Передаем AnimationService в дочерние ViewModels
        _partsViewModel.AnimationService = animationService;
        _suppliersViewModel.AnimationService = animationService;
        _ordersViewModel.AnimationService = animationService;
        _stockViewModel.AnimationService = animationService;
        _customerOrderViewModel.AnimationService = animationService;

        ShowPartsCommand = new AsyncRelayCommand(async () => await NavigateToAsync(_partsViewModel));
        ShowSuppliersCommand = new AsyncRelayCommand(async () => await NavigateToAsync(_suppliersViewModel));
        ShowOrdersCommand = new AsyncRelayCommand(async () => await NavigateToAsync(_ordersViewModel));
        ShowStockCommand = new AsyncRelayCommand(async () => await NavigateToAsync(_stockViewModel));
        ShowThemeCommand = new RelayCommand(() => NavigateTo(_themeViewModel));
        ShowAdminCommand = new RelayCommand(() => NavigateTo(_adminViewModel));
        ShowCustomerOrderCommand = new AsyncRelayCommand(async () => await NavigateToAsync(_customerOrderViewModel));
        ShowNotificationsCommand = new RelayCommand(() => NavigateTo(_notificationsViewModel));
        ShowProfileCommand = new RelayCommand(() => NavigateTo(_profileViewModel));
        ForceCloseCommand = new RelayCommand(ForceCloseApplication);

        // Начальный экран по роли
        if (IsAdmin)
        {
            CurrentView = _adminViewModel;
        }
        else if (IsCustomer)
        {
            CurrentView = _customerOrderViewModel;
            _ = _customerOrderViewModel.LoadAsync();
        }
        else
        {
            CurrentView = _partsViewModel;
        }
    }

    public async Task InitialLoadAsync()
    {
        if (IsEmployee)
            await _partsViewModel.LoadAsync();
    }

    /// <summary>
    /// Навигация с анимацией для асинхронных ViewModels
    /// </summary>
    private async Task NavigateToAsync(BaseViewModel viewModel)
    {
        if (CurrentView == viewModel) return;

        CurrentView = viewModel;

        // Загружаем данные в зависимости от типа ViewModel
        switch (viewModel)
        {
            case PartsViewModel parts:
                await parts.LoadAsync();
                break;
            case SuppliersViewModel suppliers:
                await suppliers.LoadAsync();
                break;
            case OrdersViewModel orders:
                await orders.LoadAsync();
                break;
            case StockViewModel stock:
                await stock.LoadAsync();
                break;
            case CustomerOrderViewModel customerOrder:
                await customerOrder.LoadAsync();
                break;
        }
    }

    /// <summary>
    /// Навигация с анимацией для синхронных ViewModels
    /// </summary>
    private void NavigateTo(BaseViewModel viewModel)
    {
        if (CurrentView == viewModel) return;

        CurrentView = viewModel;

        // Загружаем данные в зависимости от типа ViewModel
        switch (viewModel)
        {
            case AdminViewModel admin:
                admin.Load();
                break;
            case NotificationsViewModel notifications:
                notifications.Refresh();
                break;
        }
    }

    /// <summary>
    /// Принудительное закрытие приложения
    /// </summary>
    private void ForceCloseApplication()
    {
        try
        {
            // Принудительно завершаем все процессы приложения
            System.Windows.Application.Current.Shutdown();
        }
        catch
        {
            // Если обычное закрытие не сработало, используем Environment.Exit
            Environment.Exit(0);
        }
    }
}
