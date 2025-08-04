import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../features/auth/screens/auth_screen.dart';
import '../features/splash_game/screens/hunt_screen.dart';
import '../features/profile/screens/profile_screen.dart';
import '../features/leaderboard/screens/leaderboard_screen.dart';
import '../features/auth/providers/auth_provider.dart';

// Routes
const String authRoute = '/auth';
const String huntRoute = '/hunt';
const String profileRoute = '/profile';
const String leaderboardRoute = '/leaderboard';
const String splashRoute = '/';

final appRouterProvider = Provider<GoRouter>((ref) {
  final authState = ref.watch(authStateProvider);
  
  return GoRouter(
    initialLocation: authState.when(
      data: (user) => user != null ? huntRoute : authRoute,
      loading: () => authRoute,
      error: (_, __) => authRoute,
    ),
    redirect: (context, state) {
      final isLoggedIn = authState.value != null;
      final isAuthRoute = state.uri.path == authRoute;
      
      // If user is not logged in and not on auth page, redirect to auth
      if (!isLoggedIn && !isAuthRoute) {
        return authRoute;
      }
      
      // If user is logged in and on auth page, redirect to hunt
      if (isLoggedIn && isAuthRoute) {
        return huntRoute;
      }
      
      return null; // No redirect needed
    },
    routes: [
      GoRoute(
        path: authRoute,
        name: 'auth',
        builder: (context, state) => const AuthScreen(),
      ),
      GoRoute(
        path: huntRoute,
        name: 'hunt',
        builder: (context, state) => const HuntScreen(),
      ),
      GoRoute(
        path: profileRoute,
        name: 'profile',
        builder: (context, state) => const ProfileScreen(),
      ),
      GoRoute(
        path: leaderboardRoute,
        name: 'leaderboard',
        builder: (context, state) => const LeaderboardScreen(),
      ),
    ],
    errorBuilder: (context, state) => Scaffold(
      body: Center(
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            const Icon(Icons.error, size: 64, color: Colors.red),
            const SizedBox(height: 16),
            Text(
              'Page not found: ${state.uri.path}',
              style: const TextStyle(fontSize: 18),
            ),
            const SizedBox(height: 16),
            ElevatedButton(
              onPressed: () => context.go(huntRoute),
              child: const Text('Go to Hunt'),
            ),
          ],
        ),
      ),
    ),
  );
});
