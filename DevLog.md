# TicTacToe Network Game - Rebuild Plan

## 📊 Kiến Trúc Tổng Quan

### Scenes
1. **Startup Scene (Index 0)** - Menu chọn Host/Client
2. **Game Scene (Index 1)** - Gameplay với Tilemap

### Không dùng Prefabs - Chỉ Scene Objects + Tilemap

---

## 📝 Script Plan

### 1. **NetworkGameManager.cs** (Scene: Game)
- ✅ Quản lý toàn bộ network + logic game
- ✅ Kế thừa `NetworkBehaviour` + `INetworkRunnerCallbacks`
- ✅ RPC để sync nước đi giữa Host/Client
- ✅ Singleton pattern

**Trách nhiệm:**
- Quản lý turn (Host: X=Player1, Client: O=Player2)
- Kiểm tra thắng/thua/hòa
- Update UI (turn text, connection status, etc)
- Handle mouse input để đánh cờ

---

### 2. **GameUIManager.cs** (Scene: Game)
- ✅ Update UI elements (currentTurnText, playerSymbolText, etc)
- ✅ Hiển thị connection status
- ✅ Hiển thị game over panel
- ✅ Back to menu button

---

### 3. **BoardManager.cs** (Scene: Game)
- ✅ Quản lý bàn cờ (Tilemap)
- ✅ Kiểm tra vị trí hợp lệ
- ✅ Lưu trạng thái ô (trống/X/O)
- ✅ Kiểm tra thắng (5 nước liên tiếp)

---

### 4. **NetworkLauncher.cs** (Scene: Startup)
- ✅ Khởi động Host hoặc Client
- ✅ Tạo NetworkRunner
- ✅ Load Game Scene sau khi kết nối
- ✅ Đăng ký callbacks

---

### 5. **MenuUIManager.cs** (Scene: Startup)
- ✅ Hiển thị Host/Client buttons
- ✅ Gọi NetworkLauncher để khởi động

---

## 🎯 Flow Execution

---

## 🔧 Unity Editor Setup

### **Scene 0 - Startup Scene**

#### Hierarchy:

```
StartupScene
├── HostButton
├── ClientButton
├── NetworkLauncher (empty GameObject)
└── MenuUIManager (empty GameObject)
```

#### Setup:
1. **HostButton:**
   - Component: `Button`
   - Text: "HOST"
   - On Click → MenuUIManager.OnHostClick()

2. **ClientButton:**
   - Component: `Button`
   - Text: "CLIENT"
   - On Click → MenuUIManager.OnClientClick()

3. **NetworkLauncher GameObject:**
   - Add component: `NetworkLauncher.cs`
   - Drag vào Startup Scene (không serialize field)

4. **MenuUIManager GameObject:**
   - Add component: `MenuUIManager.cs`
   - [SerializeField] hostButton → Drag HostButton
   - [SerializeField] clientButton → Drag ClientButton
   - [SerializeField] networkLauncher → Drag NetworkLauncher

---

### **Scene 1 - Game Scene**

#### Hierarchy:

```
GameScene
├── Board (Tilemap)
├── NetworkGameManager (empty GameObject)
└── GameUIManager (empty GameObject)
```

#### Setup:
1. **Board:**
   - Component: `TilemapRenderer`
   - Tile Palette: `Create New Tile Palette...` để tạo palette mới
   - Tiles: Drag and drop các tile vào bảng xếp hạng

2. **NetworkGameManager:**
   - Add component: `NetworkGameManager.cs`
   - [SerializeField] boardManager → Drag Board
   - [SerializeField] gameUIManager → Drag GameUIManager

3. **GameUIManager:**
   - Add component: `GameUIManager.cs`
   - [SerializeField] currentTurnText → Drag Text UI hiển thị lượt đi
   - [SerializeField] playerSymbolText → Drag Text UI hiển thị ký hiệu người chơi

#### Setup Step-by-Step:

**1. Create Tilemap:**
   - Right-click Hierarchy → 2D Object → Tilemap
   - Name: `TilemapBoard`
   - Add Grid component if not auto-added

**2. NetworkManager GameObject:**
   - Create empty GameObject: `NetworkManager`
   - Add components:
     - `NetworkObject` (Fusion)
     - `NetworkGameManager.cs` (custom)
   - Serialize fields:
     - [SerializeField] boardManager → Drag BoardManager GameObject
     - [SerializeField] gameUIManager → Drag GameUIManager GameObject

**3. BoardManager GameObject:**
   - Create empty GameObject: `BoardManager`
   - Add component: `BoardManager.cs`
   - Serialize fields:
     - [SerializeField] tilemap → Drag Tilemap

**4. GameUIManager GameObject:**
   - Create empty GameObject: `GameUIManager`
   - Add component: `GameUIManager.cs`
   - Serialize fields:
     - [SerializeField] currentTurnText → Drag currentTurnText
     - [SerializeField] playerSymbolText → Drag playerSymbolText
     - [SerializeField] moveCountText → Drag moveCountText
     - [SerializeField] connectionStatusText → Drag connectionStatusText
     - [SerializeField] gameOverPanel → Drag GameOverPanel
     - [SerializeField] resultText → Drag resultText
     - [SerializeField] backToMenuButton → Drag backToMenuButton

**5. Back to Menu Button:**
   - On Click → GameUIManager.OnBackToMenuClick()

---

## 🎯 Key Points

✅ **No Prefabs** - Scene objects only  
✅ **Tilemap-based** - X, O sprites on tilemap  
✅ **Fusion Networking** - NetworkBehaviour + INetworkRunnerCallbacks  
✅ **RPC-based Sync** - Host validates moves  
✅ **Turn-based** - Host goes first (Player 1 = X)  
✅ **Singleton UI** - GameUIManager updates in real-time  

---

## 📌 Next Steps

1. ✅ Create all scripts
2. ✅ Setup Unity Editor hierarchy
3. ✅ Add Tilemap tiles (X, O sprites)
4. ✅ Test Host/Client connection
5. ✅ Test game logic
