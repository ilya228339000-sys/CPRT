using System.Text.RegularExpressions;

namespace AutoPartsApp.Services;

/// <summary>
/// Централизованная валидация полей приложения.
/// Все правила соответствуют таблице ограничений полей.
/// </summary>
public static class ValidationHelper
{
    // ── Регулярные выражения ─────────────────────────────────────────────────

    /// <summary>Email: содержит @ и домен с точкой</summary>
    private static readonly Regex EmailRegex =
        new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>Телефон: +XXXXXXXXXXX (+ и ровно 11 цифр)</summary>
    private static readonly Regex PhoneRegex =
        new(@"^\+\d{11}$", RegexOptions.Compiled);

    // ── Методы валидации ─────────────────────────────────────────────────────

    /// <summary>Проверяет email. Возвращает null если ОК, иначе сообщение об ошибке.</summary>
    public static string? ValidateEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return "Введите email.";
        if (!EmailRegex.IsMatch(email.Trim()))
            return "Введите корректный email.";
        return null;
    }

    /// <summary>Проверяет пароль (минимум 4 символа).</summary>
    public static string? ValidatePassword(string? password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 4)
            return "Введите пароль (минимум 4 символа).";
        return null;
    }

    /// <summary>Проверяет номер телефона: формат +XXXXXXXXXXX</summary>
    public static string? ValidatePhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return "Введите номер телефона.";
        if (!PhoneRegex.IsMatch(phone.Trim()))
            return "Формат: +XXXXXXXXXXX";
        return null;
    }

    /// <summary>Проверяет паспорт: не пустой, серия ≤ 4 символов + номер ≤ 6 символов.
    /// Ожидаемый формат: «XXXX XXXXXX» или «XXXXXXXXXX» (серия и номер слитно/через пробел).</summary>
    public static string? ValidatePassport(string? passport)
    {
        if (string.IsNullOrWhiteSpace(passport))
            return "Введите серию и номер паспорта.";

        var digits = new string(passport.Where(char.IsDigit).ToArray());
        if (digits.Length < 6 || digits.Length > 10)
            return "Паспорт: серия (4 цифры) и номер (6 цифр).";

        return null;
    }

    /// <summary>Проверяет цену: должна быть > 0.</summary>
    public static string? ValidatePrice(decimal price)
    {
        if (price <= 0)
            return "Цена должна быть больше 0.";
        return null;
    }

    /// <summary>Проверяет количество: должно быть > 0.</summary>
    public static string? ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
            return "Количество должно быть больше 0.";
        return null;
    }

    /// <summary>Проверяет количество на складе: должно быть ≥ 0.</summary>
    public static string? ValidateStockQuantity(int quantity)
    {
        if (quantity < 0)
            return "Количество не может быть отрицательным.";
        return null;
    }

    /// <summary>Проверяет статус заказа из допустимого списка.</summary>
    public static string? ValidateOrderStatus(string? status)
    {
        var valid = new[] { "new", "processing", "completed", "cancelled" };
        if (string.IsNullOrWhiteSpace(status) || !valid.Contains(status))
            return "Выберите допустимый статус заказа.";
        return null;
    }

    /// <summary>Проверяет обязательное строковое поле.</summary>
    public static string? ValidateRequired(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            return $"Поле «{fieldName}» обязательно для заполнения.";
        return null;
    }

    /// <summary>
    /// Собирает все ошибки в одну строку.
    /// Возвращает null если ошибок нет.
    /// </summary>
    public static string? Combine(params string?[] errors)
    {
        var messages = errors.Where(e => e != null).ToArray();
        return messages.Length == 0 ? null : string.Join("\n", messages);
    }
}
