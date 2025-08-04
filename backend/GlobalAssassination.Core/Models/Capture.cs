using GlobalAssassination.Core.Enums;

namespace GlobalAssassination.Core.Models;

public class Capture
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    
    public string TargetId { get; set; } = string.Empty;
    
    public string HunterId { get; set; } = string.Empty;
    
    public string PreyId { get; set; } = string.Empty;
    
    public string GameSessionId { get; set; } = string.Empty;
    
    public string ImageUrl { get; set; } = string.Empty;
    
    public double Latitude { get; set; }
    
    public double Longitude { get; set; }
    
    public double? DistanceFromTarget { get; set; }
    
    public CaptureStatus Status { get; set; } = CaptureStatus.Pending;
    
    public int PointsAwarded { get; set; } = 0;
    
    public string? VerificationNotes { get; set; }
    
    public DateTime CapturedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? VerifiedAt { get; set; }
    
    public string? VerifiedById { get; set; }
    
    // Navigation properties
    public virtual Target Target { get; set; } = null!;
    public virtual User Hunter { get; set; } = null!;
    public virtual User Prey { get; set; } = null!;
    public virtual GameSession GameSession { get; set; } = null!;
    public virtual User? VerifiedBy { get; set; }
}
