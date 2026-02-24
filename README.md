# Gomoku Network Game - v2.0

## 🎯 Quick Overview

**Real-time 2-player Gomoku game** using Photon Fusion networking. Players can chat during gameplay and request draws.

- **Status:** ✅ 98% Complete & Playable
- **Framework:** Photon Fusion 2.x + Unity 2022+
- **Language:** C# 9.0 (.NET Framework 4.7.1)

---

## 📂 Architecture

### Scenes
- **Scene 0 (Startup):** Host/Client selection menu
- **Scene 1 (Game):** 19x19 Gomoku board with chat & menu

### Core Systems
| System | Status | Key Scripts |
|--------|--------|------------|
| **Network** | ✅ Complete | NetworkedLauncher, NetworkGameManager |
| **Board** | ✅ Complete | BoardManager (19x19 Tilemap) |
| **UI** | ✅ Complete | GameUIManager, GameMenuUIManager |
| **Chat** | ✅ Complete | ChatManager, ChatUIManager |
| **Camera** | ✅ Complete | CameraZoomController, ZoomInfoUI |
| **Draw Request** | ✅ NEW | RPC system for draw negotiation |
| **Leave Game** | ✅ NEW | Back button with confirmation panel |

---

## ✅ Latest Features (v2.0)

### New in v2.0
- ✅ **Draw Request System:** Player can propose draw, opponent accepts/rejects
  - Text: "Đối phương có muốn hòa, bạn có đồng ý không?"
  - Separate DrawRequestPanel for UI
- ✅ **Leave Game Confirmation:** Dedicated LeaveGamePanel when clicking back during game
  - If confirmed: Opponent auto-wins
  - If cancelled: Game continues
- ✅ **Back Button Logic:**
  - Searching state: Exit normally
  - Playing state: Show LeaveGameConfirmation panel

### Existing Features (v1.5)
- ✅ Turn-based multiplayer (Host=X, Client=O)
- ✅ Real-time board sync via RPC
- ✅ Win detection (5 in a row)
- ✅ Draw detection (board full)
- ✅ Give Up feature (from menu)
- ✅ Chat system (RPC-based, 50 message max)
- ✅ Camera zoom/pan controls
- ✅ Player validation (requires 2 players to start)

---

## 📋 Scripts Status (11 Total)

```
✅ NetworkGameManager.cs     - Core game logic, RPC handling, turn management
✅ GameUIManager.cs          - UI state (searching/playing/gameover), panels
✅ GameMenuUIManager.cs      - Menu, draw request, leave game, give up UI
✅ BoardManager.cs           - 19x19 board, win/draw detection
✅ NetworkedLauncher.cs      - Scene loading, player join detection
✅ MenuUIManager.cs          - Host/Client button handlers
✅ ChatManager.cs            - Network RPC messaging (50 max)
✅ ChatUIManager.cs          - Chat panel, input, display
✅ CameraZoomController.cs   - Zoom/pan controls
✅ ZoomInfoUI.cs             - Display zoom level
✅ SymbolRenderer.cs         - Draw X/O symbols
✅ GridRenderer.cs           - Draw 19x19 grid
```

---

## 🔑 Key Game States

```
State 1: SEARCHING
├─ SearchingPanel visible
├─ PlayerInfoPanel hidden
├─ Back button: Exit normally

State 2: PLAYING
├─ PlayerInfoPanel visible
├─ Board playable
├─ Back button: Show LeaveGamePanel
├─ Menu button: Show MenuPanel (Draw, GiveUp)
└─ Chat button: Toggle chat

State 3: GAME OVER
├─ GameOverPanel visible (result)
└─ Back to Menu button
```

---

## 🎮 New Features Details

### Draw Request System
**How it works:**
1. Player 1: Menu → "Hòa" button
2. Sends RPC_RequestDraw() to Host
3. Host broadcasts to Player 2
4. Player 2 sees DrawRequestPanel
5. Accept: Both see "DRAW!" and game ends
6. Reject: Game continues

**New RPCs:**
- `RPC_RequestDraw()` - Request draw
- `RPC_BroadcastDrawRequest()` - Broadcast to opponent
- `RPC_AcceptDraw()` - Accept draw agreement
- `RPC_RejectDraw()` - Reject draw
- `RPC_BroadcastDrawRejected()` - Notify rejection

### Leave Game System
**How it works:**
1. During game: Click back button
2. LeaveGamePanel appears (separate from GiveUpPanel)
3. "Không rời" button: Cancel, game continues
4. "Rời" button: Confirm, opponent wins via RPC_PlayerLeaveGame()

