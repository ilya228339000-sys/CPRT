using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoPartsApp.Models;

[Table("orders")]
public class Order
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Номер заказа обязателен")]
    [MaxLength(50, ErrorMessage = "Номер заказа не может быть длиннее 50 символов")]
    [Column("order_number")]
    public string OrderNumber { get; set; } = string.Empty;

    [Column("supplier_id")]
    public int? SupplierId { get; set; }

    [ForeignKey(nameof(SupplierId))]
    public Supplier? Supplier { get; set; }

    [Required(ErrorMessage = "Статус обязателен")]
    [RegularExpression(@"^(new|processing|completed|cancelled)$",
        ErrorMessage = "Статус должен быть: new, processing, completed или cancelled")]
    [Column("status")]
    public string Status { get; set; } = "new";

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Range(0, 999999999999.99, ErrorMessage = "Сумма заказа должна быть неотрицательной")]
    [Column("total_amount")]
    public decimal TotalAmount { get; set; }

    public ICollection<OrderItem> Items { get; set; } = [];
}
