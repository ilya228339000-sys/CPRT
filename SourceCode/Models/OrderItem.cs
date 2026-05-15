using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoPartsApp.Models;

[Table("order_items")]
public class OrderItem
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("order_id")]
    public int OrderId { get; set; }

    [ForeignKey(nameof(OrderId))]
    public Order Order { get; set; } = null!;

    [Column("part_id")]
    public int PartId { get; set; }

    [ForeignKey(nameof(PartId))]
    public Part Part { get; set; } = null!;

    [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть не менее 1")]
    [Column("quantity")]
    public int Quantity { get; set; }

    [Range(0, 9999999999.99, ErrorMessage = "Цена должна быть неотрицательной")]
    [Column("unit_price")]
    public decimal UnitPrice { get; set; }
}
