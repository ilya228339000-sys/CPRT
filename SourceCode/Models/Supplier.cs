using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoPartsApp.Models;

[Table("suppliers")]
public class Supplier
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Название поставщика обязательно")]
    [MaxLength(200, ErrorMessage = "Название не может быть длиннее 200 символов")]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(20, ErrorMessage = "Телефон не может быть длиннее 20 символов")]
    [RegularExpression(@"^[\d\+\-\(\)\s]*$", ErrorMessage = "Телефон содержит недопустимые символы")]
    [Column("phone")]
    public string? Phone { get; set; }

    [MaxLength(254, ErrorMessage = "Email не может быть длиннее 254 символов")]
    [EmailAddress(ErrorMessage = "Некорректный формат email")]
    [Column("email")]
    public string? Email { get; set; }

    [MaxLength(500, ErrorMessage = "Адрес не может быть длиннее 500 символов")]
    [Column("address")]
    public string? Address { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    public ICollection<Part> Parts { get; set; } = [];
    public ICollection<Order> Orders { get; set; } = [];
}
