namespace GlobalAssassination.Core.Enums;

public enum GameStatus
{
    Pending = 0,
    Active = 1,
    Completed = 2,
    Cancelled = 3
}

public enum CaptureStatus
{
    Pending = 0,
    Verified = 1,
    Rejected = 2,
    Disputed = 3
}

public enum TargetStatus
{
    Active = 0,
    Captured = 1,
    Eliminated = 2,
    Protected = 3
}
