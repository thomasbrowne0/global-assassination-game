# Global Assassination - Mobile Game App

A real-world location-based assassination game where players hunt and are hunted by others using geolocation and photo verification.

## 🎯 Overview

Global Assassination is a mobile game that combines real-world movement with strategic gameplay. Players are assigned targets to "eliminate" by taking photos within a certain radius of their prey, while simultaneously avoiding being captured by their own hunters.

## 🏗️ Architecture

```
GlobalAssassinationApp/
├── frontend/            # Flutter mobile app
├── backend/             # ASP.NET Core Web API
├── docs/                # Documentation
├── infra/               # Docker, CI/CD, deployment configs
└── shared/              # Shared assets and configurations
```

## 🛠️ Tech Stack

### Frontend (Flutter)
- **Framework**: Flutter 3.24+
- **State Management**: Riverpod
- **Routing**: GoRouter
- **HTTP Client**: Dio + Retrofit
- **Storage**: Flutter Secure Storage
- **Images**: Image Picker, Cached Network Image
- **Location**: Geolocator

### Backend (ASP.NET Core)
- **Framework**: ASP.NET Core 8.0
- **Database**: PostgreSQL + PostGIS
- **ORM**: Entity Framework Core
- **Authentication**: JWT + Refresh Tokens
- **Storage**: Azure Blob Storage
- **Testing**: xUnit
- **Logging**: Serilog

### Infrastructure
- **Containerization**: Docker & Docker Compose
- **CI/CD**: GitHub Actions
- **Cloud**: Azure App Services / Azure Container Apps
- **Database**: PostgreSQL with PostGIS extension

## 🚀 Quick Start

### Prerequisites

