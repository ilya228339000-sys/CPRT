using AutoPartsApp.Models;
using AutoPartsApp.Services;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace AutoPartsApp.ViewModels;

public class AdminViewModel : BaseViewModel
{
    private readonly AuthService _auth;

    private ObservableCollection<User> _users = [];
    public ObservableCollection<User> Users
    {
        get => _users;
        private set => SetField(ref _users, value);
    }

    private User? _selectedUser;
    public User? SelectedUser
    {
        get => _selectedUser;
        set
        {
            if (SetField(ref _selectedUser, value) && value != null)
            {
                EditUsername = value.Username;
                EditRole = value.Role;
                EditPassword = string.Empty;
            }
        }
    }

    // Поля формы
    private string _editUsername = string.Empty;
    public string EditUsername
    {
        get => _editUsername;
        set => SetField(ref _editUsername, value);
    }

    private string _editPassword = string.Empty;
    public string EditPassword
    {
        get => _editPassword;
        set => SetField(ref _editPassword, value);
    }

    private UserRole _editRole = UserRole.Customer;
    public UserRole EditRole
    {
        get => _editRole;
        set => SetField(ref _editRole, value);
    }

    public UserRole[] Roles { get; } = [UserRole.Customer, UserRole.Employee];

    public ICommand LoadCommand { get; }
    public ICommand AddUserCommand { get; }
    public ICommand DeleteUserCommand { get; }
    public ICommand BlacklistCommand { get; }
    public ICommand UnblacklistCommand { get; }
    public ICommand NewUserCommand { get; }

    public AdminViewModel(AuthService auth)
    {
        _auth = auth;
        LoadCommand        = new RelayCommand(Load);
        AddUserCommand     = new AsyncRelayCommand(AddUserAsync);
        DeleteUserCommand  = new RelayCommand(DeleteUser, () => SelectedUser != null);
        BlacklistCommand   = new RelayCommand(Blacklist,   () => SelectedUser is { IsBlacklisted: false });
        UnblacklistCommand = new RelayCommand(Unblacklist, () => SelectedUser is { IsBlacklisted: true });
        NewUserCommand     = new RelayCommand(() =>
        {
            SelectedUser = null;
            EditUsername = string.Empty;
            EditPassword = string.Empty;
            EditRole = UserRole.Customer;
        });
    }

    public void Load()
    {
        var all = _auth.LoadAll();
        Users.Clear();
        foreach (var u in all) Users.Add(u);
    }

    private async Task AddUserAsync()
    {
        if (string.IsNullOrWhiteSpace(EditUsername))
        {
            MessageBox.Show("Введите имя пользователя.", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (EditPassword.Length < 4)
        {
            MessageBox.Show("Пароль должен содержать минимум 4 символа.", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var (ok, err) = await _auth.AddUserAsync(EditUsername, EditPassword, EditRole);
        if (!ok)
        {
            MessageBox.Show(err, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Load();
        EditUsername = string.Empty;
        EditPassword = string.Empty;
        MessageBox.Show("Пользователь добавлен.", "Успех",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void DeleteUser()
    {
        if (SelectedUser == null) return;
        var confirm = MessageBox.Show(
            $"Удалить пользователя «{SelectedUser.Username}»?",
            "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (confirm != MessageBoxResult.Yes) return;

        var (ok, err) = _auth.DeleteUser(SelectedUser.Username);
        if (!ok) MessageBox.Show(err, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        else Load();
    }

    private void Blacklist()
    {
        if (SelectedUser == null) return;
        var confirm = MessageBox.Show(
            $"Добавить «{SelectedUser.Username}» в чёрный список?",
            "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (confirm != MessageBoxResult.Yes) return;

        _auth.SetBlacklisted(SelectedUser.Username, true);
        Load();
    }

    private void Unblacklist()
    {
        if (SelectedUser == null) return;
        _auth.SetBlacklisted(SelectedUser.Username, false);
        Load();
        MessageBox.Show($"«{SelectedUser?.Username}» удалён из чёрного списка.",
            "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
