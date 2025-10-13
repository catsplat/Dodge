# Contributing to Dodge - 3D Endless Runner Game

Thank you for your interest in contributing to the Dodge game project! This document provides guidelines and information for contributors.

## 🤝 How to Contribute

### 🐛 Reporting Bugs

If you find a bug, please create an issue with the following information:
- **Bug Description**: Clear description of the issue
- **Steps to Reproduce**: Step-by-step instructions
- **Expected Behavior**: What should happen
- **Actual Behavior**: What actually happens
- **Screenshots**: If applicable
- **Unity Version**: Version of Unity you're using
- **Platform**: Operating system and hardware

### ✨ Suggesting Features

We welcome feature suggestions! Please create an issue with:
- **Feature Description**: Clear description of the proposed feature
- **Use Case**: Why this feature would be useful
- **Implementation Ideas**: Any thoughts on how to implement it
- **Priority**: How important this feature is to you

### 🔧 Code Contributions

#### Prerequisites
- Unity 2022.3 LTS or later
- Basic knowledge of C# and Unity
- Git installed on your system

#### Getting Started

1. **Fork the Repository**
   ```bash
   git clone https://github.com/your-username/Dodge.git
   cd Dodge
   ```

2. **Create a Feature Branch**
   ```bash
   git checkout -b feature/your-feature-name
   ```

3. **Make Your Changes**
   - Follow the existing code style
   - Add comments for complex logic
   - Test your changes thoroughly

4. **Commit Your Changes**
   ```bash
   git add .
   git commit -m "Add: Brief description of your changes"
   ```

5. **Push and Create Pull Request**
   ```bash
   git push origin feature/your-feature-name
   ```

## 📋 Coding Standards

### C# Code Style
- Use PascalCase for public methods and properties
- Use camelCase for private fields and local variables
- Add XML documentation for public methods
- Use meaningful variable and method names
- Place scripts in appropriate subdirectories:
  - `Assets/Scripts/Player/` - Player-related scripts
  - `Assets/Scripts/Game/` - Core game mechanics
  - `Assets/Scripts/UI/` - User interface scripts
  - `Assets/Scripts/Managers/` - Game management scripts

### Unity Best Practices
- Use `[SerializeField]` for inspector-exposed fields
- Implement proper null checks
- Use Unity's built-in events when possible
- Follow Unity's naming conventions

### Example Code Structure
```csharp
/// <summary>
/// Handles player movement and input
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float forwardForce = 2000f;
    [SerializeField] private float sideForce = 500f;
    
    private Rigidbody playerRigidbody;
    
    private void Start()
    {
        playerRigidbody = GetComponent<Rigidbody>();
    }
    
    private void Update()
    {
        HandleInput();
    }
    
    private void HandleInput()
    {
        // Input handling logic
    }
}
```

## 🎯 Areas for Contribution

### 🐛 Bug Fixes
- Collision detection issues
- Performance optimizations
- UI/UX improvements
- Platform compatibility

### ✨ New Features
- Sound effects and music
- Particle effects
- Power-ups and collectibles
- Mobile touch controls
- High score persistence
- Achievement system

### 📚 Documentation
- Code comments and documentation
- Tutorial content
- Video guides
- Wiki improvements

### 🎨 Art and Assets
- 3D models and textures
- UI/UX improvements
- Animation enhancements
- Visual effects

## 🔍 Testing

Before submitting a pull request:
- [ ] Test your changes in Unity Editor
- [ ] Build and test on target platform
- [ ] Verify no console errors
- [ ] Test all game features still work
- [ ] Check performance impact

## 📝 Pull Request Guidelines

### PR Title Format
```
Type: Brief description
```
Examples:
- `Fix: Player collision detection issue`
- `Add: Sound effects for game events`
- `Update: README with new installation steps`

### PR Description Template
```markdown
## Description
Brief description of changes

## Type of Change
- [ ] Bug fix
- [ ] New feature
- [ ] Documentation update
- [ ] Code refactoring

## Testing
- [ ] Tested in Unity Editor
- [ ] Built and tested on platform
- [ ] No console errors

## Screenshots/Videos
Add screenshots or videos if applicable
```

## 🏷️ Issue Labels

We use the following labels for issues:
- `bug`: Something isn't working
- `enhancement`: New feature or request
- `documentation`: Improvements to documentation
- `good first issue`: Good for newcomers
- `help wanted`: Extra attention is needed
- `question`: Further information is requested

## 📞 Getting Help

- **GitHub Issues**: For bug reports and feature requests
- **GitHub Discussions**: For general questions and community chat
- **Unity Forums**: For Unity-specific questions

## 📄 License

By contributing to this project, you agree that your contributions will be licensed under the same license as the project (CC0-1.0).

## 🙏 Recognition

Contributors will be recognized in:
- CONTRIBUTORS.md file
- Game credits scene
- Release notes

Thank you for contributing to the Dodge game project! 🎮