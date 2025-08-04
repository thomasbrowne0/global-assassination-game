import 'dart:io';
import 'package:dio/dio.dart';
import '../features/auth/models/auth_models.dart';
import '../features/auth/models/user_model.dart';
import '../features/splash_game/models/game_models.dart';

class ApiClient {
  final Dio _dio;
  final String baseUrl;

  ApiClient(this._dio, {required this.baseUrl}) {
    _dio.options.baseUrl = baseUrl;
  }

  // Auth endpoints
  Future<AuthResponse> login(LoginRequest request) async {
    final response = await _dio.post('/auth/login', data: request.toJson());
    return AuthResponse.fromJson(response.data);
  }

  Future<AuthResponse> register(RegisterRequest request) async {
    final response = await _dio.post('/auth/register', data: request.toJson());
    return AuthResponse.fromJson(response.data);
  }

  Future<AuthResponse> refreshToken(RefreshTokenRequest request) async {
    final response = await _dio.post('/auth/refresh', data: request.toJson());
    return AuthResponse.fromJson(response.data);
  }

  Future<void> logout() async {
    await _dio.post('/auth/logout');
  }

  // User endpoints
  Future<UserModel> getProfile() async {
    final response = await _dio.get('/users/profile');
    return UserModel.fromJson(response.data);
  }

  Future<UserModel> updateProfile(UpdateProfileRequest request) async {
    final response = await _dio.put('/users/profile', data: request.toJson());
    return UserModel.fromJson(response.data);
  }

  Future<void> uploadPhoto(File photo) async {
    final formData = FormData.fromMap({
      'photo': await MultipartFile.fromFile(photo.path),
    });
    await _dio.post('/users/upload-photo', data: formData);
  }

  // Game endpoints
  Future<TargetModel> getCurrentTarget() async {
    final response = await _dio.get('/game/target');
    return TargetModel.fromJson(response.data);
  }

  Future<CaptureResponse> submitCapture(
    File photo,
    double latitude,
    double longitude,
  ) async {
    final formData = FormData.fromMap({
      'photo': await MultipartFile.fromFile(photo.path),
      'latitude': latitude,
      'longitude': longitude,
    });
    final response = await _dio.post('/game/capture', data: formData);
    return CaptureResponse.fromJson(response.data);
  }

  Future<List<LeaderboardEntry>> getLeaderboard() async {
    final response = await _dio.get('/game/leaderboard');
    return (response.data as List)
        .map((item) => LeaderboardEntry.fromJson(item))
        .toList();
  }

  Future<GameStatus> getGameStatus() async {
    final response = await _dio.get('/game/status');
    return GameStatus.fromJson(response.data);
  }
}
