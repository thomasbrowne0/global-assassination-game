import 'package:dio/dio.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'api_client.dart';
import 'env_config.dart';

final dioProvider = Provider<Dio>((ref) {
  final dio = Dio();
  
  // Add interceptors
  dio.interceptors.add(
    InterceptorsWrapper(
      onRequest: (options, handler) async {
        // Add auth token to requests
        const storage = FlutterSecureStorage();
        final token = await storage.read(key: 'auth_token');
        if (token != null) {
          options.headers['Authorization'] = 'Bearer $token';
        }
        handler.next(options);
      },
      onError: (error, handler) async {
        // Handle 401 errors and refresh token
        if (error.response?.statusCode == 401) {
          const storage = FlutterSecureStorage();
          final refreshToken = await storage.read(key: 'refresh_token');
          
          if (refreshToken != null) {
            // Try to refresh token
            try {
              final refreshDio = Dio();
              final response = await refreshDio.post(
                '${EnvConfig.apiBaseUrl}/auth/refresh',
                data: {'refresh_token': refreshToken},
              );
              
              final newToken = response.data['access_token'];
              await storage.write(key: 'auth_token', value: newToken);
              
              // Retry the original request
              final options = error.requestOptions;
              options.headers['Authorization'] = 'Bearer $newToken';
              final retryResponse = await dio.fetch(options);
              handler.resolve(retryResponse);
            } catch (e) {
              // Refresh failed, redirect to login
              await storage.deleteAll();
              handler.next(error);
            }
          } else {
            handler.next(error);
          }
        } else {
          handler.next(error);
        }
      },
    ),
  );

  return dio;
});

final apiClientProvider = Provider<ApiClient>((ref) {
  final dio = ref.watch(dioProvider);
  return ApiClient(dio, baseUrl: EnvConfig.apiBaseUrl);
});
