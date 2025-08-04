using System.ComponentModel.DataAnnotations;

namespace GlobalAssassination.API.DTOs;

public class TargetDto
{
    public string Id { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public double? Distance { get; set; }
    public DateTime AssignedAt { get; set; }
}

public class CaptureRequest
{
    [Required]
    public string TargetId { get; set; } = string.Empty;

    [Required]
    public IFormFile Photo { get; set; } = null!;

    [Required]
    [Range(-90, 90)]
    public double Latitude { get; set; }

    [Required]
    [Range(-180, 180)]
    public double Longitude { get; set; }
}

public class CaptureResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int PointsEarned { get; set; }
    public TargetDto? NextTarget { get; set; }
}

public class CaptureDto
{
    public string Id { get; set; } = string.Empty;
    public string TargetId { get; set; } = string.Empty;
    public string HunterUsername { get; set; } = string.Empty;
    public string PreyUsername { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? DistanceFromTarget { get; set; }
    public string Status { get; set; } = string.Empty;
    public int PointsAwarded { get; set; }
    public DateTime CapturedAt { get; set; }
    public DateTime? VerifiedAt { get; set; }
}

public class GameStatusDto
{
    public bool IsActive { get; set; }
    public bool HasTarget { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? GameStartTime { get; set; }
    public DateTime? GameEndTime { get; set; }
}
