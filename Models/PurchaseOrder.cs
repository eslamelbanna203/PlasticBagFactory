using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlasticBagsFactory.Models;

public class PurchaseOrder
{
    public int Id { get; set; }

    [Required, MaxLength(40)]
    public string PONumber { get; set; } = string.Empty;

    [Required]
    public string SupplierId { get; set; } = string.Empty;
    public ApplicationUser? Supplier { get; set; }

    public int RawMaterialId { get; set; }
    public RawMaterial? RawMaterial { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalCost { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public DateTime? ExpectedDeliveryDate { get; set; }

    [Required, MaxLength(40)]
    public string Status { get; set; } = "Sent"; // Sent, Confirmed, Delivered, ProblemReported

    [MaxLength(500)]
    public string? ProblemNote { get; set; }

    public string? CreatedById { get; set; }
}

public class SupplierPayment
{
    public int Id { get; set; }

    public int PurchaseOrderId { get; set; }
    public PurchaseOrder? PurchaseOrder { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

    [Required, MaxLength(40)]
    public string PaymentMethod { get; set; } = "Bank Transfer";

    [MaxLength(80)]
    public string? ReferenceNumber { get; set; }

    public string? PaidById { get; set; }
}
