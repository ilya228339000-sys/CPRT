using AutoPartsApp.Models;
using AutoPartsApp.Repositories;
using AutoPartsApp.Services;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace AutoPartsApp.ViewModels;

public class SuppliersViewModel : BaseViewModel
{
    private readonly IRepository<Supplier> _repo;

    private ObservableCollection<Supplier> _suppliers = [];
    public ObservableCollection<Supplier> Suppliers
    {
        get => _suppliers;
        private set => SetField(ref _suppliers, value);
    }

    private Supplier? _selectedSupplier;
    public Supplier? SelectedSupplier
    {
        get => _selectedSupplier;
        set => SetField(ref _selectedSupplier, value);
    }

    private bool _hasValidationError;
    public bool HasValidationError
    {
        get => _hasValidationError;
        set => SetField(ref _hasValidationError, value);
    }

    public ICommand LoadCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand NewSupplierCommand { get; }

    public SuppliersViewModel(IRepository<Supplier> repo)
    {
        _repo = repo;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
        SaveCommand = new AsyncRelayCommand(SaveAsync);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync, () => SelectedSupplier != null);
        NewSupplierCommand = new RelayCommand(() => SelectedSupplier = new Supplier());
    }

    public async Task LoadAsync()
    {
        var all = await _repo.GetAllAsync();
        var list = all.ToList();

        Application.Current.Dispatcher.Invoke(() =>
        {
            Suppliers.Clear();
            foreach (var s in list)
                Suppliers.Add(s);
        });
    }

    public async Task SaveAsync()
    {
        if (SelectedSupplier is not { } supplier) return;

        var error = ValidateWithMessages(supplier);
        if (error != null)
        {
            HasValidationError = true;
            MessageBox.Show(error, "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        HasValidationError = false;

        if (supplier.Id == 0)
        {
            var saved = await _repo.AddAsync(supplier);
            Application.Current.Dispatcher.Invoke(() =>
            {
                Suppliers.Add(saved);
                SelectedSupplier = saved;
            });
        }
        else
        {
            await _repo.UpdateAsync(supplier);
            Application.Current.Dispatcher.Invoke(() =>
            {
                var index = Suppliers.IndexOf(supplier);
                if (index >= 0) Suppliers[index] = supplier;
            });
        }

        MessageBox.Show("Сохранено успешно.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public async Task DeleteAsync()
    {
        if (SelectedSupplier is not { } supplier || supplier.Id == 0) return;

        var confirm = MessageBox.Show(
            $"Удалить поставщика «{supplier.Name}»?",
            "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (confirm != MessageBoxResult.Yes) return;

        try
        {
            await _repo.DeleteAsync(supplier.Id);
            Application.Current.Dispatcher.Invoke(() =>
            {
                Suppliers.Remove(supplier);
                SelectedSupplier = null;
            });
        }
        catch (DbUpdateException)
        {
            MessageBox.Show(
                "Невозможно удалить поставщика: на него ссылаются запчасти или заказы. " +
                "Сначала удалите или переназначьте связанные записи.",
                "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    public static bool Validate(Supplier supplier)
    {
        if (string.IsNullOrWhiteSpace(supplier.Name)) return false;
        return true;
    }

    public static string? ValidateWithMessages(Supplier supplier)
    {
        var nameErr = ValidationHelper.ValidateRequired(supplier.Name, "Наименование");

        // Email поставщика — необязательный, но если заполнен — должен быть корректным
        string? emailErr = null;
        if (!string.IsNullOrWhiteSpace(supplier.Email))
            emailErr = ValidationHelper.ValidateEmail(supplier.Email);

        // Телефон поставщика — необязательный, но если заполнен — проверяем формат
        string? phoneErr = null;
        if (!string.IsNullOrWhiteSpace(supplier.Phone))
        {
            // Для поставщиков допускаем более свободный формат (не только +XXXXXXXXXXX)
            if (supplier.Phone.Length > 20)
                phoneErr = "Телефон не может быть длиннее 20 символов.";
        }

        return ValidationHelper.Combine(nameErr, emailErr, phoneErr);
    }
}
