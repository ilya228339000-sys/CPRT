using AutoPartsApp.Models;
using AutoPartsApp.Repositories;
using AutoPartsApp.Services;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace AutoPartsApp.ViewModels;

// Строка корзины клиента
public class CartItem : BaseViewModel
{
    private Part _part;
    private int _quantity = 1;

    public CartItem(Part part) { _part = part; }

    public Part Part => _part;
    public string Name => _part.Name;
    public string Article => _part.Article ?? string.Empty;
    public decimal UnitPrice => _part.UnitPrice;

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (SetField(ref _quantity, value < 1 ? 1 : value))
                OnPropertyChanged(nameof(Subtotal));
        }
    }

    public decimal Subtotal => Quantity * UnitPrice;
}

public class CustomerOrderViewModel : BaseViewModel
{
    private readonly IRepository<Part> _partRepo;
    private readonly IRepository<Order> _orderRepo;
    private readonly AuthService _auth;
    private readonly NotificationService _notifications;

    // Каталог запчастей
    private ObservableCollection<Part> _allParts = [];
    private ObservableCollection<Part> _filteredParts = [];
    public ObservableCollection<Part> FilteredParts
    {
        get => _filteredParts;
        private set => SetField(ref _filteredParts, value);
    }

    private Part? _selectedCatalogPart;
    public Part? SelectedCatalogPart
    {
        get => _selectedCatalogPart;
        set => SetField(ref _selectedCatalogPart, value);
    }

    private string _catalogFilter = string.Empty;
    public string CatalogFilter
    {
        get => _catalogFilter;
        set { if (SetField(ref _catalogFilter, value)) ApplyCatalogFilter(); }
    }

    // Корзина
    private ObservableCollection<CartItem> _cart = [];
    public ObservableCollection<CartItem> Cart
    {
        get => _cart;
        private set => SetField(ref _cart, value);
    }

    private CartItem? _selectedCartItem;
    public CartItem? SelectedCartItem
    {
        get => _selectedCartItem;
        set => SetField(ref _selectedCartItem, value);
    }

    public decimal CartTotal => Cart.Sum(i => i.Subtotal);
    public int CartCount => Cart.Count;

    private string _errorMessage = string.Empty;
    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetField(ref _errorMessage, value);
    }

    public ICommand LoadCommand { get; }
    public ICommand AddToCartCommand { get; }
    public ICommand RemoveFromCartCommand { get; }
    public ICommand PlaceOrderCommand { get; }
    public ICommand ClearCartCommand { get; }

    public CustomerOrderViewModel(
        IRepository<Part> partRepo,
        IRepository<Order> orderRepo,
        AuthService auth,
        NotificationService notifications)
    {
        _partRepo = partRepo;
        _orderRepo = orderRepo;
        _auth = auth;
        _notifications = notifications;

        LoadCommand = new AsyncRelayCommand(LoadAsync);
        AddToCartCommand = new RelayCommand(AddToCart, () => SelectedCatalogPart != null);
        RemoveFromCartCommand = new RelayCommand(RemoveFromCart, () => SelectedCartItem != null);
        PlaceOrderCommand = new AsyncRelayCommand(PlaceOrderAsync, () => Cart.Count > 0);
        ClearCartCommand = new RelayCommand(ClearCart, () => Cart.Count > 0);

        Cart.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(CartTotal));
            OnPropertyChanged(nameof(CartCount));
            ((AsyncRelayCommand)PlaceOrderCommand).NotifyCanExecuteChanged();
            ((RelayCommand)ClearCartCommand).NotifyCanExecuteChanged();
        };
    }

    public async Task LoadAsync()
    {
        var parts = (await _partRepo.GetAllAsync()).ToList();
        _allParts.Clear();
        foreach (var p in parts) _allParts.Add(p);
        ApplyCatalogFilter();
    }

    private void ApplyCatalogFilter()
    {
        var filtered = _allParts.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(CatalogFilter))
            filtered = filtered.Where(p =>
                (p.Name?.Contains(CatalogFilter, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (p.Article?.Contains(CatalogFilter, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (p.Category?.Contains(CatalogFilter, StringComparison.OrdinalIgnoreCase) ?? false));

        FilteredParts.Clear();
        foreach (var p in filtered) FilteredParts.Add(p);
    }

    private void AddToCart()
    {
        if (SelectedCatalogPart == null) return;

        var existing = Cart.FirstOrDefault(c => c.Part.Id == SelectedCatalogPart.Id);
        if (existing != null)
        {
            existing.Quantity++;
        }
        else
        {
            var item = new CartItem(SelectedCatalogPart);
            item.PropertyChanged += (_, _) =>
            {
                OnPropertyChanged(nameof(CartTotal));
            };
            Cart.Add(item);
        }
        OnPropertyChanged(nameof(CartTotal));
    }

    private void RemoveFromCart()
    {
        if (SelectedCartItem == null) return;
        Cart.Remove(SelectedCartItem);
        SelectedCartItem = null;
        OnPropertyChanged(nameof(CartTotal));
    }

    private void ClearCart()
    {
        Cart.Clear();
        OnPropertyChanged(nameof(CartTotal));
    }

    private async Task PlaceOrderAsync()
    {
        if (Cart.Count == 0) return;

        var username = _auth.CurrentUser?.Username ?? "Клиент";
        var orderNumber = $"CLT-{username}-{DateTime.Now:yyyyMMddHHmm}";

        var items = Cart.Select(c => new OrderItem
        {
            PartId = c.Part.Id,
            Quantity = c.Quantity,
            UnitPrice = c.UnitPrice
        }).ToList();

        var order = new Order
        {
            OrderNumber = orderNumber,
            Status = "new",
            CreatedAt = DateTime.UtcNow,
            TotalAmount = Cart.Sum(c => c.Subtotal),
            Items = items
        };

        await _orderRepo.AddAsync(order);

        // Уведомление сотруднику
        _notifications.Add(
            "🛒 Новый заказ от клиента",
            $"Клиент «{username}» оформил заказ {orderNumber} на сумму {order.TotalAmount:N2} ₽. Требуется подтверждение.",
            orderNumber,
            order.Id);

        Cart.Clear();
        OnPropertyChanged(nameof(CartTotal));
        ErrorMessage = string.Empty;

        MessageBox.Show(
            $"Заказ {orderNumber} успешно оформлен!\nСотрудник получит уведомление и подтвердит его.",
            "Заказ оформлен", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
