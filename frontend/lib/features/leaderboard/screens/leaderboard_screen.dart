import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../shared/avatar_widget.dart';
import '../../../shared/app_constants.dart';

class LeaderboardScreen extends ConsumerStatefulWidget {
  const LeaderboardScreen({super.key});

  @override
  ConsumerState<LeaderboardScreen> createState() => _LeaderboardScreenState();
}

class _LeaderboardScreenState extends ConsumerState<LeaderboardScreen>
    with TickerProviderStateMixin {
  late TabController _tabController;

  @override
  void initState() {
    super.initState();
    _tabController = TabController(length: 3, vsync: this);
  }

  @override
  void dispose() {
    _tabController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Leaderboard'),
        bottom: TabBar(
          controller: _tabController,
          tabs: const [
            Tab(text: 'Global'),
            Tab(text: 'Weekly'),
            Tab(text: 'Friends'),
          ],
        ),
      ),
      body: TabBarView(
        controller: _tabController,
        children: [
          _buildLeaderboardTab('global'),
          _buildLeaderboardTab('weekly'),
          _buildLeaderboardTab('friends'),
        ],
      ),
    );
  }

  Widget _buildLeaderboardTab(String type) {
    return Column(
      children: [
        // Top 3 podium
        Container(
          height: 200,
          padding: const EdgeInsets.all(AppConstants.defaultPadding),
          decoration: BoxDecoration(
            gradient: LinearGradient(
              begin: Alignment.topCenter,
              end: Alignment.bottomCenter,
              colors: [
                Theme.of(context).primaryColor.withValues(alpha: 0.1),
                Colors.transparent,
              ],
            ),
          ),
          child: _buildPodium(),
        ),
        
        // Rest of the leaderboard
        Expanded(
          child: ListView.builder(
            padding: const EdgeInsets.symmetric(
              horizontal: AppConstants.defaultPadding,
            ),
            itemCount: 20, // Placeholder count
            itemBuilder: (context, index) {
              final rank = index + 4; // Start from 4th place
              return _buildLeaderboardItem(
                rank: rank,
                username: 'Player$rank',
                points: 1000 - (rank * 25),
                avatarUrl: null,
                isCurrentUser: rank == 7, // Example current user position
              );
            },
          ),
        ),
      ],
    );
  }

  Widget _buildPodium() {
    return Row(
      mainAxisAlignment: MainAxisAlignment.spaceEvenly,
      crossAxisAlignment: CrossAxisAlignment.end,
      children: [
        // 2nd place
        _buildPodiumPosition(
          rank: 2,
          username: 'Player2',
          points: 950,
          height: 80,
          color: Colors.grey[400]!,
        ),
        // 1st place
        _buildPodiumPosition(
          rank: 1,
          username: 'Player1',
          points: 1000,
          height: 120,
          color: Colors.amber,
        ),
        // 3rd place
        _buildPodiumPosition(
          rank: 3,
          username: 'Player3',
          points: 900,
          height: 60,
          color: Colors.brown[300]!,
        ),
      ],
    );
  }

  Widget _buildPodiumPosition({
    required int rank,
    required String username,
    required int points,
    required double height,
    required Color color,
  }) {
    return Column(
      mainAxisAlignment: MainAxisAlignment.end,
      children: [
        // Crown for 1st place
        if (rank == 1) ...[
          const Icon(
            Icons.emoji_events,
            color: Colors.amber,
            size: 24,
          ),
          const SizedBox(height: 4),
        ],
        
        // Avatar
        AvatarWidget(
          initials: username.substring(0, 2).toUpperCase(),
          size: 50,
          showBorder: true,
          borderColor: color,
        ),
        
        const SizedBox(height: 8),
        
        // Username
        Text(
          username,
          style: const TextStyle(
            fontSize: 12,
            fontWeight: FontWeight.bold,
          ),
          textAlign: TextAlign.center,
        ),
        
        // Points
        Text(
          '$points pts',
          style: TextStyle(
            fontSize: 10,
            color: Colors.grey[600],
          ),
        ),
        
        const SizedBox(height: 8),
        
        // Podium base
        Container(
          width: 80,
          height: height,
          decoration: BoxDecoration(
            color: color,
            borderRadius: const BorderRadius.vertical(
              top: Radius.circular(8),
            ),
          ),
          child: Center(
            child: Text(
              '$rank',
              style: const TextStyle(
                fontSize: 20,
                fontWeight: FontWeight.bold,
                color: Colors.white,
              ),
            ),
          ),
        ),
      ],
    );
  }

  Widget _buildLeaderboardItem({
    required int rank,
    required String username,
    required int points,
    String? avatarUrl,
    bool isCurrentUser = false,
  }) {
    return Container(
      margin: const EdgeInsets.only(bottom: 8),
      decoration: BoxDecoration(
        color: isCurrentUser 
            ? Theme.of(context).primaryColor.withValues(alpha: 0.1)
            : null,
        borderRadius: BorderRadius.circular(12),
        border: isCurrentUser 
            ? Border.all(
                color: Theme.of(context).primaryColor,
                width: 2,
              )
            : null,
      ),
      child: ListTile(
        leading: Row(
          mainAxisSize: MainAxisSize.min,
          children: [
            // Rank
            SizedBox(
              width: 30,
              child: Text(
                '$rank',
                style: TextStyle(
                  fontSize: 16,
                  fontWeight: FontWeight.bold,
                  color: isCurrentUser 
                      ? Theme.of(context).primaryColor
                      : Colors.grey[600],
                ),
                textAlign: TextAlign.center,
              ),
            ),
            
            const SizedBox(width: 8),
            
            // Avatar
            AvatarWidget(
              imageUrl: avatarUrl,
              initials: username.substring(0, 2).toUpperCase(),
              size: 40,
            ),
          ],
        ),
        title: Text(
          username,
          style: TextStyle(
            fontWeight: isCurrentUser ? FontWeight.bold : FontWeight.w500,
            color: isCurrentUser ? Theme.of(context).primaryColor : null,
          ),
        ),
        subtitle: Text(
          'Level ${(points / 100).floor() + 1}',
          style: TextStyle(
            color: Colors.grey[600],
          ),
        ),
        trailing: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          crossAxisAlignment: CrossAxisAlignment.end,
          children: [
            Text(
              '$points',
              style: TextStyle(
                fontSize: 16,
                fontWeight: FontWeight.bold,
                color: isCurrentUser 
                    ? Theme.of(context).primaryColor
                    : Colors.green,
              ),
            ),
            Text(
              'points',
              style: TextStyle(
                fontSize: 12,
                color: Colors.grey[600],
              ),
            ),
          ],
        ),
      ),
    );
  }
}
