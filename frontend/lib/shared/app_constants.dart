class AppConstants {
  // API endpoints
  static const String loginEndpoint = '/auth/login';
  static const String registerEndpoint = '/auth/register';
  static const String profileEndpoint = '/users/profile';
  
  // Storage keys
  static const String authTokenKey = 'auth_token';
  static const String refreshTokenKey = 'refresh_token';
  static const String userDataKey = 'user_data';
  
  // Game constants
  static const int maxCaptureAttempts = 3;
  static const int pointsPerCapture = 100;
  static const int bonusPointsQuickCapture = 50;
  static const double captureRadius = 50.0; // meters
  
  // UI constants
  static const double defaultPadding = 16.0;
  static const double smallPadding = 8.0;
  static const double largePadding = 24.0;
  static const double borderRadius = 12.0;
  
  // Animation durations
  static const int shortAnimationMs = 200;
  static const int mediumAnimationMs = 400;
  static const int longAnimationMs = 800;
  
  // Image sizes
  static const double avatarSize = 80.0;
  static const double thumbnailSize = 120.0;
  static const double captureImageSize = 300.0;
  
  // Validation
  static const int minPasswordLength = 6;
  static const int maxNameLength = 50;
  static const int maxBioLength = 200;
  
  // Error messages
  static const String networkError = 'Network connection failed';
  static const String unauthorizedError = 'Authentication failed';
  static const String serverError = 'Server error occurred';
  static const String validationError = 'Please check your input';
  
  // Success messages
  static const String loginSuccess = 'Welcome back!';
  static const String registerSuccess = 'Account created successfully!';
  static const String captureSuccess = 'Target captured!';
  static const String profileUpdateSuccess = 'Profile updated successfully!';
}
