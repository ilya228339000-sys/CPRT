using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoPartsApp.Models;

[Table("parts")]
public class Part
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Артикул обязателен")]
    [MaxLength(100, ErrorMessage = "Артикул не может быть длиннее 100 символов")]
    [Column("article")]
    public string Article { get; set; } = string.Empty;

    [Required(ErrorMessage = "Название обязательно")]
    [MaxLength(200, ErrorMessage = "Название не может быть длиннее 200 символов")]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Описание не может быть длиннее 1000 символов")]
    [Column("description")]
    public string? Description { get; set; }

    [MaxLength(100, ErrorMessage = "Категория не может быть длиннее 100 символов")]
    [Column("category")]
    public string? Category { get; set; }

    [Range(0, 9999999999.99, ErrorMessage = "Цена должна быть неотрицательной")]
    [Column("unit_price")]
    public decimal UnitPrice { get; set; }

    [Column("supplier_id")]
    public int? SupplierId { get; set; }

    [ForeignKey(nameof(SupplierId))]
    public Supplier? Supplier { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    public StockItem? Stock { get; set; }
}
