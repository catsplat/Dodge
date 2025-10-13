# Frequently Asked Questions (FAQ)

## 🎮 General Questions

### What is Dodge?
Dodge is a professional 3D endless runner game built with Unity. Players control a character that automatically moves forward through increasingly challenging levels, dodging obstacles to achieve the highest possible score.

### Is this game free?
Yes! Dodge is completely free and open source under the CC0-1.0 license. You can download, play, modify, and distribute it without any restrictions.

### What platforms does it support?
Dodge supports Windows, Mac, and Linux platforms. It's built with Unity 2022.3 LTS for maximum compatibility.

### How many levels are there?
The game features 5 progressive difficulty levels (Level01-Level05), each with increasing complexity and challenge.

## 🛠️ Technical Questions

### What Unity version do I need?
You need Unity 2022.3 LTS or later to open and modify the project. The game is built specifically for this version to ensure compatibility.

### How do I build the game?
1. Open the project in Unity 2022.3 LTS
2. Go to File > Build Settings
3. Select your target platform
4. Click Build
5. Choose your output folder

### Can I modify the game?
Absolutely! The game is open source, so you can modify any aspect of it. Check out our [Contributing Guide](CONTRIBUTING.md) for more information.

### What programming language is used?
The game is written in C# using Unity's scripting system. All game logic is implemented in C# scripts.

## 🎯 Gameplay Questions

### How do I play?
- The character moves forward automatically
- Use `A` to move left, `D` to move right
- Avoid obstacles to score points
- Complete levels to advance to higher difficulties

### What's the objective?
Navigate through obstacles without collision to achieve the highest possible score. Each level increases in difficulty.

### How is scoring calculated?
Scoring is based on the distance traveled. The further you go, the higher your score.

### Are there any power-ups?
Currently, there are no power-ups, but they're planned for future updates. Check our [Changelog](CHANGELOG.md) for upcoming features.

## 🔧 Development Questions

### Can I use this for learning Unity?
Yes! This project is perfect for learning Unity game development. It demonstrates many core concepts including:
- Physics-based movement
- Collision detection
- Scene management
- UI systems
- Input handling

### Is the code well-documented?
Yes, the code includes comprehensive comments and follows Unity best practices. Each script is documented with its purpose and functionality.

### Can I contribute to the project?
Absolutely! We welcome contributions. Please read our [Contributing Guide](CONTRIBUTING.md) for guidelines and submit pull requests.

### What if I find a bug?
Please report bugs by creating an issue on GitHub. Include as much detail as possible about the bug and how to reproduce it.

## 📱 Distribution Questions

### Can I publish this game?
Yes! Since it's under CC0-1.0 license, you can publish, modify, and distribute the game freely.

### Can I sell this game?
Yes, you can sell the game or any modifications you make to it. The CC0-1.0 license allows commercial use.

### Can I use assets from this game in other projects?
Yes, all assets are free to use in any project, commercial or non-commercial.

## 🎨 Customization Questions

### How do I change the difficulty?
Difficulty can be adjusted by modifying obstacle placement, speed, and density in the Unity Editor. Each level has its own configuration.

### Can I add new levels?
Yes! You can create new scenes and add them to the build settings. The level progression system is designed to be easily extensible.

### How do I change the player character?
You can replace the player prefab with any 3D model. Make sure to maintain the same collider and rigidbody components.

### Can I add sound effects?
Yes! The project is set up to easily accommodate audio. You can add AudioSource components and audio files to enhance the experience.

## 🐛 Troubleshooting

### The game won't start
- Make sure you have Unity 2022.3 LTS or later
- Check that all scenes are added to build settings
- Verify there are no compilation errors in the console

### Controls don't work
- Ensure you're using the correct input keys (A and D)
- Check that the Input System is properly configured
- Verify the PlayerMovement script is attached to the player

### Game crashes on startup
- Check the Unity console for error messages
- Verify all required components are present
- Try building a fresh version

### Performance issues
- Check your graphics settings
- Ensure you're running on a supported platform
- Try reducing the quality settings in Unity

## 📚 Learning Resources

### Unity Tutorials
- [Unity Learn](https://learn.unity.com/)
- [Unity Manual](https://docs.unity3d.com/Manual/)
- [Unity Scripting API](https://docs.unity3d.com/ScriptReference/)

### Game Development
- [Game Development Best Practices](https://docs.unity3d.com/Manual/GameDevelopmentBestPractices.html)
- [Unity Performance Optimization](https://docs.unity3d.com/Manual/PerformanceOptimization.html)

### C# Programming
- [Microsoft C# Documentation](https://docs.microsoft.com/en-us/dotnet/csharp/)
- [Unity C# Scripting](https://docs.unity3d.com/Manual/ScriptingSection.html)

## 🤝 Community

### Where can I get help?
- GitHub Issues for bug reports
- GitHub Discussions for general questions
- Unity Forums for Unity-specific questions

### How can I connect with other developers?
- Join the Unity Community
- Participate in game development forums
- Follow the project on GitHub

### Can I share my modifications?
Yes! We'd love to see what you create. Feel free to share your modifications and improvements.

## 📄 Legal

### What license is this under?
The project is licensed under CC0-1.0, which means it's in the public domain and free to use for any purpose.

### Do I need to give credit?
While not required, we appreciate if you give credit to the original project. It helps others discover and contribute to the project.

### Can I remove the license?
No, the license must remain with the project. However, you can add additional licenses for your modifications.

---

**Still have questions?** Feel free to open an issue on GitHub or start a discussion. We're here to help! 🎮