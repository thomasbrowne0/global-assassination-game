using GlobalAssassination.Core.Models;

namespace GlobalAssassination.Core.Interfaces;

public interface IGameService
{
    Task<GameSession> CreateGameSessionAsync(string name, string description, DateTime startTime, DateTime endTime, int maxPlayers, string createdById);
    Task<GameSession?> GetActiveGameSessionAsync();
    Task<GameSession?> GetGameSessionByIdAsync(string gameSessionId);
    Task<bool> JoinGameSessionAsync(string gameSessionId, string userId);
    Task<bool> LeaveGameSessionAsync(string gameSessionId, string userId);
    Task<Target?> AssignTargetAsync(string gameSessionId, string hunterId);
    Task<Target?> GetUserTargetAsync(string gameSessionId, string userId);
    Task<bool> StartGameSessionAsync(string gameSessionId);
    Task<bool> EndGameSessionAsync(string gameSessionId);
    Task<IEnumerable<User>> GetGamePlayersAsync(string gameSessionId);
}
