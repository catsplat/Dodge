# Project Structure Overview

## 📁 Directory Organization

### Root Level
```
Dodge/
├── README.md                    # Main project documentation
├── LICENSE                      # Project license (CC0-1.0)
├── PROJECT_STRUCTURE.md         # This file - project organization guide
├── Assets/                      # Unity game assets
├── docs/                        # Project documentation
├── build-scripts/               # Build and deployment scripts
└── Packages/                    # Unity package dependencies
```

### Assets Directory
```
Assets/
├── Scripts/                     # All C# scripts organized by function
│   ├── Player/                  # Player-related functionality
│   ├── Game/                    # Core game mechanics
│   ├── UI/                      # User interface scripts
│   └── Managers/                # Game management systems
├── Scenes/                      # Unity scene files
├── Prefabs/                     # Reusable game objects
├── Materials/                   # Game materials and textures
├── Physics/                     # Physics materials
├── Animation/                   # Animation assets
├── Fonts/                       # Font assets
├── TextMesh Pro/                # Advanced text rendering
└── Settings/                    # Unity project settings
```

### Documentation Directory
```
docs/
├── CONTRIBUTING.md              # How to contribute to the project
├── CHANGELOG.md                 # Version history and updates
└── GITHUB_SEO_GUIDE.md          # SEO optimization guide
```

### Build Scripts Directory
```
build-scripts/
├── build-and-upload.ps1         # PowerShell build and upload script
├── build-for-itch.bat           # Batch file for itch.io builds
├── butler-upload-guide.md       # Butler upload instructions
└── itch-io-build-instructions.md # Itch.io setup guide
```

## 🎯 Organization Benefits

### Script Organization
- **Player/**: All player-related scripts in one place
- **Game/**: Core game mechanics and systems
- **UI/**: User interface and menu scripts
- **Managers/**: Game state and level management

### Asset Organization
- **Materials/**: All materials and textures together
- **Physics/**: Physics materials and settings
- **Animation/**: Animation files and controllers
- **Fonts/**: Font assets organized separately

### Documentation Organization
- **docs/**: All project documentation in one place
- **build-scripts/**: All build and deployment files together
- **Root level**: Only essential files (README, LICENSE)

## 🔧 Script Categories

### Player Scripts
- **PlayerMovement.cs**: Handles player physics and input
- **PlayerCollision.cs**: Manages collision detection and response

### Game Scripts
- **FollowPlayer.cs**: Camera follow system

### UI Scripts
- **Score.cs**: Scoring system and display
- **menu.cs**: Main menu functionality
- **credits.cs**: Credits screen management

### Manager Scripts
- **GameManager.cs**: Overall game state management
- **LevelComplete.cs**: Level progression system
- **EndTrigger.cs**: Level completion detection

## 📋 File Naming Conventions

### Scripts
- PascalCase for class names (e.g., `PlayerMovement.cs`)
- Descriptive names that indicate purpose
- Grouped by functionality in subdirectories

### Assets
- Clear, descriptive names
- Organized by type in appropriate folders
- Consistent naming patterns

### Documentation
- UPPERCASE.md for important files
- Descriptive names for guides and instructions
- Organized by purpose in subdirectories

## 🚀 Benefits of This Structure

1. **Easy Navigation**: Clear folder hierarchy makes finding files simple
2. **Logical Grouping**: Related files are grouped together
3. **Scalability**: Easy to add new files in appropriate locations
4. **Maintainability**: Clear organization makes maintenance easier
5. **Team Collaboration**: Other developers can quickly understand the structure
6. **Professional Appearance**: Clean, organized structure looks professional

## 📝 Notes

- All Unity-specific files remain in their original locations
- Script organization doesn't affect Unity's functionality
- Documentation is separated from game assets
- Build scripts are organized separately for easy access
- The structure follows Unity and C# best practices

---

*This structure makes the project more professional, easier to navigate, and better organized for development and collaboration.*