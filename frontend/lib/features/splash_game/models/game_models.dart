// Game models
class TargetModel {
  final String id;
  final String username;
  final String? profileImageUrl;
  final double? latitude;
  final double? longitude;
  final double? distance;
  final DateTime assignedAt;

  const TargetModel({
    required this.id,
    required this.username,
    this.profileImageUrl,
    this.latitude,
    this.longitude,
    this.distance,
    required this.assignedAt,
  });

  factory TargetModel.fromJson(Map<String, dynamic> json) {
    return TargetModel(
      id: json['id'] as String,
      username: json['username'] as String,
      profileImageUrl: json['profileImageUrl'] as String?,
      latitude: json['latitude'] as double?,
      longitude: json['longitude'] as double?,
      distance: json['distance'] as double?,
      assignedAt: DateTime.parse(json['assignedAt'] as String),
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'username': username,
      'profileImageUrl': profileImageUrl,
      'latitude': latitude,
      'longitude': longitude,
      'distance': distance,
      'assignedAt': assignedAt.toIso8601String(),
    };
  }
}

class CaptureResponse {
  final bool success;
  final String message;
  final int pointsEarned;
  final TargetModel? nextTarget;

  const CaptureResponse({
    required this.success,
    required this.message,
    this.pointsEarned = 0,
    this.nextTarget,
  });

  factory CaptureResponse.fromJson(Map<String, dynamic> json) {
    return CaptureResponse(
      success: json['success'] as bool,
      message: json['message'] as String,
      pointsEarned: json['pointsEarned'] as int? ?? 0,
      nextTarget: json['nextTarget'] != null
          ? TargetModel.fromJson(json['nextTarget'] as Map<String, dynamic>)
          : null,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'success': success,
      'message': message,
      'pointsEarned': pointsEarned,
      'nextTarget': nextTarget?.toJson(),
    };
  }
}

class LeaderboardEntry {
  final String id;
  final String username;
  final String? profileImageUrl;
  final int points;
  final int rank;
  final bool isCurrentUser;

  const LeaderboardEntry({
    required this.id,
    required this.username,
    this.profileImageUrl,
    required this.points,
    required this.rank,
    this.isCurrentUser = false,
  });

  factory LeaderboardEntry.fromJson(Map<String, dynamic> json) {
    return LeaderboardEntry(
      id: json['id'] as String,
      username: json['username'] as String,
      profileImageUrl: json['profileImageUrl'] as String?,
      points: json['points'] as int,
      rank: json['rank'] as int,
      isCurrentUser: json['isCurrentUser'] as bool? ?? false,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'username': username,
      'profileImageUrl': profileImageUrl,
      'points': points,
      'rank': rank,
      'isCurrentUser': isCurrentUser,
    };
  }
}

class GameStatus {
  final bool isActive;
  final bool hasTarget;
  final String status;
  final DateTime? gameStartTime;
  final DateTime? gameEndTime;

  const GameStatus({
    required this.isActive,
    required this.hasTarget,
    required this.status,
    this.gameStartTime,
    this.gameEndTime,
  });

  factory GameStatus.fromJson(Map<String, dynamic> json) {
    return GameStatus(
      isActive: json['isActive'] as bool,
      hasTarget: json['hasTarget'] as bool,
      status: json['status'] as String,
      gameStartTime: json['gameStartTime'] != null
          ? DateTime.parse(json['gameStartTime'] as String)
          : null,
      gameEndTime: json['gameEndTime'] != null
          ? DateTime.parse(json['gameEndTime'] as String)
          : null,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'isActive': isActive,
      'hasTarget': hasTarget,
      'status': status,
      'gameStartTime': gameStartTime?.toIso8601String(),
      'gameEndTime': gameEndTime?.toIso8601String(),
    };
  }
}