**New method:**
- `ShowLeaveGameConfirmation()` - Show dedicated leave panel

---

## 🧪 Testing Status

### ✅ Verified Working
- Host/Client connection
- Board synchronization
- Win/Draw detection
- Chat functionality
- Camera controls
- Give Up feature
- Draw Request feature (new)
- Leave Game confirmation (new)

### Test Flow
```
Window 1: Click "Host"
Window 2: Click "Client"
Wait → Both show player info
Player 1: Can click board
Player 2: Waits for turn
Menu works → Draw/GiveUp
Chat works → T key toggle
Back button → Shows confirmation if playing
```

---

## 📊 Implementation Progress

```
✅ Core Gameplay      100% - Moves, turns, win/draw
✅ UI System          100% - Searching, playing, gameover
✅ Network System     100% - RPC, host authority
✅ Chat System        100% - Messages, history
✅ Camera System      100% - Zoom, pan
✅ Draw Request       100% - NEW feature complete
✅ Leave Game         100% - NEW feature complete
✅ Documentation      100% - README, guides
🔄 Sound Effects       0% - TODO
🔄 Pause Menu         0% - TODO

OVERALL: 98% Complete
```

---

## 🎯 Recent Changes (v2.0)

**GameMenuUIManager.cs:**
- Added LeaveGamePanel fields & buttons
- Added OnLeaveGameNoClick() handler
- Added OnLeaveGameYesClick() handler
- Separated leave game from give up logic

**GameUIManager.cs:**
- Updated OnBackClick() to check game state
- Show LeaveGameConfirmation when playing
- Exit normally when searching

**NetworkGameManager.cs:**
- Added RPC_PlayerLeaveGame() - handles leaving during game
- Updated RPC_BroadcastGameOver() for draw support

---

## 📁 UI Panel Structure

```
Canvas
├── SearchingPanel
├── PlayerInfoPanel
├── GameOverPanel
├── MenuPanel (Draw, GiveUp buttons)
├── GiveUpPanel (Give up confirmation)
├── LeaveGamePanel (Leave game confirmation) ← NEW
├── DrawRequestPanel (Draw acceptance/rejection) ← NEW
└── ChatPanel
```

---

## 🔐 Network Architecture

**Host Authority Pattern:**
- Player sends request RPC to Host
- Host validates & broadcasts result
- All players execute result RPC
- Prevents cheating/desync

**Key RPCs:**
- Move: RPC_RequestMove → RPC_BroadcastMove
- GiveUp: RPC_PlayerGiveUp → RPC_BroadcastGameOver
- Leave: RPC_PlayerLeaveGame → RPC_BroadcastGameOver
- Draw: RPC_RequestDraw → RPC_BroadcastDrawRequest
- DrawAccept: RPC_AcceptDraw → RPC_BroadcastGameOver
- DrawReject: RPC_RejectDraw → RPC_BroadcastDrawRejected

---

## 📌 Known Limitations

1. **No reconnection** - Disconnected player = game stuck
2. **No timeout** - AFK players can block game
3. **No ratings** - No ELO or ranking system
4. **No replays** - Can't review past games
5. **No sound** - No audio effects

---

## 🚀 Future Enhancements

- [ ] Sound effects (move, win, lose, draw)
- [ ] Pause/Resume menu
- [ ] Reconnection handling
- [ ] Player timeout detection
- [ ] Game replay system
- [ ] ELO rating system
- [ ] Custom player names

---

## 🛠️ Technical Details

| Component | Version | Notes |
|-----------|---------|-------|
| Photon Fusion | 2.x | Networking framework |
| Unity | 2022+ | Game engine |
| C# | 9.0 | Language version |
| .NET | Framework 4.7.1 | Target framework |
| Board | 19x19 | Standard gomoku size |
| Win | 5 in a row | Standard gomoku rule |

---

## 📞 Quick Reference

**Main Classes:**
- `NetworkGameManager` - Game logic & RPCs
- `GameUIManager` - Game state UI
- `GameMenuUIManager` - Menu, draw, leave UI
- `BoardManager` - Board logic
- `ChatManager` - Chat network

**Key Methods:**
- `OnNetworkSpawned()` - Game initialization
- `RPC_RequestMove()` - Place symbol
- `RPC_RequestDraw()` - Propose draw
- `ShowLeaveGameConfirmation()` - Confirm leave

---

**Last Updated:** 2024 | **Version:** 2.0 | **Build Status:** ✅ SUCCESS