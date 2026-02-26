# Gomoku Network Game - v2.3.2

## 🎯 Quick Overview

**Real-time 2-player Gomoku game** using Photon Fusion networking. Players can chat, request draws, and see warnings when opponent gets 4 in a row. Now displays player names in all win messages.

- **Status:** ✅ 99% Complete & Playable
- **Framework:** Photon Fusion 2.x + Unity 2022+
- **Language:** C# 9.0 (.NET Framework 4.7.1)

---

## 📂 Architecture

### Scenes
- **Scene 0 (Startup):** Host/Client selection + Profile setup
- **Scene 1 (Game):** 19x19 Gomoku board with chat & menu

### Core Systems
| System | Status | Key Scripts |
|--------|--------|------------|
| **Network** | ✅ Complete | NetworkedLauncher, NetworkGameManager |
| **Board** | ✅ Complete | BoardManager (19x19 Tilemap) |
| **UI** | ✅ Complete | GameUIManager, GameMenuUIManager |
| **Chat** | ✅ Complete | ChatManager, ChatUIManager |
| **Camera** | ✅ Complete | CameraZoomController, ZoomInfoUI |
| **Draw Request** | ✅ Complete | RPC system for draw negotiation |
| **Leave Game** | ✅ Complete | Back button with confirmation panel |
| **4-in-a-Row Warning** | ✅ Complete | Highlight multiple lines, visual alert |
| **Player Names** | ✅ NEW v2.3 | Display player names in win messages |
| **Loading Panel** | ✅ NEW v2.4 | Indicates loading state when creating/joining room |

---

## ✨ Latest Features (v2.3.2)

### 🆕 Loading Panel (NEW v2.4!)
- ✅ **Loading Indicator:** Shows when creating/joining room
  - "Đang tạo phòng..." when player clicks Host
  - "Đang vào phòng..." when player clicks Client
- ✅ **Spinning Icon:** Rotating animation to indicate loading
  - Smooth 360°/second rotation
  - Auto-hides when opponent is found
- ✅ **Network Ready:** Panel appears immediately after button click
  - Panel disappears on OnOpponentFound()
  - Transitions to Searching state automatically

**How it works:**
1. Player clicks "Tạo Phòng" or "Vào Phòng" button
2. MenuUIManager.OnHostClick/OnClientClick() called
3. LoadingUIManager.ShowLoading() displays panel
4. Icon starts rotating continuously
5. Game Scene loads
6. Opponent joins → GameUIManager.OnOpponentFound()
7. LoadingUIManager.HideLoading() hides panel
8. Searching panel displays instead

**Technical:**
- `LoadingUIManager.cs` - Manages loading panel visibility and rotation
- `ShowLoading(isHost)` - Show panel with appropriate message
- `HideLoading()` - Hide panel when opponent found
- Update() - Handles continuous rotation of icon

### 🆕 Player Name Display (NEW!)
- ✅ **Win Messages:** Shows player names instead of "X" or "O"
  - Example: "Avatar WINS!" instead of "X WINS!"
- ✅ **4-in-a-Row Warnings:** Shows player name in alerts
  - Example: "Avatar has 4 in a row!" instead of "HOST (X) has 4 in a row!"
- ✅ **Give Up Results:** Shows winner's name
  - Example: "Avatar WINS!" when opponent surrenders
- ✅ **Network Sync:** Automatically syncs names between Host and Client via RPC
- ✅ **Fallback System:** Safe defaults if name not set
  - Falls back to "user1" default or "Player" as last resort

**How it works:**
1. Player sets name in ProfilePanel (stored in PlayerPrefs "PlayerName")
2. Game starts → Both players sync names via RPC_ReceiveOpponentName()
3. Player wins → GetPlayerNameBySymbol() retrieves correct name
4. Display: Shows player name in GameOverPanel

