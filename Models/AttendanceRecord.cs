using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlasticBagsFactory.Models;

public class AttendanceRecord
{
    public int Id { get; set; }

    [Required]
    public string WorkerId { get; set; } = string.Empty;
    public ApplicationUser? Worker { get; set; }

    public DateTime Date { get; set; } = DateTime.Today;
    public TimeSpan? CheckInTime { get; set; }
    public TimeSpan? CheckOutTime { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal HoursWorked { get; set; }

    [Required, MaxLength(30)]
    public string Status { get; set; } = "Present"; // Present, Absent, Late

    [Required, MaxLength(30)]
    public string Source { get; set; } = "Fingerprint"; // Fingerprint, Manual

    public string? RecordedById { get; set; }
}

public class SalaryRecord
{
    public int Id { get; set; }

    [Required]
    public string WorkerId { get; set; } = string.Empty;
    public ApplicationUser? Worker { get; set; }

    public int Month { get; set; }
    public int Year { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalHours { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal BaseRate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal CalculatedSalary { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Bonus { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Deductions { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal NetSalary { get; set; }

    public bool IsPaid { get; set; }
    public string? CalculatedById { get; set; }
    public DateTime CalculatedDate { get; set; } = DateTime.UtcNow;
}
