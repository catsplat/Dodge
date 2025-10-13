# Butler Upload Guide for Dodge Game

## Step 1: Build the Game in Unity

Since Unity CLI isn't available, you'll need to build manually:

1. **Open Unity Editor** with your Dodge project
2. **Go to File > Build Settings**
3. **Select Platform**: "PC, Mac & Linux Standalone"
4. **Target Platform**: Windows
5. **Architecture**: x86_64 (64-bit)
6. **Click "Build"**
7. **Select folder**: `Builds/Dodge-Windows`
8. **Wait for build to complete**

## Step 2: Prepare for Butler Upload

### Create itch.io Project (if not already done)

1. Go to [itch.io](https://itch.io) and log in
2. Click "Create new project"
3. Fill in:
   - **Project URL**: `your-username/dodge` (replace with your username)
   - **Project title**: "Dodge - 3D Endless Runner"
   - **Project summary**: "A professional 3D endless runner with progressive difficulty levels"

## Step 3: Upload with Butler

### Commands to run:

```bash
# Navigate to your project directory
cd "D:\Unity Games\3D game"

# Upload the Windows build
butler push "Builds/Dodge-Windows" your-username/dodge:windows

# Add screenshots (if you have them)
butler push "Screenshots" your-username/dodge:screenshots

# Update game page metadata
butler push "Assets/Scripts" your-username/dodge:source-code
```

### Replace `your-username` with your actual itch.io username!

## Step 4: Verify Upload

1. Go to your itch.io project page
2. Check that the build is available for download
3. Test the download link
4. Verify the game runs correctly

## Step 5: Complete Game Page

1. **Add description** (copy from README)
2. **Set tags**: `unity`, `3d`, `endless-runner`, `dodge`, `indie-game`
3. **Add screenshots** (upload manually if needed)
4. **Set pricing**: Free or Pay What You Want
5. **Publish the page**

## Troubleshooting

### If Butler push fails:
- Check your itch.io username is correct
- Ensure you're logged into Butler: `butler login`
- Verify the project exists on itch.io

### If build fails:
- Check Unity console for errors
- Ensure all scenes are added to build settings
- Verify project compiles without errors

## Success!

Once uploaded, your game will be available at:
`https://your-username.itch.io/dodge`

Share the link and enjoy your published game! 🎮
