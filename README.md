# Pickleball Apps Project

A comprehensive multi-platform application suite for managing pickleball tournaments, player statistics, and scheduling, built with a combination of .NET, WPF, and Angular technologies sharing a centralized SQLite database.

## Project Overview

This repository contains 5 integrated applications:

1. **Pickleball Tournament Manager** (WPF) - Desktop application for tournament organization, bracket management, and scheduling
2. **Player Statistics Dashboard** (WPF) - Windows desktop app for tracking player performance metrics and historical data
3. **Web API Service** (.NET Core) - RESTful backend service providing data access and business logic
4. **Admin Portal** (Angular) - Web-based management interface for system administration and configuration
5. **Mobile Companion** (Angular) - Responsive web app for live tournament tracking and player lookups

## Shared Architecture

All applications utilize a **centralized SQLite database** (`pickleball.db`) for data persistence, enabling:
- Real-time data synchronization across all platforms
- Simplified deployment and backup procedures
- Consistent data validation and integrity
- Easy development environment setup

## Technology Stack

- **Backend**: .NET 6+, Entity Framework Core
- **Desktop**: WPF (Windows Presentation Foundation)
- **Web**: Angular 15+, TypeScript, RxJS
- **Database**: SQLite3
- **API**: RESTful architecture, JSON

## Getting Started

### Prerequisites

- .NET 6 SDK or later
- Node.js 16+ and npm/yarn
- Git

### Installation

```bash
git clone https://github.com/devinsevy/AITraining.git
cd AITraining

# Install .NET dependencies
dotnet restore

# Install Angular dependencies
cd src/web
npm install
```

### Running the Applications

```bash
# Start WPF apps
dotnet run --project src/PickleballTournamentManager

# Start API service
dotnet run --project src/ApiService

# Start Angular admin portal
cd src/AdminPortal && npm start

# Start Angular mobile companion
cd src/MobileCompanion && npm start
```

## Project Structure

```
AITraining/
├── src/
│   ├── PickleballTournamentManager/      # WPF Tournament Manager
│   ├── PlayerStatisticsDashboard/        # WPF Statistics App
│   ├── ApiService/                       # .NET Core Web API
│   ├── AdminPortal/                      # Angular Admin Interface
│   └── MobileCompanion/                  # Angular Mobile App
├── data/
│   └── pickleball.db                     # Shared SQLite Database
└── README.md                             # This file
```

## Database

The shared SQLite database (`data/pickleball.db`) contains:
- Player profiles and statistics
- Tournament information and brackets
- Match results and scoring
- User accounts and permissions
- System configuration

## Development

Pull requests are welcome! Please ensure:
- Code follows project style guidelines
- New features include appropriate tests
- Database changes are documented
- Documentation is updated accordingly

## License

[Add appropriate license information]

## Contact

For questions or suggestions, please open an issue or contact the project maintainer.
