using System.ComponentModel.DataAnnotations;

namespace GlobalAssassination.Core.Models;

public class User
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;
    
    [StringLength(50)]
    public string? FirstName { get; set; }
    
    [StringLength(50)]
    public string? LastName { get; set; }
    
    public string? ProfileImageUrl { get; set; }
    
    [StringLength(200)]
    public string? Bio { get; set; }
    
    public string PasswordHash { get; set; } = string.Empty;
    
    public int Points { get; set; } = 0;
    
    public int Rank { get; set; } = 0;
    
    public bool IsActive { get; set; } = true;
    
    public bool IsEmailVerified { get; set; } = false;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? LastActiveAt { get; set; }
    
    // Navigation properties
    public virtual ICollection<GameSession> GameSessions { get; set; } = new List<GameSession>();
    public virtual ICollection<Capture> Captures { get; set; } = new List<Capture>();
    public virtual ICollection<Target> AssignedTargets { get; set; } = new List<Target>();
    public virtual ICollection<Target> TargetedBy { get; set; } = new List<Target>();
    
    // Computed properties
    public string DisplayName => 
        !string.IsNullOrEmpty(FirstName) && !string.IsNullOrEmpty(LastName) 
            ? $"{FirstName} {LastName}" 
            : Username;
    
    public string Initials =>
        !string.IsNullOrEmpty(FirstName) && !string.IsNullOrEmpty(LastName)
            ? $"{FirstName[0]}{LastName[0]}".ToUpper()
            : Username.Length > 0 ? Username[0].ToString().ToUpper() : "U";
}
