using AutoPartsApp.Models;
using AutoPartsApp.Services;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace AutoPartsApp.ViewModels;

public class ProfileViewModel : BaseViewModel
{
    private readonly ProfileService _profileService;
    private readonly AuthService    _authService;
    private readonly DispatcherTimer _workTimer;
    private UserProfile _profile;

    // ── Поля профиля ─────────────────────────────────────────────────────────
    private string _firstName    = string.Empty;
    private string _lastName     = string.Empty;
    private string _middleName   = string.Empty;
    private string _email        = string.Empty;
    private string _phone        = string.Empty;
    private string _passport     = string.Empty;
    private BitmapImage? _avatar;
    private string _workedTime   = "0 ч 0 мин";
    private string _saveMessage  = string.Empty;

    public string FirstName   { get => _firstName;   set => SetField(ref _firstName,   value); }
    public string LastName    { get => _lastName;    set => SetField(ref _lastName,    value); }
    public string MiddleName  { get => _middleName;  set => SetField(ref _middleName,  value); }
    public string Email       { get => _email;       set => SetField(ref _email,       value); }
    public string Phone       { get => _phone;       set => SetField(ref _phone,       value); }
    public string Passport    { get => _passport;    set => SetField(ref _passport,    value); }

    public BitmapImage? Avatar
    {
        get => _avatar;
        set => SetField(ref _avatar, value);
    }

    public string WorkedTime
    {
        get => _workedTime;
        set => SetField(ref _workedTime, value);
    }

    public string SaveMessage
    {
        get => _saveMessage;
        set => SetField(ref _saveMessage, value);
    }

    public string Username    => _authService.CurrentUser?.Username    ?? string.Empty;
    public string DisplayName => _authService.CurrentUser?.DisplayName ?? Username;
    public string RoleLabel   => _authService.CurrentUser?.Role switch
    {
        UserRole.Admin    => "Администратор",
        UserRole.Employee => "Сотрудник",
        UserRole.Customer => "Клиент",
        _                 => string.Empty
    };

    /// <summary>Показывать ли поле «Отчество» (только для сотрудников)</summary>
    public bool IsEmployee => _authService.CurrentUser?.Role == UserRole.Employee;

    public ICommand SaveCommand       { get; }
    public ICommand PickAvatarCommand { get; }

    public ProfileViewModel(ProfileService profileService, AuthService authService)
    {
        _profileService = profileService;
        _authService    = authService;

        _profile = _profileService.GetOrCreate(Username);
        _profileService.RecordLogin(Username);

        LoadFromUser();

        SaveCommand       = new RelayCommand(Save);
        PickAvatarCommand = new RelayCommand(PickAvatar);

        _workTimer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(1) };
        _workTimer.Tick += (_, _) =>
        {
            _profileService.AddWorkedTime(Username, 1);
            _profile = _profileService.GetOrCreate(Username);
            UpdateWorkedTime();
        };
        _workTimer.Start();
    }

    // ── Загрузка ─────────────────────────────────────────────────────────────

    private void LoadFromUser()
    {
        var user = _authService.CurrentUser;
        if (user != null)
        {
            FirstName  = user.FirstName;
            LastName   = user.LastName;
            MiddleName = user.MiddleName;
            Email      = user.Email;
            Phone      = user.Phone;
            Passport   = user.Passport;
        }
        else
        {
            // Fallback: старый профиль
            FirstName = _profile.FullName;
            Email     = _profile.Email;
            Phone     = _profile.Phone;
        }

        LoadAvatar(_profile.AvatarPath);
        UpdateWorkedTime();
    }

    private void UpdateWorkedTime()
    {
        var total = (int)_profile.TotalWorkedMinutes;
        WorkedTime = $"{total / 60} ч {total % 60} мин";
    }

    private void LoadAvatar(string path)
    {
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) { Avatar = null; return; }
        try
        {
            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.UriSource    = new Uri(path, UriKind.Absolute);
            bmp.CacheOption  = BitmapCacheOption.OnLoad;
            bmp.EndInit();
            Avatar = bmp;
        }
        catch { Avatar = null; }
    }

    // ── Команды ──────────────────────────────────────────────────────────────

    private void PickAvatar()
    {
        var dlg = new OpenFileDialog
        {
            Title  = "Выберите фото",
            Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
            Multiselect = false
        };
        if (dlg.ShowDialog() != true) return;

        var destDir  = Path.Combine(AppContext.BaseDirectory, "avatars");
        Directory.CreateDirectory(destDir);
        var destPath = Path.Combine(destDir, $"{Username}{Path.GetExtension(dlg.FileName)}");
        File.Copy(dlg.FileName, destPath, overwrite: true);

        _profile.AvatarPath = destPath;
        LoadAvatar(destPath);
    }

    private void Save()
    {
        // Сохраняем в User (users.txt)
        var user = _authService.CurrentUser;
        if (user != null)
        {
            user.FirstName  = FirstName.Trim();
            user.LastName   = LastName.Trim();
            user.MiddleName = MiddleName.Trim();
            user.Email      = Email.Trim();
            user.Phone      = Phone.Trim();
            user.Passport   = Passport.Trim();

            var all = _authService.LoadAll();
            var idx = all.FindIndex(u => u.Username.Equals(user.Username, StringComparison.OrdinalIgnoreCase));
            if (idx >= 0) all[idx] = user;
            // Пересохраняем через рефлексию приватного метода — используем публичный путь
            // Вместо этого вызываем UpdateUser
            _authService.UpdateUser(user);

            OnPropertyChanged(nameof(DisplayName));
        }

        // Сохраняем в профиль (время работы, аватар)
        _profile.FullName = $"{LastName} {FirstName}".Trim();
        _profile.Email    = Email;
        _profile.Phone    = Phone;
        _profileService.Update(_profile);

        SaveMessage = "✓ Сохранено";
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        timer.Tick += (_, _) => { SaveMessage = string.Empty; timer.Stop(); };
        timer.Start();
    }

    public void Dispose() => _workTimer.Stop();
}
