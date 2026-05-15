using AutoPartsApp.Models;
using AutoPartsApp.Repositories;
using AutoPartsApp.Services;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace AutoPartsApp.ViewModels;

public class PartsViewModel : BaseViewModel
{
    private readonly IRepository<Part> _repo;

    private ObservableCollection<Part> _parts = [];
    public ObservableCollection<Part> Parts
    {
        get => _parts;
        private set => SetField(ref _parts, value);
    }

    private Part? _selectedPart;
    public Part? SelectedPart
    {
        get => _selectedPart;
        set => SetField(ref _selectedPart, value);
    }

    private string _filterText = string.Empty;
    public string FilterText
    {
        get => _filterText;
        set
        {
            if (SetField(ref _filterText, value))
                _ = LoadAsync(value);
        }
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
    public ICommand NewPartCommand { get; }

    public PartsViewModel(IRepository<Part> repo)
    {
        _repo = repo;
        LoadCommand = new AsyncRelayCommand(() => LoadAsync(FilterText));
        SaveCommand = new AsyncRelayCommand(SaveAsync);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync, () => SelectedPart != null);
        NewPartCommand = new RelayCommand(() => SelectedPart = new Part());
    }

    public async Task LoadAsync(string filter = "")
    {
        var all = await _repo.GetAllAsync();

        IEnumerable<Part> parts = all.ToList();
        if (!string.IsNullOrEmpty(filter))
        {
            parts = parts.Where(p =>
                (p.Name?.Contains(filter, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (p.Article?.Contains(filter, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (p.Category?.Contains(filter, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        var list = parts.ToList();

        Application.Current.Dispatcher.Invoke(() =>
        {
            Parts.Clear();
            foreach (var part in list)
                Parts.Add(part);
        });
    }

    public async Task SaveAsync()
    {
        if (SelectedPart is not { } part) return;

        var error = ValidateWithMessages(part);
        if (error != null)
        {
            HasValidationError = true;
            MessageBox.Show(error, "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        HasValidationError = false;

        if (part.Id == 0)
        {
            var savedPart = await _repo.AddAsync(part);
            Application.Current.Dispatcher.Invoke(() =>
            {
                Parts.Add(savedPart);
                SelectedPart = savedPart;
            });
        }
        else
        {
            await _repo.UpdateAsync(part);
            Application.Current.Dispatcher.Invoke(() =>
            {
                var index = Parts.IndexOf(part);
                if (index >= 0) Parts[index] = part;
            });
        }

        MessageBox.Show("Сохранено успешно.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public async Task DeleteAsync()
    {
        if (SelectedPart is not { } part || part.Id == 0) return;

        var confirm = MessageBox.Show(
            $"Удалить запчасть «{part.Name}»?",
            "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (confirm != MessageBoxResult.Yes) return;

        try
        {
            await _repo.DeleteAsync(part.Id);
            Application.Current.Dispatcher.Invoke(() =>
            {
                Parts.Remove(part);
                SelectedPart = null;
            });
        }
        catch (DbUpdateException)
        {
            MessageBox.Show(
                "Невозможно удалить запчасть: на неё ссылаются связанные записи (заказы или склад). " +
                "Сначала удалите связанные записи.",
                "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    public static bool Validate(Part part)
    {
        if (string.IsNullOrWhiteSpace(part.Article)) return false;
        if (string.IsNullOrWhiteSpace(part.Name)) return false;
        if (part.UnitPrice < 0) return false;
        return true;
    }

    public static string? ValidateWithMessages(Part part)
    {
        return ValidationHelper.Combine(
            ValidationHelper.ValidateRequired(part.Article, "Артикул"),
            ValidationHelper.ValidateRequired(part.Name,    "Наименование"),
            ValidationHelper.ValidatePrice(part.UnitPrice));
    }
}
