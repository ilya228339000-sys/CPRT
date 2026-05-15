using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoPartsApp.Models;

public enum UserRole { Employee, Customer, Admin }

[Table("users")]
public class User
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Имя пользователя обязательно")]
    [MaxLength(100)]
    [Column("username")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Хэш пароля обязателен")]
    [Column("password_hash")]
    public string PasswordHash { get; set; } = string.Empty;

    [Column("role")]
    public UserRole Role { get; set; } = UserRole.Customer;

    [Column("is_blacklisted")]
    public bool IsBlacklisted { get; set; } = false;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // ── Личные данные ────────────────────────────────────────────────────────

    [MaxLength(100)]
    [Column("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(100)]
    [Column("last_name")]
    public string LastName { get; set; } = string.Empty;

    /// <summary>Отчество (только для сотрудников)</summary>
    [MaxLength(100)]
    [Column("middle_name")]
    public string MiddleName { get; set; } = string.Empty;

    [MaxLength(20)]
    [Column("phone")]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(200)]
    [Column("email")]
    public string Email { get; set; } = string.Empty;

    /// <summary>Серия и номер паспорта</summary>
    [MaxLength(50)]
    [Column("passport")]
    public string Passport { get; set; } = string.Empty;

    /// <summary>Отображаемое имя: «Фамилия Имя» или username если поля пусты</summary>
    public string DisplayName =>
        string.IsNullOrWhiteSpace(FirstName) && string.IsNullOrWhiteSpace(LastName)
            ? Username
            : $"{LastName} {FirstName}".Trim();
}
