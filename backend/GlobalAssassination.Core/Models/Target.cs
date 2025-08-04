using GlobalAssassination.Core.Enums;

namespace GlobalAssassination.Core.Models;

public class Target
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    
    public string HunterId { get; set; } = string.Empty;
    
    public string PreyId { get; set; } = string.Empty;
    
    public string GameSessionId { get; set; } = string.Empty;
    
    public TargetStatus Status { get; set; } = TargetStatus.Active;
    
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? CapturedAt { get; set; }
    
    public double? LastKnownLatitude { get; set; }
    
    public double? LastKnownLongitude { get; set; }
    
    public DateTime? LastLocationUpdate { get; set; }
    
    // Navigation properties
    public virtual User Hunter { get; set; } = null!;
    public virtual User Prey { get; set; } = null!;
    public virtual GameSession GameSession { get; set; } = null!;
    public virtual ICollection<Capture> CaptureAttempts { get; set; } = new List<Capture>();
}
