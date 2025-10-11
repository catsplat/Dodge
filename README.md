# Dodge - 3D Unity Game

A simple 3D dodging game built with Unity, where players control a character that moves forward automatically and must dodge obstacles using A/D keys.

## 🎮 Game Features

- **Automatic Forward Movement**: Player moves forward continuously using physics forces
- **Side-to-Side Dodging**: Use A/D keys to dodge obstacles
- **Collision Detection**: Game ends when player hits an obstacle
- **Camera Follow**: Smooth camera that follows the player
- **Score System**: Displays player's Z position as score using TextMeshPro
- **Physics-Based Movement**: Realistic movement using Unity's Rigidbody system

## 🎯 How to Play

1. **Movement**: The player automatically moves forward
2. **Dodging**: Press `A` to move left, `D` to move right
3. **Objective**: Avoid obstacles for as long as possible
4. **Score**: Your score is based on how far you've traveled (Z position)

## 🛠️ Technical Details

### Scripts

- **PlayerMovement.cs**: Handles player movement with Rigidbody physics
- **PlayerCollision.cs**: Detects collisions with obstacles and stops movement
- **FollowPlayer.cs**: Camera system that follows the player with offset
- **Score.cs**: Displays current Z position as score using TextMeshPro

### Key Components

- **Rigidbody**: Physics-based movement system
- **Colliders**: Obstacle detection
- **TextMeshPro**: Modern UI text rendering
- **Camera**: Third-person follow camera

## 🚀 Getting Started

### Prerequisites

- Unity 2022.3 LTS or later
- Git (for version control)

### Installation

1. Clone the repository:
   ```bash
   git clone https://github.com/catsplat/Dodge.git
   ```

2. Open the project in Unity:
   - Launch Unity Hub
   - Click "Add" and select the cloned project folder
   - Open the project

3. Load the scene:
   - Navigate to `Assets/Scenes/`
   - Open `3D Game.unity`

4. Press Play to start the game!

## 🎨 Project Structure

```
Assets/
├── Scripts/
│   ├── PlayerMovement.cs      # Player movement logic
│   ├── PlayerCollision.cs     # Collision detection
│   ├── FollowPlayer.cs        # Camera follow system
│   └── Score.cs               # Score display system
├── Scenes/
│   └── 3D Game.unity         # Main game scene
├── Mats/                      # Materials
├── TextMesh Pro/             # TextMeshPro assets
└── Settings/                 # Unity render pipeline settings
```

## 🎮 Controls

| Key | Action |
|-----|--------|
| `A` | Move left |
| `D` | Move right |
| `Space` | (Future: Jump) |

## 🔧 Customization

### Adjusting Movement Speed

In `PlayerMovement.cs`, modify these values:
- `forwardForce`: Controls forward movement speed
- `sideForce`: Controls left/right movement speed

### Changing Camera Behavior

In `FollowPlayer.cs`, adjust:
- `offset`: Camera position relative to player
- Camera follow speed and smoothing

### Modifying Score Display

In `Score.cs`, you can:
- Change score calculation method
- Modify text formatting
- Add additional scoring mechanics

## 🐛 Known Issues

- Game doesn't restart automatically after collision
- No high score persistence
- Limited obstacle variety

## 🚧 Future Enhancements

- [ ] Game restart functionality
- [ ] High score system
- [ ] Multiple obstacle types
- [ ] Power-ups and collectibles
- [ ] Sound effects and music
- [ ] Particle effects
- [ ] Mobile touch controls
- [ ] Multiple difficulty levels

## 📝 License

This project is licensed under the CC0-1.0 License - see the [LICENSE](LICENSE) file for details.

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request. For major changes, please open an issue first to discuss what you would like to change.

## 📧 Contact

Project Link: [https://github.com/catsplat/Dodge](https://github.com/catsplat/Dodge)

## 🙏 Acknowledgments

- Unity Technologies for the game engine
- TextMeshPro for advanced text rendering
- The Unity community for tutorials and resources

---

**Enjoy playing Dodge!** 🎮
