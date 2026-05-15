using AutoPartsApp.Models;
using AutoPartsApp.Repositories;
using AutoPartsApp.Services;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace AutoPartsApp.ViewModels;

// Редактируемая строка позиции заказа
public class EditableOrderItem : BaseViewModel
{
    private Part? _part;
    private int _quantity = 1;
    private decimal _unitPrice;

    public Part? Part
    {
        get => _part;
        set
        {
            if (SetField(ref _part, value))
            {
                UnitPrice = value?.UnitPrice ?? 0;
                OnPropertyChanged(nameof(Subtotal));
            }
        }
    }

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (SetField(ref _quantity, value < 1 ? 1 : value))
                OnPropertyChanged(nameof(Subtotal));
        }
    }

    public decimal UnitPrice
    {
        get => _unitPrice;
        set
        {
            if (SetField(ref _unitPrice, value))
                OnPropertyChanged(nameof(Subtotal));
        }
    }

    public decimal Subtotal => Quantity * UnitPrice;

    public int ExistingId { get; set; } // 0 = новая позиция
    public int ExistingOrderId { get; set; }
}

public class OrdersViewModel : BaseViewModel
{
    private readonly IRepository<Order> _orderRepo;
    private readonly IRepository<Supplier> _supplierRepo;
    private readonly IRepository<Part> _partRepo;

    private static readonly string[] ValidStatuses = ["new", "processing", "completed", "cancelled"];

    // --- Список заказов ---
    private ObservableCollection<Order> _orders = [];
    public ObservableCollection<Order> Orders
    {
        get => _orders;
        private set => SetField(ref _orders, value);
    }

    private Order? _selectedOrder;
    public Order? SelectedOrder
    {
        get => _selectedOrder;
        set
        {
            if (SetField(ref _selectedOrder, value))
                LoadSelectedOrder();
        }
    }

    // --- Форма редактирования ---
    private string _editOrderNumber = string.Empty;
    public string EditOrderNumber
    {
        get => _editOrderNumber;
        set => SetField(ref _editOrderNumber, value);
    }

    private string _editStatus = "new";
    public string EditStatus
    {
        get => _editStatus;
        set => SetField(ref _editStatus, value);
    }

    private Supplier? _editSupplier;
    public Supplier? EditSupplier
    {
        get => _editSupplier;
        set => SetField(ref _editSupplier, value);
    }

    public decimal EditTotal => EditItems.Sum(i => i.Subtotal);

    // --- Позиции редактируемого заказа ---
    private ObservableCollection<EditableOrderItem> _editItems = [];
    public ObservableCollection<EditableOrderItem> EditItems
    {
        get => _editItems;
        private set => SetField(ref _editItems, value);
    }

    private EditableOrderItem? _selectedEditItem;
    public EditableOrderItem? SelectedEditItem
    {
        get => _selectedEditItem;
        set => SetField(ref _selectedEditItem, value);
    }

    // --- Справочники ---
    private ObservableCollection<Supplier> _suppliers = [];
    public ObservableCollection<Supplier> Suppliers
    {
        get => _suppliers;
        private set => SetField(ref _suppliers, value);
    }

    private ObservableCollection<Part> _parts = [];
    public ObservableCollection<Part> Parts
    {
        get => _parts;
        private set => SetField(ref _parts, value);
    }

    public string[] Statuses { get; } = ValidStatuses;

    private bool _isEditing;
    public bool IsEditing
    {
        get => _isEditing;
        set => SetField(ref _isEditing, value);
    }

