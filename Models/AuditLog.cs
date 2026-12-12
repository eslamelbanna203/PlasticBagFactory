using System.ComponentModel.DataAnnotations;

namespace PlasticBagsFactory.Models;

public class AuditLog
{
    public int Id { get; set; }
    public string? UserId { get; set; }
    [MaxLength(120)]
    public string UserName { get; set; } = "System";
    [Required, MaxLength(80)]
    public string Action { get; set; } = string.Empty;
    [Required, MaxLength(80)]
    public string EntityName { get; set; } = string.Empty;
    [MaxLength(80)]
    public string? EntityId { get; set; }
    [MaxLength(1000)]
    public string Details { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
