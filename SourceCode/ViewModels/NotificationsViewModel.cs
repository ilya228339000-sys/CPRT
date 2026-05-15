using AutoPartsApp.Repositories;
using AutoPartsApp.Services;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace AutoPartsApp.ViewModels;

public class NotificationsViewModel : BaseViewModel
{
    private readonly NotificationService _notifications;
    private readonly IRepository<Models.Order> _orderRepo;

    private ObservableCollection<AppNotification> _items = [];
    public ObservableCollection<AppNotification> Items
    {
        get => _items;
        private set => SetField(ref _items, value);
    }

    private AppNotification? _selected;
    public AppNotification? Selected
    {
        get => _selected;
        set => SetField(ref _selected, value);
    }

    public int UnreadCount => _notifications.UnreadCount;

    public ICommand MarkReadCommand { get; }
    public ICommand MarkAllReadCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand ConfirmOrderCommand { get; }

    public NotificationsViewModel(NotificationService notifications, IRepository<Models.Order> orderRepo)
    {
        _notifications = notifications;
        _orderRepo = orderRepo;

        _notifications.NotificationsChanged += Refresh;

        MarkReadCommand = new RelayCommand(
            () => { if (Selected != null) { _notifications.MarkRead(Selected.Id); Refresh(); } },
            () => Selected is { IsRead: false });

        MarkAllReadCommand = new RelayCommand(() => { _notifications.MarkAllRead(); Refresh(); });

        DeleteCommand = new RelayCommand(
            () => { if (Selected != null) { _notifications.Remove(Selected.Id); Refresh(); } },
            () => Selected != null);

        ConfirmOrderCommand = new AsyncRelayCommand(ConfirmOrderAsync,
            () => Selected?.OrderId != null);
    }

    public void Refresh()
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            Items.Clear();
            foreach (var n in _notifications.All) Items.Add(n);
            OnPropertyChanged(nameof(UnreadCount));
            ((RelayCommand)MarkReadCommand).NotifyCanExecuteChanged();
            ((RelayCommand)DeleteCommand).NotifyCanExecuteChanged();
            ((AsyncRelayCommand)ConfirmOrderCommand).NotifyCanExecuteChanged();
        });
    }

    private async Task ConfirmOrderAsync()
    {
        if (Selected?.OrderId == null) return;

        var order = await _orderRepo.GetByIdAsync(Selected.OrderId.Value);
        if (order == null)
        {
            MessageBox.Show("Заказ не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        order.Status = "processing";
        await _orderRepo.UpdateAsync(order);

        _notifications.MarkRead(Selected.Id);
        Refresh();

        MessageBox.Show(
            $"Заказ {order.OrderNumber} подтверждён и переведён в статус «В обработке».",
            "Подтверждено", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
