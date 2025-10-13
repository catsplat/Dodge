# 🎮 Dodge - 3D Endless Runner Game | Unity 3D | Free Download

[![Unity](https://img.shields.io/badge/Unity-2022.3%20LTS-blue.svg)](https://unity3d.com/)
[![License: CC0-1.0](https://img.shields.io/badge/License-CC0--1.0-green.svg)](https://creativecommons.org/publicdomain/zero/1.0/)
[![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20Mac%20%7C%20Linux-lightgrey.svg)](https://github.com/catsplat/Dodge)
[![Game](https://img.shields.io/badge/Game-3D%20Endless%20Runner-red.svg)](https://github.com/catsplat/Dodge)

> **A professional 3D endless runner game built with Unity, featuring automatic forward movement, obstacle dodging mechanics, and a complete level progression system. Perfect for game developers, Unity learners, and endless runner enthusiasts!**

## 🚀 Quick Start

```bash
git clone https://github.com/catsplat/Dodge.git
cd Dodge
# Open in Unity 2022.3 LTS or later
```

## 📋 Table of Contents

- [🎮 Game Overview](#-game-overview)
- [✨ Key Features](#-key-features)
- [🎯 How to Play](#-how-to-play)
- [🛠️ Technical Architecture](#️-technical-architecture)
- [📁 Project Structure](#-project-structure)
- [🚀 Installation & Setup](#-installation--setup)
- [🎮 Controls](#-controls)
- [🔧 Configuration & Customization](#-configuration--customization)
- [🎨 Game Design](#-game-design)
- [🏆 Game Features](#-game-features)
- [📊 Performance](#-performance)
- [🚧 Future Enhancements](#-future-enhancements)
- [📝 License](#-license)
- [🤝 Contributing](#-contributing)
- [📧 Contact & Support](#-contact--support)
- [🙏 Acknowledgments](#-acknowledgments)

## 🎮 Game Overview

**Dodge** is an engaging 3D endless runner where players control a character that automatically moves forward through increasingly challenging levels. The objective is to navigate through obstacles using precise timing and quick reflexes to achieve the highest possible score.


## ✨ Key Features

### 🎮 Core Gameplay
- **🏃‍♂️ Automatic Forward Movement**: Smooth physics-based forward progression
- **⚡ Precise Side-to-Side Dodging**: Responsive A/D key controls for obstacle avoidance
- **📈 Progressive Difficulty**: Five challenging levels with increasing complexity
- **🏆 Real-time Scoring**: Distance-based scoring system with TextMeshPro UI
- **🎯 Endless Runner Mechanics**: Classic endless runner gameplay with modern implementation

### 🎨 Game Systems
- **🖥️ Complete Menu System**: Professional main menu with level selection
- **📊 Level Progression**: Five distinct levels (Level01-Level05)
- **🔄 Game Over & Restart**: Automatic game over detection with restart functionality
- **👥 Credits System**: Dedicated credits scene with proper attribution
- **🚪 Level Completion**: Smooth transitions between levels

### ⚙️ Technical Features
- **🔧 Physics-Based Movement**: Realistic movement using Unity's Rigidbody system
- **📹 Dynamic Camera Follow**: Smooth third-person camera with configurable offset
- **💥 Collision Detection**: Precise obstacle collision detection and response
- **🎨 Modern UI**: TextMeshPro integration for professional text rendering
- **🔄 Scene Management**: Efficient scene loading and transitions

## 🎯 How to Play

1. **🚀 Start the Game**: Launch from the main menu
2. **🏃‍♂️ Movement**: Character moves forward automatically
3. **⚡ Dodging**: Use `A` to move left, `D` to move right
4. **🎯 Objective**: Navigate through obstacles without collision
5. **🏆 Scoring**: Earn points based on distance traveled
6. **📈 Progression**: Complete levels to advance to higher difficulties


## 🛠️ Technical Architecture

### Core Scripts

#### Player Scripts (`Assets/Scripts/Player/`)
| Script | Purpose | Key Features |
|--------|---------|--------------|
| `PlayerMovement.cs` | Player physics and movement | Rigidbody forces, input handling |
| `PlayerCollision.cs` | Collision detection and response | Game over triggers, movement disabling |

#### Game Scripts (`Assets/Scripts/Game/`)
| Script | Purpose | Key Features |
|--------|---------|--------------|
| `FollowPlayer.cs` | Camera system | Smooth follow, configurable offset |

#### UI Scripts (`Assets/Scripts/UI/`)
| Script | Purpose | Key Features |
|--------|---------|--------------|
| `Score.cs` | Scoring system | Real-time distance calculation, UI updates |
| `menu.cs` | Menu system | Scene navigation, UI interactions |
| `credits.cs` | Credits management | Scene transitions, quit functionality |

#### Manager Scripts (`Assets/Scripts/Managers/`)
| Script | Purpose | Key Features |
|--------|---------|--------------|
| `GameManager.cs` | Game state management | Level transitions, game over handling |
| `LevelComplete.cs` | Level progression | Scene loading, completion detection |
| `EndTrigger.cs` | Level completion triggers | End zone detection |

### Project Structure

```
Dodge/
├── Assets/
│   ├── Scripts/               # Game logic and systems
│   │   ├── Player/           # Player-related scripts
│   │   │   ├── PlayerMovement.cs    # Player physics and controls
│   │   │   └── PlayerCollision.cs   # Collision detection
│   │   ├── Game/             # Core game mechanics
│   │   │   └── FollowPlayer.cs      # Camera follow system
│   │   ├── UI/               # User interface scripts
│   │   │   ├── Score.cs             # Scoring system
│   │   │   ├── menu.cs              # Menu system
│   │   │   └── credits.cs           # Credits management
│   │   └── Managers/         # Game management scripts
│   │       ├── GameManager.cs       # Game state management
│   │       ├── LevelComplete.cs     # Level progression
│   │       └── EndTrigger.cs        # Level completion triggers
│   ├── Scenes/               # Game scenes
│   │   ├── Menu.unity        # Main menu
│   │   ├── Level01-05.unity  # Game levels
│   │   └── Credits.unity     # Credits scene
│   ├── Prefabs/              # Reusable game objects
│   ├── Materials/            # Game materials and textures
│   ├── Physics/              # Physics materials
│   ├── Animation/            # Animation assets
│   ├── Fonts/                # Font assets
│   ├── TextMesh Pro/         # Advanced text rendering
│   └── Settings/             # Unity project settings
├── docs/                     # Documentation
│   ├── CONTRIBUTING.md       # Contribution guidelines
│   ├── CHANGELOG.md          # Version history
│   └── GITHUB_SEO_GUIDE.md   # SEO optimization guide
├── build-scripts/            # Build and deployment scripts
│   ├── build-and-upload.ps1  # PowerShell build script
│   ├── build-for-itch.bat    # Batch build script
│   ├── butler-upload-guide.md # Butler upload instructions
│   └── itch-io-build-instructions.md # Itch.io setup guide
├── README.md                 # Project overview
├── PROJECT_STRUCTURE.md      # Detailed project organization guide
└── LICENSE                   # Project license
```

> **📁 For detailed project organization, see [PROJECT_STRUCTURE.md](PROJECT_STRUCTURE.md)**

## 🚀 Installation & Setup

### Prerequisites

- **Unity 2022.3 LTS** or later
- **Git** for version control
- **Windows 10/11** (tested platform)

### Installation Steps

1. **Clone the Repository**
   ```bash
   git clone https://github.com/catsplat/Dodge.git
   cd Dodge
   ```

2. **Open in Unity**
   - Launch Unity Hub
   - Click "Add" and select the project folder
   - Open the project in Unity

3. **Configure Build Settings**
   - Go to `File > Build Settings`
   - Add all scenes to the build
   - Set `Menu.unity` as the first scene

4. **Run the Game**
   - Press Play in Unity Editor
   - Or build and run the executable

## 🎮 Controls

| Input | Action | Description |
|-------|--------|-------------|
| `A` | Move Left | Navigate left to avoid obstacles |
| `D` | Move Right | Navigate right to avoid obstacles |
| `Mouse` | Menu Navigation | Navigate through menu options |
| `Enter` | Confirm | Confirm menu selections |

## 🔧 Configuration & Customization

### Movement Parameters

In `PlayerMovement.cs`:
```csharp
public float forwardForce = 2000f;  // Forward movement speed
public float sideForce = 500f;      // Side movement speed
```

### Camera Settings

In `FollowPlayer.cs`:
```csharp
public Vector3 offset = new Vector3(0, 5, -10);  // Camera position
```

### Scoring System

In `Score.cs`:
```csharp
scoreText.text = player.position.z.ToString("0");  // Score calculation
```

## 🎨 Game Design

### Level Progression
- **Level 1**: Introduction with basic obstacles
- **Level 2**: Increased obstacle density
- **Level 3**: Complex obstacle patterns
- **Level 4**: High-speed challenges
- **Level 5**: Master level with maximum difficulty

### Visual Design
- Clean, modern 3D aesthetic
- Consistent color scheme
- Smooth animations and transitions
- Professional UI design

## 🏆 Game Features

### Completed Features
- ✅ Complete menu system
- ✅ Five progressive levels
- ✅ Physics-based movement
- ✅ Collision detection
- ✅ Scoring system
- ✅ Level completion system
- ✅ Credits scene
- ✅ Game over and restart functionality
- ✅ Smooth camera follow
- ✅ Professional UI with TextMeshPro

### Technical Achievements
- Efficient scene management
- Optimized physics calculations
- Responsive input handling
- Smooth camera transitions
- Professional code architecture

## 📊 Performance

- **Target FPS**: 60 FPS
- **Memory Usage**: Optimized for smooth gameplay
- **Physics**: Efficient Rigidbody calculations
- **Rendering**: Optimized for consistent performance

## 🐛 Known Issues

- None currently identified

## 🚧 Future Enhancements

### Potential Features
- [ ] High score persistence
- [ ] Sound effects and background music
- [ ] Particle effects for collisions
- [ ] Power-ups and collectibles
- [ ] Mobile touch controls
- [ ] Online leaderboards
- [ ] Achievement system
- [ ] Additional level themes

### Technical Improvements
- [ ] Performance optimization
- [ ] Advanced shader effects
- [ ] Procedural level generation
- [ ] Multiplayer support

## 📝 License

This project is licensed under the CC0-1.0 License - see the [LICENSE](LICENSE) file for details.

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request. For major changes, please open an issue first to discuss what you would like to change.

### Contribution Guidelines
1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📧 Contact & Support

- **Project Repository**: [https://github.com/catsplat/Dodge](https://github.com/catsplat/Dodge)
- **Issues**: Use GitHub Issues for bug reports and feature requests
- **Discussions**: Use GitHub Discussions for general questions

## 🙏 Acknowledgments

- **Unity Technologies** for the game engine
- **TextMeshPro** for advanced text rendering capabilities
- **Unity Community** for tutorials and resources
- **Open Source Community** for inspiration and best practices

## 📈 Project Status

**Status**: ✅ Complete and Production Ready

This game represents a complete, professional implementation of a 3D endless runner with all core features implemented and tested. The codebase is well-structured, documented, and ready for further development or deployment.

---

**Enjoy playing Dodge!** 🎮

*Built with Unity • Powered by Physics • Designed for Fun*