# TicTacToe Network Game - Rebuild Plan

## 📊 Architecture Overview

**Project Type:** Unity 2D Networked Game (Fusion Networking)  
**Target:** .NET Framework 4.7.1 | C# 9.0  
**Status:** ✅ Complete Implementation

### Game Structure
- **2 Scenes:** Startup (Menu) → Game (Tilemap-based Gameplay)
- **No Prefabs** - Scene objects + Tilemap only
- **19x19 Board:** 5-in-a-row win condition
- **Turn-based:** Host=X (Player1), Client=O (Player2)

---

## 🎯 Core Scripts (5 Total)

| Script | Scene | Key Responsibility |
|--------|-------|-------------------|
| **NetworkGameManager.cs** | Game | Network logic + turn management + move validation + RPC sync |
| **BoardManager.cs** | Game | Tilemap state + win/draw detection + symbol placement |
| **GameUIManager.cs** | Game | UI updates (turn, status, game-over panel) |
| **NetworkedLauncher.cs** | Startup | Host/Client initialization + NetworkRunner setup |
| **MenuUIManager.cs** | Startup | Host/Client button handlers |

### Supporting Scripts
- **SymbolRenderer.cs** - Render X/O symbols on board
- **GridRenderer.cs** - Draw 19x19 grid using LineRenderer
- **CameraZoomController.cs** - Camera zoom + pan controls ⭐ NEW
- **ZoomInfoUI.cs** - Display zoom level + input hints ⭐ NEW

---

## 🔗 Data Flow

```
Input (Mouse Click)
  ↓
HandleMouseInput() → Get cell position
  ↓
RPC_RequestMove(cellX, cellY, symbol) → StateAuthority validates
  ↓
RPC_BroadcastMove() → All clients place symbol + check win/draw
  ↓
UpdateUI() + Swap turn (isMyTurn toggle)
```

---

## ⚙️ Scene Setup Reference

### Scene 0 - Startup
```
Hierarchy:
├── HostButton → MenuUIManager.OnHostClick()
├── ClientButton → MenuUIManager.OnClientClick()
├── NetworkedLauncher [Script]
└── MenuUIManager [Script]
```

### Scene 1 - Game
```
Hierarchy:
├── Main Camera
│   ├── [NEW] CameraZoomController [Script]
│   └── Canvas
│       └── ZoomInfoUI [Script] ⭐ NEW
├── Tilemap (19x19 grid)
├── NetworkGameManager [Script + NetworkObject]
├── GameUIManager [Script]
├── SymbolRenderer [Script]
└── GridRenderer [Script]
```

**Key Serialized Fields:**
- `NetworkGameManager` → references `BoardManager`, `GameUIManager`
- `BoardManager` → references `Tilemap`, `SymbolRenderer`
- `GameUIManager` → references UI Text/Panel elements
- `CameraZoomController` → references serialized zoom/pan settings
- `ZoomInfoUI` → references zoom percentage Text element

---

## 🎥 Camera & Zoom Controls ⭐ NEW

### Input Mapping
| Input | Action | Notes |
|-------|--------|-------|
| **Scroll Wheel Up** | Zoom in | Min: 5 units (full board), Max: 15 units (detail) |
| **Scroll Wheel Down** | Zoom out | Reveals more of board |
| **+/= Key** | Zoom in (hold) | Smooth zoom alternative |
| **- Key** | Zoom out (hold) | Smooth zoom alternative |
| **Right Mouse Drag** | Pan camera | Move around board freely |
| **R Key** | Reset camera | Back to center (9.5, 9.5) |

### Features
- **Smooth Zoom:** Adjustable `zoomSpeed` (default: 2)
- **Pan Control:** Right-click drag to explore board
- **Zoom Display:** Real-time percentage shown on UI (0-100%)
- **Input Hints:** On-screen guide text

### Implementation Details
```csharp
// CameraZoomController attached to Main Camera
minZoom = 5f;    // Can see entire 19x19 board
maxZoom = 15f;   // Zoom in for detail play
zoomSpeed = 2f;  // Smooth zoom curve
panSpeed = 0.1f; // Camera drag sensitivity
```

---

## 🎮 Game Logic Highlights

### Move Validation (BoardManager)
```csharp
IsCellEmpty(cellPos) // Check if position free
PlaceSymbolAtCell(cellPos, symbol) // Place X or O
```

### Win Detection (5-in-a-row)
- Checks 4 directions: horizontal, vertical, diagonal (2x)
- `CheckDirection()` counts consecutive symbols before & after

### RPC Sync
- **Client** sends: `RPC_RequestMove()` → StateAuthority only
- **Host** validates + broadcasts: `RPC_BroadcastMove()` → All
- **All clients** update board state + UI

---

## ✅ Implementation Status

| Component | Status | Notes |
|-----------|--------|-------|
| Network foundation | ✅ Done | Fusion setup + NetworkRunner |
| RPC system | ✅ Done | Move validation + broadcast |
| Board state | ✅ Done | Dictionary-based tracking |
| Win detection | ✅ Done | 5-in-a-row check |
| Turn management | ✅ Done | Host first, toggle on each move |
| UI system | ✅ Done | Dynamic updates via callbacks |
| Input handling | ✅ Done | Mouse-to-cell conversion |
| **Camera Zoom** | ✅ Done | Scroll wheel + ±/- keys |
| **Camera Pan** | ✅ Done | Right-click drag |
| **Zoom UI Display** | ✅ Done | Real-time percentage + hints |

---

## 🔧 Key Implementation Details

### Turn Management
```csharp
// Host (Server) = true for X, Client = false for O
isMyTurn = (Runner.IsServer && myPlayerSymbol == 'X') ||
           (!Runner.IsServer && myPlayerSymbol == 'O');
```

### Cell Position Conversion
```csharp
Vector3Int cellPos = tilemap.WorldToCell(worldPos);
// Validate: 0 <= cellX/Y < 19
```

### Game Over Conditions
1. **Win:** 5+ consecutive symbols in any direction
2. **Draw:** 361 moves (19×19 board full)

---

## 📌 Known Considerations

- Board resets via `BoardManager.ResetBoard()` (clears dictionary + destroys symbols)
- `SymbolRenderer` creates individual GameObjects for each symbol
- `NetworkedLauncher.CurrentRunner` exposed for UI reference (static access pattern)
- Mouse input only active when `isMyTurn = true`

---

## 🔐 Git Workflow

**Branch:** master | **Status:** Clean ✅

**Rule:** ALL git operations require user approval first
- Add/commit/push/branch/merge must be explicitly authorized
- Read-only operations (status/log/diff) don't need approval

---

## 📦 Dependencies

- **Photon Fusion** - Networking framework
- **Unity 2D** - Tilemap + LineRenderer
- **.NET Framework 4.7.1** - Target platform
