class EnvConfig {
  static const String apiBaseUrl = 'http://localhost:5000/api';
  static const String azureBlobUrl = 'https://globalassassination.blob.core.windows.net';
  static const String auth0Domain = 'globalassassination.auth0.com';
  static const String auth0ClientId = 'your-auth0-client-id';
  
  // Development/Production flags
  static const bool isDevelopment = true;
  static const bool enableLogging = true;
  
  // API timeouts
  static const int connectionTimeout = 30000; // 30 seconds
  static const int receiveTimeout = 30000; // 30 seconds
  
  // Game configuration
  static const double captureRadiusMeters = 50.0;
  static const int gameSessionDurationHours = 24;
}
