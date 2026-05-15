using AutoPartsApp.Models;

namespace AutoPartsApp.Services;

// Хранит пользователей в users.txt рядом с exe.
// Формат строки (9 колонок):
//   username|role|passwordHash|isBlacklisted|firstName|lastName|middleName|phone|email|passport
public class AuthService
{
    private static readonly string FilePath =
        System.IO.Path.Combine(AppContext.BaseDirectory, "users.txt");

    private const string AdminPassword = "12345";

    public User? CurrentUser { get; private set; }

    public bool IsAdmin => CurrentUser?.Role == UserRole.Admin;

    // ── Чтение / запись ──────────────────────────────────────────────────────

    public List<User> LoadAll()
    {
        if (!System.IO.File.Exists(FilePath)) return [];

        var users = new List<User>();
        int id = 1;
        foreach (var line in System.IO.File.ReadAllLines(FilePath))
        {
            var cols = line.Split('|');
            if (cols.Length < 3) continue;
            if (!Enum.TryParse<UserRole>(cols[1], out var role)) continue;
            bool blacklisted = cols.Length >= 4 && cols[3] == "1";
            users.Add(new User
            {
                Id           = id++,
                Username     = cols[0],
                Role         = role,
                PasswordHash = cols[2],
                IsBlacklisted = blacklisted,
                FirstName    = cols.Length > 4 ? cols[4] : string.Empty,
                LastName     = cols.Length > 5 ? cols[5] : string.Empty,
                MiddleName   = cols.Length > 6 ? cols[6] : string.Empty,
                Phone        = cols.Length > 7 ? cols[7] : string.Empty,
                Email        = cols.Length > 8 ? cols[8] : string.Empty,
                Passport     = cols.Length > 9 ? cols[9] : string.Empty,
            });
        }
        return users;
    }

    private void SaveAll(List<User> users)
    {
        System.IO.File.WriteAllLines(FilePath,
            users.Select(u =>
                $"{u.Username}|{u.Role}|{u.PasswordHash}|{(u.IsBlacklisted ? "1" : "0")}" +
                $"|{u.FirstName}|{u.LastName}|{u.MiddleName}|{u.Phone}|{u.Email}|{u.Passport}"));
    }

    // ── Аутентификация ───────────────────────────────────────────────────────

    public bool VerifyAdminPassword(string password) => password == AdminPassword;

    /// <summary>
    /// Регистрация клиента: имя, фамилия, телефон, email, паспорт, пароль.
    /// Username генерируется автоматически из email (часть до @).
    /// </summary>
    public async Task<(bool Success, string Error)> RegisterCustomerAsync(
        string firstName, string lastName, string phone,
        string email, string passport, string password)
    {
        var error = ValidationHelper.Combine(
            ValidationHelper.ValidateRequired(firstName, "Имя"),
            ValidationHelper.ValidateRequired(lastName,  "Фамилия"),
            ValidationHelper.ValidatePhone(phone),
            ValidationHelper.ValidateEmail(email),
            ValidationHelper.ValidatePassport(passport),
            ValidationHelper.ValidatePassword(password));

        if (error != null) return (false, error);

        var users = LoadAll();
        if (users.Any(u => u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase)))
            return (false, "Пользователь с таким email уже существует.");

        // Генерируем уникальный username из email
        var baseUsername = email.Split('@')[0];
        var username = baseUsername;
        int suffix = 1;
        while (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            username = $"{baseUsername}{suffix++}";

        var hash = await Task.Run(() => BCrypt.Net.BCrypt.HashPassword(password));
        var user = new User
        {
            Id           = users.Count + 1,
            Username     = username,
            PasswordHash = hash,
            Role         = UserRole.Customer,
            FirstName    = firstName.Trim(),
            LastName     = lastName.Trim(),
            Phone        = phone.Trim(),
            Email        = email.Trim(),
            Passport     = passport.Trim(),
            CreatedAt    = DateTime.UtcNow
        };

        users.Add(user);
        SaveAll(users);
        CurrentUser = user;
        return (true, string.Empty);
    }

