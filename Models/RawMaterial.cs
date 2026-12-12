using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlasticBagsFactory.Models;

public class RawMaterial
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string Unit { get; set; } = "kg";

    [Column(TypeName = "decimal(18,2)")]
    public decimal QuantityInStock { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal MinimumThreshold { get; set; } = 100m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

    [NotMapped]
    public bool IsLowStock => QuantityInStock <= MinimumThreshold;
}