**Technical:**
- `SyncPlayerNames()` - Sends player names when game starts
- `RPC_ReceiveOpponentName()` - Receives and stores opponent name
- `GetPlayerNameBySymbol()` - Priority lookup: My name → Opponent name → Default
- PlayerPrefs keys: "PlayerName" (my), "OpponentName" (opponent's)

### Previous Features (v2.0-2.1)
- ✅ **4-in-a-Row Warning System** - Real-time detection with visual highlights
- ✅ **Draw Request System** - Propose/accept/reject draw
- ✅ **Leave Game Confirmation** - Dedicated panel with confirmation
- ✅ **Turn-based Multiplayer** - Host=X, Client=O
- ✅ **Chat System** - 50 message history
- ✅ **Camera Controls** - Zoom/Pan support
- ✅ **Win/Draw Detection** - Game end logic

---

## 📋 Scripts Status (13 Total)

```
✅ NetworkGameManager.cs     - Game logic, RPCs, name sync, 4-in-a-row detection
✅ GameUIManager.cs          - UI state (searching/playing/gameover)
✅ GameMenuUIManager.cs      - Menu, draw request, leave game UI
✅ BoardManager.cs           - 19x19 board, win/draw, 4-in-a-row detection
✅ SymbolRenderer.cs         - Draw X/O + highlight glowing circles
✅ NetworkedLauncher.cs      - Scene loading, player join detection
✅ MenuUIManager.cs          - Host/Client button handlers
✅ LoadingUIManager.cs       - Loading panel, spinning icon (NEW v2.4)
✅ ChatManager.cs            - Network RPC messaging
✅ ChatUIManager.cs          - Chat panel, input, display
✅ CameraZoomController.cs   - Zoom/pan controls
✅ ZoomInfoUI.cs             - Display zoom level
✅ GridRenderer.cs           - Draw 19x19 grid
✅ PlayerNameManager.cs      - Player name management (startup)
```

---

## 🔑 Key Game States

```
State 1: NAME SETUP
├─ ProfilePanel visible
├─ Set/confirm player name
├─ Stored in PlayerPrefs "PlayerName"

State 1.5: LOADING
├─ LoadingPanel visible (NEW v2.4!)
├─ Icon spinning
├─ "Đang tạo phòng..." or "Đang vào phòng..."
├─ Network connecting
└─ Auto-transition to State 2

State 2: SEARCHING
├─ SearchingPanel visible
├─ Waiting for opponent
├─ Back button: Exit normally

State 3: PLAYING
├─ Board playable
├─ Auto-highlight when 4-in-a-row detected
├─ Back button: Show LeaveGamePanel
├─ Menu button: Show MenuPanel
├─ Names synced via RPC

State 4: GAME OVER
├─ GameOverPanel visible with "[PlayerName] WINS!"
└─ Back to Menu button
```

---

## 🎮 Player Name System Details

### Data Flow
```
Startup Scene:
  ProfilePanel → PlayerNameManager
    ↓
    Set name: "Avatar"
    ↓
    PlayerPrefs.SetString("PlayerName", "Avatar")
    
Game Scene - OnNetworkSpawned():
  SyncPlayerNames()
    ↓
    RPC_ReceiveOpponentName(myName)
      ↓ (broadcast to all clients)
      Check: is this my name?
      ↓
      NO → Save as PlayerPrefs "OpponentName"
      ↓
  Game starts

Player Wins:
  GetPlayerNameBySymbol(symbol)
    ↓
    Is it my symbol? → Get "PlayerName" ✓
    Is it opponent? → Get "OpponentName" ✓
    
  Display: "[PlayerName] WINS!"
```

### Name Resolution Priority
```
For my symbol:
  1. PlayerPrefs "PlayerName"
  2. PlayerNameManager.GetPlayerName()
  3. "Player" (default)

For opponent symbol:
  1. PlayerPrefs "OpponentName"
  2. "Player" (default)
```

### RPC Flow
```
Both Host and Client call SyncPlayerNames()
  ↓
Each sends: RPC_ReceiveOpponentName(myName)
  ↓
Broadcast to All
  ↓
Check: playerName != myName?
  ↓
YES → Save as opponent
NO  → Ignore (it's my own name echoed back)
```

---

## 🧪 Verification Checklist

- ✅ Player names set in ProfilePanel persist
- ✅ Host sees "HostName WINS!" when host wins
- ✅ Client sees "HostName WINS!" when host wins (via OpponentName)
- ✅ Host sees "ClientName WINS!" when client wins (via OpponentName)
- ✅ Client sees "ClientName WINS!" when client wins (own name)
- ✅ 4-in-a-row warnings show player names
- ✅ Give up shows winner name correctly
- ✅ Default "user1" works when no name set
- ✅ Both players see same result message
- ✅ Loading panel appears when hosting or joining
- ✅ Loading icon spins and then hides on opponent found

---

## 📊 Implementation Progress (v2.3.2)

```
✅ Core Gameplay      100% - Moves, turns, win/draw
✅ UI System          100% - Searching, playing, gameover
✅ Loading Panel      100% - Spinning icon, state management (NEW v2.4)
✅ Network System     100% - RPC, host authority
✅ Chat System        100% - Messages, history
✅ Camera System      100% - Zoom, pan
✅ Draw Request       100% - Proposal & acceptance
✅ Leave Game         100% - Confirmation & exit
✅ 4-in-a-Row Alert   100% - Detection & visualization
✅ Player Names       100% - Name sync & display
✅ Documentation      100% - README, guides + Loading Guide
🔄 Sound Effects       0% - TODO
🔄 Pause Menu         0% - TODO

OVERALL: 99% Complete
```

---

## 🎯 v2.3.2 Changes Summary

### New Scripts (v2.4)
- `LoadingUIManager.cs` - Manage loading panel visibility and icon rotation

### New Methods (LoadingUIManager)
- `ShowLoading(bool isHost)` - Display loading panel when joining/creating
- `HideLoading()` - Hide loading panel when opponent found
- `IsLoading()` - Check if loading panel is currently visible

### Updated Methods
- `MenuUIManager.OnHostClick()` - Call ShowLoading(true) before starting host
- `MenuUIManager.OnClientClick()` - Call ShowLoading(false) before starting client
- `GameUIManager.OnOpponentFound()` - Call HideLoading() to hide panel

### Key Improvements (v2.4)
- ✅ Loading indicator shows "Creating room" or "Joining room" state
- ✅ Spinning icon provides visual feedback
- ✅ Panel auto-hides when opponent joins
- ✅ Smooth 360°/second rotation with Update() callback
- ✅ Debug logs for tracking loading state

---

## 🎯 v2.3.2 Changes Summary (Player Names)

### New Methods (NetworkGameManager)
- `SyncPlayerNames(bool isHost)` - Send own name to opponent at game start
- `RPC_ReceiveOpponentName(string playerName)` - Receive and store opponent name