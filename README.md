# ScreenPointCoordinates

A Windows utility that captures screen coordinates on every mouse click and displays them in a table.

## Features

- Global left-click capture using a low-level Win32 mouse hook
- DataGridView showing Index, X, and Y for each captured point
- Start / Stop toggle to enable or disable capturing
- Clear button to reset the table

## Requirements

- Windows
- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Build & Run

```powershell
dotnet build --configuration Release
Start-Process "bin\Release\net10.0-windows\ScreenPointCoordinates.exe"
```

## Usage

1. Launch the app.
2. Click **Start Capturing**.
3. Click anywhere on the screen — each click adds a row with its coordinates.
4. Click **Stop Capturing** to pause.
5. Click **Clear** to reset the table.