    private string _errorMessage = string.Empty;
    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetField(ref _errorMessage, value);
    }

    // --- Команды ---
    public ICommand LoadCommand { get; }
    public ICommand NewOrderCommand { get; }
    public ICommand EditOrderCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CancelEditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand AddItemCommand { get; }
    public ICommand RemoveItemCommand { get; }
    public ICommand PrintCommand { get; }
    public ICommand PreviewCommand { get; }

    public OrdersViewModel(
        IRepository<Order> orderRepo,
        IRepository<Supplier> supplierRepo,
        IRepository<Part> partRepo)
    {
        _orderRepo = orderRepo;
        _supplierRepo = supplierRepo;
        _partRepo = partRepo;

        LoadCommand = new AsyncRelayCommand(LoadAsync);
        NewOrderCommand = new RelayCommand(CreateNewOrder);
        EditOrderCommand = new RelayCommand(StartEdit, () => SelectedOrder != null);
        SaveCommand = new AsyncRelayCommand(SaveAsync);
        CancelEditCommand = new RelayCommand(CancelEdit);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync, () => SelectedOrder != null);
        AddItemCommand = new RelayCommand(AddItem);
        RemoveItemCommand = new RelayCommand(RemoveItem, () => SelectedEditItem != null);
        PrintCommand = new RelayCommand(
            () => PrintService.PrintOrder(SelectedOrder!),
            () => SelectedOrder != null);
        PreviewCommand = new RelayCommand(
            () => PrintService.PreviewOrder(SelectedOrder!),
            () => SelectedOrder != null);
    }

    public async Task LoadAsync()
    {
        var orders = (await _orderRepo.GetAllAsync()).ToList();
        var suppliers = (await _supplierRepo.GetAllAsync()).ToList();
        var parts = (await _partRepo.GetAllAsync()).ToList();

        Application.Current.Dispatcher.Invoke(() =>
        {
            Orders.Clear();
            foreach (var o in orders) Orders.Add(o);

            Suppliers.Clear();
            foreach (var s in suppliers) Suppliers.Add(s);

            Parts.Clear();
            foreach (var p in parts) Parts.Add(p);
        });
    }

    private void LoadSelectedOrder()
    {
        IsEditing = false;
        ErrorMessage = string.Empty;
        ((RelayCommand)EditOrderCommand).NotifyCanExecuteChanged();
        ((AsyncRelayCommand)DeleteCommand).NotifyCanExecuteChanged();
        ((RelayCommand)PrintCommand).NotifyCanExecuteChanged();
        ((RelayCommand)PreviewCommand).NotifyCanExecuteChanged();
    }

    private void CreateNewOrder()
    {
        SelectedOrder = null;
        EditOrderNumber = $"ORD-{DateTime.Now:yyyyMMdd-HHmm}";
        EditStatus = "new";
        EditSupplier = null;
        EditItems.Clear();
        IsEditing = true;
        ErrorMessage = string.Empty;
    }

    private void StartEdit()
    {
        if (SelectedOrder == null) return;

        EditOrderNumber = SelectedOrder.OrderNumber;
        EditStatus = SelectedOrder.Status;
        EditSupplier = Suppliers.FirstOrDefault(s => s.Id == SelectedOrder.SupplierId);

        EditItems.Clear();
        foreach (var item in SelectedOrder.Items)
        {
            var part = Parts.FirstOrDefault(p => p.Id == item.PartId);
            var ei = new EditableOrderItem
            {
                ExistingId = item.Id,
                ExistingOrderId = item.OrderId,
                Part = part,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            };
            ei.PropertyChanged += (_, _) => OnPropertyChanged(nameof(EditTotal));
            EditItems.Add(ei);
        }

        IsEditing = true;
        ErrorMessage = string.Empty;
    }

    private void CancelEdit()
    {
        IsEditing = false;
        ErrorMessage = string.Empty;
    }

    private void AddItem()
    {
        var ei = new EditableOrderItem();
        ei.PropertyChanged += (_, _) => OnPropertyChanged(nameof(EditTotal));
        EditItems.Add(ei);
        SelectedEditItem = ei;
        OnPropertyChanged(nameof(EditTotal));
    }

    private void RemoveItem()
    {
        if (SelectedEditItem == null) return;
        EditItems.Remove(SelectedEditItem);
        SelectedEditItem = null;
        OnPropertyChanged(nameof(EditTotal));
    }

    public async Task SaveAsync()
    {
        // Валидация номера заказа
        var numErr = ValidationHelper.ValidateRequired(EditOrderNumber, "Номер заказа");
        if (numErr != null) { ErrorMessage = numErr; return; }

        // Валидация статуса
        var statusErr = ValidationHelper.ValidateOrderStatus(EditStatus);
        if (statusErr != null) { ErrorMessage = statusErr; return; }

        // Валидация позиций
        if (EditItems.Count == 0)
        {
            ErrorMessage = "Добавьте хотя бы одну позицию.";
            return;
        }
        if (EditItems.Any(i => i.Part == null))
        {
            ErrorMessage = "Выберите деталь для каждой позиции.";
            return;
        }

        // Валидация количества и цены каждой позиции
        foreach (var item in EditItems)
        {
            var qtyErr   = ValidationHelper.ValidateQuantity(item.Quantity);
            var priceErr = ValidationHelper.ValidatePrice(item.UnitPrice);
            var itemErr  = ValidationHelper.Combine(qtyErr, priceErr);
            if (itemErr != null)
            {
                ErrorMessage = $"Позиция «{item.Part?.Name}»: {itemErr}";
                return;
            }
        }

        ErrorMessage = string.Empty;

        var items = EditItems.Select(ei => new OrderItem
        {
            Id = ei.ExistingId,
            OrderId = ei.ExistingOrderId,
            PartId = ei.Part!.Id,
            Quantity = ei.Quantity,
            UnitPrice = ei.UnitPrice
        }).ToList();

        if (SelectedOrder == null)
        {
            // Новый заказ
            var order = new Order
            {
                OrderNumber = EditOrderNumber,
                Status = EditStatus,
                SupplierId = EditSupplier?.Id,
                CreatedAt = DateTime.UtcNow,
                TotalAmount = items.Sum(i => i.Quantity * i.UnitPrice),
                Items = items
            };
            await _orderRepo.AddAsync(order);
        }
        else
        {
            // Обновление
            SelectedOrder.OrderNumber = EditOrderNumber;
            SelectedOrder.Status = EditStatus;
            SelectedOrder.SupplierId = EditSupplier?.Id;
            SelectedOrder.TotalAmount = items.Sum(i => i.Quantity * i.UnitPrice);
            SelectedOrder.Items = items;
            await _orderRepo.UpdateAsync(SelectedOrder);
        }

        IsEditing = false;
        await LoadAsync();
    }

    public async Task DeleteAsync()
    {
        if (SelectedOrder == null) return;

        var confirm = MessageBox.Show(
            $"Удалить заказ «{SelectedOrder.OrderNumber}»?",
            "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (confirm != MessageBoxResult.Yes) return;

        try
        {
            await _orderRepo.DeleteAsync(SelectedOrder.Id);
            Application.Current.Dispatcher.Invoke(() =>
            {
                Orders.Remove(SelectedOrder);
                SelectedOrder = null;
                IsEditing = false;
            });
        }
        catch (DbUpdateException)
        {
            ErrorMessage = "Невозможно удалить заказ.";
        }
    }
}
