using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlasticBagsFactory.Models;

public class Order
{
    public int Id { get; set; }

    [Required, MaxLength(40)]
    public string OrderNumber { get; set; } = string.Empty;

    [Required]
    public string CustomerId { get; set; } = string.Empty;
    public ApplicationUser? Customer { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    [Required, MaxLength(40)]
    public string Status { get; set; } = "Pending"; // Pending, InProduction, Completed, CancellationRequested, Cancelled

    [Required, MaxLength(40)]
    public string PaymentMethod { get; set; } = "CashOnDelivery"; // CashOnDelivery, Card, MobileWallet

    [Required, MaxLength(40)]
    public string PaymentStatus { get; set; } = "Pending"; // Pending, Paid, Refunded

    [Required, MaxLength(250)]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Subtotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ShippingFee { get; set; } = 75m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Discount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    [Required, MaxLength(40)]
    public string Size { get; set; } = "Medium";

    [Required, MaxLength(40)]
    public string Color { get; set; } = "Transparent";

    [Column(TypeName = "decimal(10,2)")]
    public decimal WeightKg { get; set; } = 1.0m;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal LineTotal { get; set; }
}
