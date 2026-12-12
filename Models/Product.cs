using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlasticBagsFactory.Models;

public class Product
{
    public int Id { get; set; }

    [Required, MaxLength(40)]
    public string SKU { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(40)]
    public string ProductType { get; set; } = "HDPE"; // HDPE, LDPE, Biodegradable, Trash Bags

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public int ReorderLevel { get; set; } = 30;

    [MaxLength(40)]
    public string DefaultSize { get; set; } = "Medium";

    [MaxLength(40)]
    public string DefaultColor { get; set; } = "Transparent";

    [Column(TypeName = "decimal(10,2)")]
    public decimal DefaultWeightKg { get; set; } = 1.0m;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [NotMapped]
    public string AvailabilityStatus =>
        StockQuantity <= 0 ? "Out of Stock" :
        StockQuantity <= ReorderLevel ? "Low Stock" : "In Stock";
}
