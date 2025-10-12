# Itch.io Build Instructions for Dodge Game

## Prerequisites
- Unity 2022.3 LTS or later
- itch.io account
- itch.io Butler (for easy uploads)

## Step 1: Build the Game in Unity

### Windows Build (Recommended for itch.io)

1. **Open Unity** and load your Dodge project
2. **Go to File > Build Settings**
3. **Select Platform**: Switch to "PC, Mac & Linux Standalone"
4. **Select Target Platform**: Windows
5. **Architecture**: x86_64 (64-bit)
6. **Add Scenes**: Ensure all scenes are added in this order:
   - Menu.unity (index 0)
   - Level01.unity (index 1)
   - Level02.unity (index 2)
   - Level03.unity (index 3)
   - Level04.unity (index 4)
   - Level05.unity (index 5)
   - Credits.unity (index 6)

### Build Configuration

1. **Click "Player Settings"**
2. **Company Name**: Your name or studio
3. **Product Name**: "Dodge"
4. **Version**: 1.0.0
5. **Icon**: Add a game icon if you have one
6. **Resolution and Presentation**:
   - Default Screen Width: 1920
   - Default Screen Height: 1080
   - Fullscreen Mode: Windowed
   - Run in Background: ✓

### Build Process

1. **Click "Build"**
2. **Create folder**: `Builds/Dodge-Windows`
3. **Wait for build to complete**

## Step 2: Prepare for itch.io

### Create Build Package

1. **Zip the build folder**:
   - Right-click `Dodge-Windows` folder
   - Select "Send to > Compressed (zipped) folder"
   - Rename to `Dodge-v1.0.0-Windows.zip`

### Create Game Assets

1. **Screenshots**: Take 3-5 screenshots of gameplay
2. **Game Icon**: Create a 512x512px icon
3. **Game Description**: Use content from your README

## Step 3: Upload to itch.io

### Method 1: Web Upload (Simple)

1. **Go to itch.io** and log in
2. **Click "Create new project"**
3. **Fill in details**:
   - **Project URL**: `your-username/dodge`
   - **Project title**: "Dodge - 3D Endless Runner"
   - **Project summary**: "A professional 3D endless runner with progressive difficulty levels"
   - **Project description**: Copy from your README
   - **Tags**: `unity`, `3d`, `endless-runner`, `dodge`, `indie-game`

4. **Upload files**:
   - **Upload the zip file** as the main download
   - **Add screenshots** (drag and drop)
   - **Set cover image** (first screenshot)

5. **Pricing**: Set to "Free" or "Pay what you want"

6. **Publish**: Click "Save & view page"

### Method 2: Butler Upload (Advanced)

1. **Install Butler**:
   ```bash
   # Download from: https://itch.io/docs/butler/
   # Extract to a folder and add to PATH
   ```

2. **Upload with Butler**:
   ```bash
   butler push "Dodge-Windows" your-username/dodge:windows
   ```

## Step 4: Game Page Optimization

### SEO and Discovery

1. **Title**: "Dodge - 3D Endless Runner Game"
2. **Description**: Include key features and gameplay
3. **Tags**: Add relevant tags for discoverability
4. **Category**: Action, Arcade, or Platformer

### Social Features

1. **Comments**: Enable for community feedback
2. **Ratings**: Allow players to rate the game
3. **Social Media**: Share on Twitter, Reddit, etc.

## Step 5: Post-Launch

### Monitor Performance

1. **Check download stats** regularly
2. **Read player feedback** and comments
3. **Update game** based on feedback if needed

### Promote Your Game

1. **Share on social media**
2. **Post in relevant communities**
3. **Submit to game directories**
4. **Consider game jams** for exposure

## Troubleshooting

### Common Issues

1. **Build fails**: Check for compilation errors
2. **Game won't start**: Verify all scenes are included
3. **Upload fails**: Check file size limits (itch.io has generous limits)
4. **Game crashes**: Test on different systems

### Build Optimization

1. **Reduce file size**: Use compression in build settings
2. **Optimize textures**: Use appropriate compression
3. **Remove unused assets**: Clean up project before building

## Final Checklist

- [ ] Game builds successfully
- [ ] All scenes load correctly
- [ ] Controls work as expected
- [ ] Game runs on target platform
- [ ] Screenshots are high quality
- [ ] Description is engaging
- [ ] Tags are relevant
- [ ] Game page looks professional
- [ ] Download link works
- [ ] Game is playable from start to finish

## Success Metrics

- **Downloads**: Track total downloads
- **Ratings**: Monitor average rating
- **Comments**: Engage with player feedback
- **Shares**: Track social media shares

Good luck with your itch.io release! 🎮
