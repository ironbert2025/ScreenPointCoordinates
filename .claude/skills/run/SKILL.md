---
description: Launch the ScreenPointCoordinates Windows Forms app
---

# Run — ScreenPointCoordinates

## Build

```powershell
cd "C:\Users\aldor\source\repos\ScreenPointCoordinates"
dotnet build --configuration Release --nologo
```

Build output: `bin\Release\net10.0-windows\ScreenPointCoordinates.exe`

## Launch

```powershell
Start-Process "C:\Users\aldor\source\repos\ScreenPointCoordinates\bin\Release\net10.0-windows\ScreenPointCoordinates.exe"
```

The app opens a Windows Forms window immediately. No server, no port, no env vars needed.

## Verify it works

After launch the user should see the **"Screen Point Coordinates"** window with:
- DataGridView with columns Index / X / Y
- **Start Capturing** and **Clear** buttons at the bottom
- Status label showing `Status: Idle`

Click **Start Capturing**, then click anywhere on screen — each click appends a row with coordinates.
