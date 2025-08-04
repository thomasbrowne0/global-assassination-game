using GlobalAssassination.Core.Models;

namespace GlobalAssassination.Core.Interfaces;

public interface ICaptureService
{
    Task<Capture> SubmitCaptureAsync(string targetId, string hunterId, string imageUrl, double latitude, double longitude);
    Task<Capture?> GetCaptureByIdAsync(string captureId);
    Task<bool> VerifyCaptureAsync(string captureId, bool isValid, string? notes = null, string? verifiedById = null);
    Task<IEnumerable<Capture>> GetCapturesByUserAsync(string userId);
    Task<IEnumerable<Capture>> GetCapturesByGameSessionAsync(string gameSessionId);
    Task<IEnumerable<Capture>> GetPendingCapturesAsync();
    Task<double> CalculateDistanceAsync(double lat1, double lon1, double lat2, double lon2);
    Task<bool> IsWithinCaptureRadiusAsync(double hunterLat, double hunterLon, double preyLat, double preyLon, double radiusMeters);
}
