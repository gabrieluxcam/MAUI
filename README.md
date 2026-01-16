# HelloMaui

A .NET 9 MAUI showcase app demonstrating cross-platform mobile development with UXCam analytics integration.

## Features

- **Home**: Counter, theme switching (Light/Dark/System), device info
- **Login**: Mock authentication flow with success/failure scenarios
- **Payment**: Mock card payment with validation and sensitive data protection
- **Actions**: Various button actions simulating API calls and navigation

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- MAUI workload: `dotnet workload install maui`
- **Android**: Android SDK (API 21+) via Android Studio or standalone
- **iOS**: Xcode (macOS only)

## Configuration

### UXCam App Key

Add your UXCam app key in `MauiProgram.cs` (line 48):

```csharp
var uxConfig = new UXCamConfiguration("YOUR_UXCAM_APP_KEY");
```

Replace `YOUR_UXCAM_APP_KEY` with your actual key from [UXCam Dashboard](https://dashboard.uxcam.com).

## Running the App

### Recommended: Visual Studio / VS Code

The best development experience is through an IDE with MAUI support:

**Visual Studio 2022+ (Windows/Mac)**
1. Open `HelloMaui.sln`
2. Select target device/emulator from the toolbar
3. Press F5 or click the Run button

**VS Code with .NET MAUI Extension**
1. Install the [.NET MAUI extension](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.dotnet-maui)
2. Open the project folder
3. Use the command palette: `.NET MAUI: Pick Android/iOS Device`
4. Press F5 to debug

**JetBrains Rider**
1. Open `HelloMaui.sln`
2. Select Run Configuration (Android/iOS)
3. Click Run or Debug

### Command Line

If you prefer CLI, use the following commands:

**Android Emulator**
```bash
# List available emulators
emulator -list-avds

# Start emulator (in separate terminal)
emulator -avd <emulator_name>

# Build and run
dotnet build -f net9.0-android -t:Run -c Debug
```

**iOS Simulator (macOS only)**
```bash
# List available simulators
xcrun simctl list devices available

# Boot simulator
xcrun simctl boot "iPhone 16 Pro"
open -a Simulator

# Build and run
dotnet build -f net9.0-ios -t:Run -c Debug
```

### Hot Reload

MAUI supports Hot Reload for rapid development:

1. Run the app in Debug mode
2. Make changes to XAML or C# code
3. Changes apply automatically (or press the Hot Reload button in IDE)

## Project Structure

```
HelloMaui/
├── MauiProgram.cs          # App configuration & UXCam setup
├── App.xaml(.cs)           # Application entry point
├── AppShell.xaml(.cs)      # Navigation structure
├── ViewModels/             # MVVM ViewModels
├── Services/               # Business logic & UXCam wrapper
├── Resources/              # Images, fonts, styles
└── *Page.xaml(.cs)         # UI pages
```

## Architecture

- **MVVM Pattern** using CommunityToolkit.Mvvm
- **Dependency Injection** via Microsoft.Extensions.DependencyInjection
- **Shell Navigation** with Flyout menu

## Troubleshooting

**iOS: Xcode version mismatch**
The project includes `ValidateXcodeVersion=false` in the csproj to handle SDK/Xcode version mismatches. This is safe to leave enabled.

**Android: Emulator not detected**
Ensure Android SDK platform-tools is in your PATH and the emulator is running before building.

## License

MIT