- [Flutter SDK](https://flutter.dev/docs/get-started/install) (3.24+)
- [.NET SDK](https://dotnet.microsoft.com/download) (8.0+)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [DataGrip](https://www.jetbrains.com/datagrip/) or any PostgreSQL client (optional, for database inspection)

### 🏃‍♂️ Current Setup Status

**✅ READY TO USE - The application is fully set up and functional!**

### What's Already Running

1. **Database**: PostgreSQL with PostGIS running in Docker container
   - Container: `global_assassination_db`
   - Port: `5432`
   - Database: `GlobalAssassinationDB`

2. **Backend API**: ASP.NET Core Web API
   - Running on: `http://localhost:5000`
   - Swagger UI: `http://localhost:5000/swagger`
   - Endpoints: `/api/auth/register` and `/api/auth/login`

3. **Frontend**: Flutter mobile app
   - Running on Chrome web browser
   - Connected to backend API

### 🔍 How to Access and Test

#### 1. **Test the API**
Open your browser and go to:
```
http://localhost:5000/swagger
```

Try these endpoints:
- **Register**: `POST /api/auth/register`
- **Login**: `POST /api/auth/login`

#### 2. **Use the Flutter App**
The Flutter app is already running in your browser. You can:
- Register a new account
- Login with existing credentials
- Navigate through the game screens

#### 3. **Connect to Database with DataGrip**

**Database Connection Settings:**
```
Host: localhost
Port: 5433
Database: GlobalAssassinationDB
Username: postgres
Password: postgres123
```

**Step-by-step DataGrip Setup:**
1. Open DataGrip
2. Click "+" → "Data Source" → "PostgreSQL"
3. Fill in the connection details:
   - **Host**: `localhost`
   - **Port**: `5433`
   - **Database**: `GlobalAssassinationDB`
   - **User**: `postgres`
   - **Password**: `postgres123`
4. Click "Test Connection" to verify
5. Click "OK" to save

**Alternative Database Clients:**
- **pgAdmin**: Use the same connection settings
- **DBeaver**: Free alternative to DataGrip
- **Command Line**: `psql -h localhost -p 5433 -U postgres -d GlobalAssassinationDB`

#### 4. **Database Tables to Explore**
Once connected, you'll see these tables:
- `Users` - User accounts and profiles
- `GameSessions` - Game instances
- `Targets` - Hunter-prey assignments
- `Captures` - Photo submissions and verifications
- `GameSessionPlayers` - Many-to-many relationship table

### 🧪 Testing the Complete Flow

1. **Register a new user** via Swagger or Flutter app:
   ```json
   {
     "email": "test@example.com",
     "username": "testuser",
     "password": "password123",
     "firstName": "Test",
     "lastName": "User"
   }
   ```

2. **Check the database** in DataGrip:
   - Open the `Users` table
   - Verify your new user was created
   - Note the hashed password and creation timestamp

3. **Login** with the same credentials
4. **Verify JWT token** is returned in the response

### 🛠️ Manual Setup (if needed)

If something isn't working, here's how to start everything manually:

#### Start Database
```bash
docker run --name global_assassination_db \
  -e POSTGRES_DB=GlobalAssassinationDB \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=postgres123 \
  -p 5433:5432 -d postgis/postgis:14-3.2
```

#### Start Backend API
```bash
cd backend
dotnet restore
dotnet run --project GlobalAssassination.API
```

#### Start Frontend
```bash
cd frontend
flutter pub get
flutter run -d chrome
```

### 🔧 Troubleshooting

#### Database Connection Issues
- **Check if Docker is running**: `docker ps`
- **Restart database container**: `docker restart global_assassination_db`
- **View database logs**: `docker logs global_assassination_db`

#### Backend API Issues
- **Check if API is running**: Open `http://localhost:5000/swagger`
- **View API logs**: Check the terminal where you ran `dotnet run`
- **Rebuild**: `cd backend && dotnet clean && dotnet build`

#### Flutter App Issues
- **Clear Flutter cache**: `flutter clean && flutter pub get`
- **Check Flutter devices**: `flutter devices`
- **Run with verbose logging**: `flutter run -v`

#### Database Connection from DataGrip
- **Test connection fails**: Ensure Docker container is running
- **Authentication error**: Double-check username/password are `postgres/postgres123`
- **Connection timeout**: Try using `127.0.0.1` instead of `localhost`

### 📊 Current Database Schema

**Users Table:**
```sql
Id (string) - Primary key
Email (string) - Unique, required
Username (string) - Unique, required  
FirstName (string) - Optional
LastName (string) - Optional
PasswordHash (string) - BCrypt hashed
Points (int) - Game score
IsActive (bool) - Account status
CreatedAt (datetime) - Registration time
LastActiveAt (datetime) - Last login
```

**Useful Database Queries:**
```sql
-- View all users
SELECT * FROM "Users";

-- View recent registrations
SELECT "Username", "Email", "CreatedAt" 
FROM "Users" 
ORDER BY "CreatedAt" DESC;

-- Check password hashes (for debugging)
SELECT "Username", "PasswordHash" 
FROM "Users";
```

### Environment Variables

**✅ Already Configured** - The environment is set up and working with these values:

**Database Connection:**
```
Host: localhost
Port: 5433
Database: GlobalAssassinationDB
Username: postgres
Password: postgres123
```

**JWT Configuration:**
```
SecretKey: YourSuperSecretKeyThatIsAtLeast32CharactersLongForDevelopment
Issuer: GlobalAssassination
Audience: GlobalAssassinationApp
ExpirationMinutes: 60
```

**Current Configuration Files:**
- `backend/GlobalAssassination.API/appsettings.json` - API configuration
- `infra/.env` - Environment variables for Docker Compose

**Note**: For production, you'll want to:
- Change the JWT secret key
- Use strong database passwords
- Configure Azure Blob Storage for image uploads
- Set up email service for notifications

## 📱 Features

### Core Gameplay
- **Target Assignment**: Players are randomly assigned other players as targets
- **Photo Capture**: Eliminate targets by taking photos within capture radius (default 50m)
- **Real-time Location**: Track distance to targets using GPS
- **Points System**: Earn points for successful captures with bonus for quick eliminations
- **Leaderboard**: Global and weekly rankings

### Authentication & Security
- **Secure Registration**: Email verification and strong password requirements
- **JWT Authentication**: Secure API access with refresh token rotation
- **Profile Management**: Upload photos, update bio, manage account settings
- **Privacy Controls**: Location sharing preferences and anonymity options

### Game Management
- **Game Sessions**: Time-limited sessions with multiple players
- **Matchmaking**: Automatic target assignment and balancing
- **Verification System**: Photo verification to prevent cheating
- **Anti-cheating**: Distance validation and image analysis

## 🔧 Development

### Backend Development

The backend follows Clean Architecture principles:

- **GlobalAssassination.API**: Controllers, DTOs, middleware
- **GlobalAssassination.Core**: Business logic, models, interfaces
- **GlobalAssassination.Infrastructure**: Database, external services
- **GlobalAssassination.Tests**: Unit and integration tests

Key services:
- `IAuthService`: Authentication and user management
- `IGameService`: Game session and target management
- `ICaptureService`: Photo capture and verification
- `IBlobStorageService`: Image upload and storage

### Frontend Development

The Flutter app uses feature-based architecture:

- **features/auth**: Login, registration, profile management
- **features/splash_game**: Hunt screen, target display, capture functionality
- **features/profile**: User profile editing and settings
- **features/leaderboard**: Rankings and statistics
- **shared**: Common widgets, themes, constants
- **core**: API clients, providers, configuration

### Database Schema

Key entities:
- **Users**: Player profiles and authentication
- **GameSessions**: Time-limited game instances
- **Targets**: Hunter-prey assignments
- **Captures**: Photo submissions and verifications

### API Endpoints

#### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/register` - User registration
- `POST /api/auth/refresh` - Refresh access token
- `POST /api/auth/logout` - User logout

#### Game
- `GET /api/game/target` - Get current target
- `POST /api/game/capture` - Submit capture photo
- `GET /api/game/status` - Get game status
- `GET /api/game/leaderboard` - Get rankings

#### User
- `GET /api/users/profile` - Get user profile
- `PUT /api/users/profile` - Update profile
- `POST /api/users/upload-photo` - Upload profile photo

## 🧪 Testing

### Backend Tests
```bash
cd backend
dotnet test
```

### Frontend Tests
```bash
cd frontend
flutter test
```

### Integration Tests
```bash
# Start test environment
docker-compose -f infra/docker-compose.test.yml up -d

# Run integration tests
cd backend
dotnet test --filter Category=Integration
```

## 🚀 Deployment

### Local Development
```bash
cd infra
docker-compose up
```

### Production Deployment

1. **Build containers**
   ```bash
   docker-compose -f docker-compose.prod.yml build
   ```

2. **Deploy to Azure**
   ```bash
   # Configure Azure CLI
   az login
   
   # Deploy using GitHub Actions or manual deployment
   # See .github/workflows/ci-cd.yml for automated deployment
   ```

### Environment Configurations

- **Development**: Local database, file storage, debug logging
- **Staging**: Azure services, reduced logging, feature flags
- **Production**: Full Azure stack, minimal logging, monitoring

## 📊 Monitoring & Analytics

- **Application Insights**: Performance and error tracking
- **Serilog**: Structured logging with multiple sinks
- **Health Checks**: API endpoint monitoring
- **Custom Metrics**: Game statistics and user engagement

## 🔒 Security Considerations

- **Input Validation**: All API inputs validated and sanitized
- **Rate Limiting**: API rate limiting to prevent abuse
- **HTTPS Only**: All communications encrypted
- **Secure Storage**: Sensitive data encrypted at rest
- **GDPR Compliance**: User data privacy and deletion rights

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/amazing-feature`
3. Commit changes: `git commit -m 'Add amazing feature'`
4. Push to branch: `git push origin feature/amazing-feature`
5. Open a Pull Request

### Code Style

- **Backend**: Follow C# coding conventions and use EditorConfig
- **Frontend**: Follow Dart/Flutter style guide and use `flutter analyze`
- **Commit Messages**: Use conventional commits format

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🆘 Support

- **Documentation**: Check the `/docs` folder for detailed guides
- **Issues**: Report bugs and feature requests via GitHub Issues
- **Discussions**: Join community discussions in GitHub Discussions

## 🗺️ Roadmap

### Phase 1 (MVP)
- [x] User authentication and profiles
- [x] Basic game mechanics (target assignment, photo capture)
- [x] Leaderboard system
- [x] Mobile app with core features

### Phase 2 (Enhanced Features)
- [ ] Real-time notifications
- [ ] Team-based gameplay
- [ ] Advanced anti-cheating measures
- [ ] Social features (friends, messages)

### Phase 3 (Advanced Features)
- [ ] AI-powered photo verification
- [ ] Augmented reality features
- [ ] Tournament system
- [ ] Marketplace and rewards

---

**Built with ❤️ using Flutter and ASP.NET Core**
