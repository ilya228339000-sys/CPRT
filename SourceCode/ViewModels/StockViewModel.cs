using AutoPartsApp.Models;
using AutoPartsApp.Repositories;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace AutoPartsApp.ViewModels;

public class StockViewModel : BaseViewModel
{
    private readonly StockRepository _repo;

    private ObservableCollection<StockItem> _allItems = [];
    private ObservableCollection<StockItem> _items = [];
    public ObservableCollection<StockItem> Items
    {
        get => _items;
        private set => SetField(ref _items, value);
    }

    private StockItem? _selected;
    public StockItem? Selected
    {
        get => _selected;
        set => SetField(ref _selected, value);
    }

    private string _filter = string.Empty;
    public string Filter
    {
        get => _filter;
        set
        {
            if (SetField(ref _filter, value))
                ApplyFilter();
        }
    }

    private string _categoryFilter = "Все";
    public string CategoryFilter
    {
        get => _categoryFilter;
        set
        {
            if (SetField(ref _categoryFilter, value))
                ApplyFilter();
        }
    }

    private bool _showLowStock;
    public bool ShowLowStock
    {
        get => _showLowStock;
        set
        {
            if (SetField(ref _showLowStock, value))
                ApplyFilter();
        }
    }

    private ObservableCollection<string> _categories = ["Все"];
    public ObservableCollection<string> Categories
    {
        get => _categories;
        private set => SetField(ref _categories, value);
    }

    // Статистика
    public int TotalPositions => _allItems.Count;
    public int LowStockCount => _allItems.Count(i => i.Quantity <= 5);
    public int OutOfStockCount => _allItems.Count(i => i.Quantity == 0);
    public decimal TotalValue => _allItems.Sum(i => i.Quantity * (i.Part?.UnitPrice ?? 0));

    // Редактирование
    private int _editQuantity;
    public int EditQuantity
    {
        get => _editQuantity;
        set => SetField(ref _editQuantity, value);
    }

    private string _editLocation = string.Empty;
    public string EditLocation
    {
        get => _editLocation;
        set => SetField(ref _editLocation, value);
    }

    private int _adjustDelta = 1;
    public int AdjustDelta
    {
        get => _adjustDelta;
        set => SetField(ref _adjustDelta, value);
    }

    public ICommand LoadCommand { get; }
    public ICommand SaveQuantityCommand { get; }
    public ICommand AddStockCommand { get; }
    public ICommand RemoveStockCommand { get; }

    public StockViewModel(StockRepository repo)
    {
        _repo = repo;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
        SaveQuantityCommand = new AsyncRelayCommand(SaveQuantityAsync, () => Selected != null);
        AddStockCommand = new AsyncRelayCommand(AddStockAsync, () => Selected != null);
        RemoveStockCommand = new AsyncRelayCommand(RemoveStockAsync, () => Selected != null);
    }

    public async Task LoadAsync()
    {
        var items = await _repo.GetAllAsync();

        Application.Current.Dispatcher.Invoke(() =>
        {
            _allItems.Clear();
            foreach (var i in items) _allItems.Add(i);

            // Обновить категории
            var cats = new[] { "Все" }
                .Concat(items.Select(i => i.Part?.Category ?? "—")
                    .Where(c => !string.IsNullOrEmpty(c))
                    .Distinct()
                    .OrderBy(c => c))
                .ToList();
            Categories.Clear();
            foreach (var c in cats) Categories.Add(c);

            ApplyFilter();
            OnPropertyChanged(nameof(TotalPositions));
            OnPropertyChanged(nameof(LowStockCount));
            OnPropertyChanged(nameof(OutOfStockCount));
            OnPropertyChanged(nameof(TotalValue));
        });
    }

    private void ApplyFilter()
    {
        var filtered = _allItems.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(Filter))
            filtered = filtered.Where(i =>
                (i.Part?.Name?.Contains(Filter, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (i.Part?.Article?.Contains(Filter, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (i.Location?.Contains(Filter, StringComparison.OrdinalIgnoreCase) ?? false));

        if (CategoryFilter != "Все")
            filtered = filtered.Where(i => i.Part?.Category == CategoryFilter);

        if (ShowLowStock)
            filtered = filtered.Where(i => i.Quantity <= 5);

        Items.Clear();
        foreach (var i in filtered) Items.Add(i);
    }

    private void LoadSelected()
    {
        if (Selected == null) return;
        EditQuantity = Selected.Quantity;
        EditLocation = Selected.Location ?? string.Empty;
    }

    public void OnSelectionChanged()
    {
        LoadSelected();
        ((AsyncRelayCommand)SaveQuantityCommand).NotifyCanExecuteChanged();
        ((AsyncRelayCommand)AddStockCommand).NotifyCanExecuteChanged();
        ((AsyncRelayCommand)RemoveStockCommand).NotifyCanExecuteChanged();
    }

    private async Task SaveQuantityAsync()
    {
        if (Selected == null) return;
        await _repo.UpdateQuantityAsync(Selected.Id, EditQuantity);
        await _repo.UpdateLocationAsync(Selected.Id, EditLocation);
        await LoadAsync();
    }

    private async Task AddStockAsync()
    {
        if (Selected == null) return;
        await _repo.AdjustQuantityAsync(Selected.Id, AdjustDelta);
        await LoadAsync();
    }

    private async Task RemoveStockAsync()
    {
        if (Selected == null) return;
        await _repo.AdjustQuantityAsync(Selected.Id, -AdjustDelta);
        await LoadAsync();
    }
}
