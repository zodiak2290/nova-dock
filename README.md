# NovaDock for Windows

A lightweight, macOS-inspired floating dock for Windows 10/11. NovaDock features a translucent dark panel, rounded corners, a subtle shadow, hover feedback, and quick launch buttons for common Windows apps.

## Features

- Floating, draggable dock window
- Translucent dark appearance with rounded corners and drop shadow
- Hover and pressed button feedback
- Quick launch: File Explorer, Microsoft Edge, Visual Studio Code, Windows Terminal, Windows Settings, and Recycle Bin
- Optional automatic startup with Windows
- Self-contained Windows x64 publish output

## Requirements

- Windows 10 or Windows 11 (64-bit)
- .NET 7 SDK or later to build and publish from source

## Build and install

1. Download or clone this repository.
2. Extract the files (if downloaded as an archive).
3. Open PowerShell in the repository directory.
4. Run:

   ```powershell
   powershell -ExecutionPolicy Bypass -File ".\Instalar inicio automatico.ps1"
   ```

The script publishes a self-contained Windows x64 executable into `publish\`, creates a shortcut in the current user's Startup folder, and launches NovaDock. It stops if publishing fails or the executable is missing.

## Disable automatic startup

Run:

```powershell
powershell -ExecutionPolicy Bypass -File ".\Quitar inicio automatico.ps1"
```

This removes the NovaDock shortcut from the Startup folder. It does not delete the published application.

## Customization

The dock layout and visual style are defined in `NovaDock/MainWindow.xaml`. Application launch behavior is in `NovaDock/MainWindow.xaml.cs`.

## Tech stack

- C#
- WPF (Windows Presentation Foundation)
- .NET 7

## License

No license has been specified yet. All rights remain with the copyright holder unless a license is added.
