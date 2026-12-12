using System.ComponentModel.DataAnnotations;

namespace PlasticBagsFactory.Models;

public class ProductionTask
{
    public int Id { get; set; }

    public int? OrderId { get; set; }
    public Order? Order { get; set; }

    [Required]
    public string AssignedWorkerId { get; set; } = string.Empty;
    public ApplicationUser? AssignedWorker { get; set; }

    [Required]
    public string SupervisorId { get; set; } = string.Empty;
    public ApplicationUser? Supervisor { get; set; }

    [Required, MaxLength(80)]
    public string MachineName { get; set; } = "Extruder-01";

    public int TargetQuantity { get; set; }
    public int ProducedQuantity { get; set; }
    public int DamagedRolls { get; set; }

    [Required, MaxLength(40)]
    public string Status { get; set; } = "Pending"; // Pending, InProgress, Completed, Cancelled

    public DateTime AssignedDate { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedDate { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}
