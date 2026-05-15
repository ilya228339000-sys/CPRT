using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoPartsApp.Models;

[Table("stock")]
public class StockItem
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("part_id")]
    public int PartId { get; set; }

    [ForeignKey(nameof(PartId))]
    public Part Part { get; set; } = null!;

    [Range(0, int.MaxValue, ErrorMessage = "Количество на складе не может быть отрицательным")]
    [Column("quantity")]
    public int Quantity { get; set; }

    [MaxLength(200, ErrorMessage = "Местоположение не может быть длиннее 200 символов")]
    [Column("location")]
    public string? Location { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }
}
