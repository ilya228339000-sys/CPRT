using AutoPartsApp.Models;
using AutoPartsApp.Services;
using AutoPartsApp.Views;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Windows;
using System.Windows.Input;

namespace AutoPartsApp.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly AuthService _auth;

    // ── Общие поля ───────────────────────────────────────────────────────────
    private string _password      = string.Empty;
    private string _errorMessage  = string.Empty;
    private bool   _isRegisterMode = false;

    // Вкладка регистрации: "Customer" или "Employee"
    private string _registerTab = "Customer";

    // ── Поля клиента ─────────────────────────────────────────────────────────
    private string _customerFirstName = string.Empty;
    private string _customerLastName  = string.Empty;
    private string _customerPhone     = string.Empty;
    private string _customerEmail     = string.Empty;
    private string _customerPassport  = string.Empty;

    // ── Поля сотрудника ──────────────────────────────────────────────────────
    private string _employeeLastName   = string.Empty;
    private string _employeeFirstName  = string.Empty;
    private string _employeeMiddleName = string.Empty;
    private string _employeePhone      = string.Empty;
    private string _employeeEmail      = string.Empty;
    private string _employeePassport   = string.Empty;

    // ── Поля входа ───────────────────────────────────────────────────────────
    private string _loginUsername = string.Empty;

    // ── Публичные свойства ───────────────────────────────────────────────────

    public string Password     { get => _password;     set => SetField(ref _password, value); }
    public string ErrorMessage { get => _errorMessage; set => SetField(ref _errorMessage, value); }

    public string LoginUsername
    {
        get => _loginUsername;
        set => SetField(ref _loginUsername, value);
    }

    public bool IsRegisterMode
    {
        get => _isRegisterMode;
        set
        {
            SetField(ref _isRegisterMode, value);
            OnPropertyChanged(nameof(Title));
            OnPropertyChanged(nameof(ToggleModeText));
            OnPropertyChanged(nameof(IsLoginMode));
        }
    }

    public bool IsLoginMode => !_isRegisterMode;

    public string RegisterTab
    {
        get => _registerTab;
        set
        {
            SetField(ref _registerTab, value);
            OnPropertyChanged(nameof(IsCustomerTab));
            OnPropertyChanged(nameof(IsEmployeeTab));
        }
    }

    public bool IsCustomerTab  => RegisterTab == "Customer";
    public bool IsEmployeeTab  => RegisterTab == "Employee";

    // Клиент
    public string CustomerFirstName { get => _customerFirstName; set => SetField(ref _customerFirstName, value); }
    public string CustomerLastName  { get => _customerLastName;  set => SetField(ref _customerLastName,  value); }
    public string CustomerPhone     { get => _customerPhone;     set => SetField(ref _customerPhone,     value); }
    public string CustomerEmail     { get => _customerEmail;     set => SetField(ref _customerEmail,     value); }
    public string CustomerPassport  { get => _customerPassport;  set => SetField(ref _customerPassport,  value); }

    // Сотрудник
    public string EmployeeLastName   { get => _employeeLastName;   set => SetField(ref _employeeLastName,   value); }
    public string EmployeeFirstName  { get => _employeeFirstName;  set => SetField(ref _employeeFirstName,  value); }
    public string EmployeeMiddleName { get => _employeeMiddleName; set => SetField(ref _employeeMiddleName, value); }
    public string EmployeePhone      { get => _employeePhone;      set => SetField(ref _employeePhone,      value); }
    public string EmployeeEmail      { get => _employeeEmail;      set => SetField(ref _employeeEmail,      value); }
    public string EmployeePassport   { get => _employeePassport;   set => SetField(ref _employeePassport,   value); }

    public string Title          => IsRegisterMode ? "Регистрация" : "Вход";
    public string ToggleModeText => IsRegisterMode
        ? "Уже есть аккаунт? Войти"
        : "Нет аккаунта? Зарегистрироваться";

    // ── Команды ──────────────────────────────────────────────────────────────

    public ICommand LoginCommand           { get; }
    public ICommand RegisterCommand        { get; }
    public ICommand ToggleModeCommand      { get; }
    public ICommand AdminLoginCommand      { get; }
    public ICommand ForceCloseCommand      { get; }
    public ICommand SwitchToCustomerTab    { get; }
    public ICommand SwitchToEmployeeTab    { get; }

    public event Action? LoginSucceeded;
    public event Action? AdminLoginSucceeded;

    public LoginViewModel(AuthService auth)
    {
        _auth = auth;
        LoginCommand        = new AsyncRelayCommand(DoLoginAsync);
        RegisterCommand     = new AsyncRelayCommand(DoRegisterAsync);
        ToggleModeCommand   = new RelayCommand(() =>
        {
            IsRegisterMode = !IsRegisterMode;
            ErrorMessage   = string.Empty;
        });
        AdminLoginCommand   = new RelayCommand(DoAdminLogin);
        ForceCloseCommand   = new RelayCommand(ForceCloseApplication);
        SwitchToCustomerTab = new RelayCommand(() => { RegisterTab = "Customer"; ErrorMessage = string.Empty; });
        SwitchToEmployeeTab = new RelayCommand(() => { RegisterTab = "Employee"; ErrorMessage = string.Empty; });
    }

    // ── Логика ───────────────────────────────────────────────────────────────

    private async Task DoLoginAsync()
    {
        ErrorMessage = string.Empty;
        var (ok, err) = await _auth.LoginAsync(LoginUsername, Password);
        if (ok) LoginSucceeded?.Invoke();
        else    ErrorMessage = err;
    }

    private async Task DoRegisterAsync()
    {
        ErrorMessage = string.Empty;

        if (IsCustomerTab)
        {
            var (ok, err) = await _auth.RegisterCustomerAsync(
                CustomerFirstName, CustomerLastName,
                CustomerPhone, CustomerEmail,
                CustomerPassport, Password);
            if (ok) LoginSucceeded?.Invoke();
            else    ErrorMessage = err;
        }
        else
        {
            var (ok, err) = await _auth.RegisterEmployeeAsync(
                EmployeeLastName, EmployeeFirstName, EmployeeMiddleName,
                EmployeePhone, EmployeeEmail,
                EmployeePassport, Password);
            if (ok) LoginSucceeded?.Invoke();
            else    ErrorMessage = err;
        }
    }

    private void DoAdminLogin()
    {
        var dlg = new AdminPasswordDialog();
        if (dlg.ShowDialog() != true) return;

        if (!_auth.VerifyAdminPassword(dlg.EnteredPassword))
        {
            ErrorMessage = "Неверный пароль администратора.";
            return;
        }

        _auth.LoginAsAdmin();
        AdminLoginSucceeded?.Invoke();
    }

    private void ForceCloseApplication()
    {
        try   { Application.Current.Shutdown(); }
        catch { Environment.Exit(0); }
    }
}
