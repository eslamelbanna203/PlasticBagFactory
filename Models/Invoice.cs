using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlasticBagsFactory.Models;

public class Invoice
{
    public int Id { get; set; }

    [Required, MaxLength(40)]
    public string InvoiceNumber { get; set; } = string.Empty;

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public DateTime IssuedDate { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Required, MaxLength(40)]
    public string PaymentStatus { get; set; } = "Pending"; // Pending, Paid

    [Required, MaxLength(40)]
    public string PaymentMethod { get; set; } = "CashOnDelivery";

    public string? RecordedById { get; set; }
}
