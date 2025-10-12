@echo off
echo Building Dodge Game for itch.io...
echo.

REM Create build directory
if not exist "Builds" mkdir "Builds"
if not exist "Builds\Dodge-Windows" rmdir /s /q "Builds\Dodge-Windows"

echo Build directory prepared.
echo.

REM Note: This script requires Unity to be installed and accessible via command line
REM You may need to modify the Unity path below based on your installation

REM Common Unity installation paths to try:
set UNITY_PATH=""
if exist "C:\Program Files\Unity\Hub\Editor\*\Editor\Unity.exe" (
    for /d %%i in ("C:\Program Files\Unity\Hub\Editor\*") do set UNITY_PATH=%%i\Editor\Unity.exe
)

if exist "C:\Program Files\Unity\Editor\Unity.exe" (
    set UNITY_PATH="C:\Program Files\Unity\Editor\Unity.exe"
)

if exist "C:\Users\%USERNAME%\AppData\Local\Programs\Unity\Editor\Unity.exe" (
    set UNITY_PATH="C:\Users\%USERNAME%\AppData\Local\Programs\Unity\Editor\Unity.exe"
)

if "%UNITY_PATH%"=="" (
    echo Unity not found automatically. Please build manually in Unity Editor.
    echo.
    echo Manual build steps:
    echo 1. Open Unity Editor
    echo 2. Go to File ^> Build Settings
    echo 3. Select "PC, Mac ^& Linux Standalone"
    echo 4. Set Target Platform to Windows
    echo 5. Click Build
    echo 6. Select "Builds\Dodge-Windows" as output folder
    echo.
    pause
    exit /b 1
)

echo Found Unity at: %UNITY_PATH%
echo.

REM Build the game
echo Starting build process...
"%UNITY_PATH%" -batchmode -quit -projectPath "%CD%" -buildTarget Win64 -buildPath "Builds\Dodge-Windows"

if %ERRORLEVEL% neq 0 (
    echo Build failed! Please check Unity console for errors.
    pause
    exit /b 1
)

echo.
echo Build completed successfully!
echo.

REM Create zip file
echo Creating zip file for itch.io upload...
cd Builds
powershell Compress-Archive -Path "Dodge-Windows" -DestinationPath "Dodge-v1.0.0-Windows.zip" -Force
cd ..

echo.
echo Build package created: Builds\Dodge-v1.0.0-Windows.zip
echo.

echo Next steps:
echo 1. Go to itch.io and create a new project
echo 2. Upload the zip file: Builds\Dodge-v1.0.0-Windows.zip
echo 3. Add screenshots and description
echo 4. Publish your game!
echo.

pause