    /// <summary>
    /// Регистрация сотрудника: ФИО, телефон, email, паспорт, пароль.
    /// Username генерируется из телефона.
    /// </summary>
    public async Task<(bool Success, string Error)> RegisterEmployeeAsync(
        string lastName, string firstName, string middleName,
        string phone, string email, string passport, string password)
    {
        var error = ValidationHelper.Combine(
            ValidationHelper.ValidateRequired(lastName,  "Фамилия"),
            ValidationHelper.ValidateRequired(firstName, "Имя"),
            ValidationHelper.ValidatePhone(phone),
            ValidationHelper.ValidateEmail(email),
            ValidationHelper.ValidatePassport(passport),
            ValidationHelper.ValidatePassword(password));

        if (error != null) return (false, error);

        var users = LoadAll();
        if (users.Any(u => u.Phone.Equals(phone.Trim(), StringComparison.OrdinalIgnoreCase)))
            return (false, "Сотрудник с таким номером телефона уже существует.");

        // Username = очищенный номер телефона
        var baseUsername = new string(phone.Where(char.IsDigit).ToArray());
        var username = baseUsername;
        int suffix = 1;
        while (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            username = $"{baseUsername}{suffix++}";

        var hash = await Task.Run(() => BCrypt.Net.BCrypt.HashPassword(password));
        var user = new User
        {
            Id           = users.Count + 1,
            Username     = username,
            PasswordHash = hash,
            Role         = UserRole.Employee,
            FirstName    = firstName.Trim(),
            LastName     = lastName.Trim(),
            MiddleName   = middleName.Trim(),
            Phone        = phone.Trim(),
            Email        = email.Trim(),
            Passport     = passport.Trim(),
            CreatedAt    = DateTime.UtcNow
        };

        users.Add(user);
        SaveAll(users);
        CurrentUser = user;
        return (true, string.Empty);
    }

    /// <summary>Старый метод — оставлен для совместимости с AdminView</summary>
    public async Task<(bool Success, string Error)> RegisterAsync(
        string username, string password, UserRole role)
    {
        if (string.IsNullOrWhiteSpace(username))
            return (false, "Имя пользователя не может быть пустым.");
        if (password.Length < 4)
            return (false, "Пароль должен содержать минимум 4 символа.");

        var users = LoadAll();
        if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            return (false, "Пользователь с таким именем уже существует.");

        var hash = await Task.Run(() => BCrypt.Net.BCrypt.HashPassword(password));
        var user = new User
        {
            Id           = users.Count + 1,
            Username     = username,
            PasswordHash = hash,
            Role         = role,
            CreatedAt    = DateTime.UtcNow
        };

        users.Add(user);
        SaveAll(users);
        CurrentUser = user;
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> LoginAsync(string login, string password)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            return (false, "Введите логин и пароль.");

        var users = LoadAll();

        // Ищем по username, email или телефону
        var user = users.FirstOrDefault(u =>
            u.Username.Equals(login, StringComparison.OrdinalIgnoreCase) ||
            (!string.IsNullOrEmpty(u.Email)  && u.Email.Equals(login,  StringComparison.OrdinalIgnoreCase)) ||
            (!string.IsNullOrEmpty(u.Phone)  && u.Phone.Equals(login,  StringComparison.OrdinalIgnoreCase)));

        if (user == null)
            return (false, "Неверный логин или пароль.");

        if (user.IsBlacklisted)
            return (false, "Ваш аккаунт заблокирован. Обратитесь к администратору.");

        var ok = await Task.Run(() => BCrypt.Net.BCrypt.Verify(password, user.PasswordHash));
        if (!ok)
            return (false, "Неверный логин или пароль.");

        CurrentUser = user;
        return (true, string.Empty);
    }

    public void LoginAsAdmin()
    {
        CurrentUser = new User
        {
            Id = 0,
            Username = "Администратор",
            Role = UserRole.Admin,
            PasswordHash = string.Empty
        };
    }

    public void Logout() => CurrentUser = null;

    // ── Управление пользователями (только Admin) ─────────────────────────────

    public async Task<(bool Success, string Error)> AddUserAsync(
        string username, string password, UserRole role)
    {
        if (string.IsNullOrWhiteSpace(username))
            return (false, "Имя пользователя не может быть пустым.");
        if (password.Length < 4)
            return (false, "Пароль должен содержать минимум 4 символа.");

        var users = LoadAll();
        if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            return (false, "Пользователь с таким именем уже существует.");

        var hash = await Task.Run(() => BCrypt.Net.BCrypt.HashPassword(password));
        users.Add(new User
        {
            Id = users.Count + 1,
            Username = username,
            PasswordHash = hash,
            Role = role
        });
        SaveAll(users);
        return (true, string.Empty);
    }

    public (bool Success, string Error) DeleteUser(string username)
    {
        var users = LoadAll();
        var user = users.FirstOrDefault(u =>
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        if (user == null) return (false, "Пользователь не найден.");
        users.Remove(user);
        SaveAll(users);
        return (true, string.Empty);
    }

    public (bool Success, string Error) SetBlacklisted(string username, bool blacklisted)
    {
        var users = LoadAll();
        var user = users.FirstOrDefault(u =>
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        if (user == null) return (false, "Пользователь не найден.");
        user.IsBlacklisted = blacklisted;
        SaveAll(users);
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> ChangeRoleAsync(string username, UserRole newRole)
    {
        var users = LoadAll();
        var user = users.FirstOrDefault(u =>
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        if (user == null) return (false, "Пользователь не найден.");
        user.Role = newRole;
        SaveAll(users);
        return await Task.FromResult((true, string.Empty));
    }

    /// <summary>Обновляет все данные пользователя (кроме пароля) в хранилище.</summary>
    public void UpdateUser(User updated)
    {
        var users = LoadAll();
        var idx = users.FindIndex(u =>
            u.Username.Equals(updated.Username, StringComparison.OrdinalIgnoreCase));
        if (idx < 0) return;

        // Сохраняем хэш пароля из существующей записи
        updated.PasswordHash = users[idx].PasswordHash;
        users[idx] = updated;
        SaveAll(users);

        // Обновляем CurrentUser если это тот же пользователь
        if (CurrentUser?.Username.Equals(updated.Username, StringComparison.OrdinalIgnoreCase) == true)
            CurrentUser = updated;
    }
}
