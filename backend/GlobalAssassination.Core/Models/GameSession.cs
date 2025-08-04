using GlobalAssassination.Core.Enums;

namespace GlobalAssassination.Core.Models;

public class GameSession
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public GameStatus Status { get; set; } = GameStatus.Pending;
    
    public DateTime StartTime { get; set; }
    
    public DateTime EndTime { get; set; }
    
    public int MaxPlayers { get; set; } = 50;
    
    public int CurrentPlayers { get; set; } = 0;
    
    public double CaptureRadiusMeters { get; set; } = 50.0;
    
    public int PointsPerCapture { get; set; } = 100;
    
    public int BonusPointsQuickCapture { get; set; } = 50;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public string CreatedById { get; set; } = string.Empty;
    
    // Navigation properties
    public virtual User CreatedBy { get; set; } = null!;
    public virtual ICollection<User> Players { get; set; } = new List<User>();
    public virtual ICollection<Target> Targets { get; set; } = new List<Target>();
    public virtual ICollection<Capture> Captures { get; set; } = new List<Capture>();
}
