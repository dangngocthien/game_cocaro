# 🔧 Debug Guide - Player 2 Join Trigger

## 🎯 Vấn đề và Giải pháp

### **Vấn đề Cũ:**
- Host spawn game ngay lập tức
- `OnNetworkSpawned()` gọi trước khi Client join
- SearchingPanel không hiện, PlayerInfoPanel xuất hiện quá sớm

### **Giải pháp Mới:**
```csharp
// 1. OnNetworkSpawned() kiểm tra PlayerCount
if (runner.SessionInfo.PlayerCount >= 2)
{
    isGameReady = true;  // ← Chỉ set true khi có 2 player
    gameUIManager.OnOpponentFound();
}
else
{
    isGameReady = false;  // ← Chứa vẫn ở trạng thái searching
}

// 2. Khi Player 2 join, OnPlayerJoined() được gọi
// → Gọi lại OnNetworkSpawned()
// → Kiểm tra PlayerCount lại
// → Đủ 2 player → Cho phép chơi
```

---

## 🔍 Debug Console Logs

### **When Host clicks "Host":**
```
[NetworkedLauncher] OnSceneLoadStart - Scene loading...
[NetworkedLauncher] Found GameUIManager, calling ShowSearchingState
[GameUIManager] ShowSearchingState called
[GameUIManager] SearchingPanel activated
[GameUIManager] PlayerInfoPanel deactivated
[NetworkGameManager] Spawned called - Network is ready!
[NetworkGameManager] OnNetworkSpawned called!
[NetworkGameManager] I am HOST (X) - My Turn
[NetworkGameManager] Waiting for second player... (1/2 players)  ← KEY!
```

**UI State:**
- ✅ SearchingPanel: VISIBLE
- ✅ PlayerInfoPanel: HIDDEN
- ✅ Cannot click board

---

### **When Client clicks "Client" (Player 2 joins):**
```
[NetworkedLauncher] OnPlayerJoined! Player count: 2  ← KEY!
[NetworkedLauncher] Both players connected! Calling OnNetworkSpawned
[NetworkGameManager] OnNetworkSpawned called!
[NetworkGameManager] I am CLIENT (O) - Opponent Turn
[NetworkGameManager] Game Ready! 2 players connected  ← KEY!
[GameUIManager] OnOpponentFound called - Opponent has joined!
[GameUIManager] SearchingPanel deactivated
[GameUIManager] PlayerInfoPanel activated - Game can start!
[GameUIManager] UI updated - opponent found!
```

**UI State:**
- ✅ SearchingPanel: HIDDEN
- ✅ PlayerInfoPanel: VISIBLE with "Đối thủ (X)" and "Bạn (O)"
- ✅ Host can click board (it's host's turn)
- ✅ Client cannot click board (it's host's turn)

---

## 🎮 Full Game Flow

```
╔════════════════════════════════════════════════════════════════╗
║                    PLAYER 1 (HOST) SIDE                        ║
╚════════════════════════════════════════════════════════════════╝

Step 1: Click "Host" button
  ↓
MenuUIManager.OnHostClick()
  → NetworkedLauncher.StartAsHost()
  → LaunchNetwork(GameMode.Host)

Step 2: Scene loads
  ↓
NetworkRunner initialized
  → OnSceneLoadStart() called
  → ShowSearchingStateNextFrame()
  → GameUIManager.ShowSearchingState()
  
[Console]
✓ "[NetworkedLauncher] OnSceneLoadStart - Scene loading..."
✓ "[GameUIManager] ShowSearchingState called"
✓ "[GameUIManager] SearchingPanel activated"

[UI]
✓ SearchingPanel visible: "👤 Đang tìm kiếm đối thủ..."
✓ Cannot click board (isGameReady = false)

Step 3: NetworkGameManager spawns (just for Host, no Client yet)
  ↓
NetworkGameManager.Spawned() called
  → OnNetworkSpawned()
  → Check: runner.SessionInfo.PlayerCount >= 2
  → Only 1 player → isGameReady = false
  → UI stays searching

[Console]
✓ "[NetworkGameManager] OnNetworkSpawned called!"
✓ "[NetworkGameManager] I am HOST (X) - My Turn"
✓ "[NetworkGameManager] Waiting for second player... (1/2 players)"

[UI]
✓ Still showing SearchingPanel
✓ Still cannot click board

═══════════════════════════════════════════════════════════════

╔════════════════════════════════════════════════════════════════╗
║                    PLAYER 2 (CLIENT) JOINS                     ║
╚════════════════════════════════════════════════════════════════╝

Step 4: Client clicks "Client" button
  ↓
MenuUIManager.OnClientClick()
  → NetworkedLauncher.StartAsClient()
  → LaunchNetwork(GameMode.Client)

Step 5: Scene loads on Client
  ↓
OnSceneLoadStart() called again
  → ShowSearchingState() on Client side too

Step 6: Client and Host both connected
  ↓
NetworkedLauncher.OnPlayerJoined() called ⭐
  → Check: runner.SessionInfo.PlayerCount >= 2
  → YES! 2 players
  → Call networkGameManager.OnNetworkSpawned() again
  
[Console - Both Host and Client]
✓ "[NetworkedLauncher] OnPlayerJoined! Player count: 2"
✓ "[NetworkedLauncher] Both players connected! Calling OnNetworkSpawned"
✓ "[NetworkGameManager] OnNetworkSpawned called!"
✓ "[NetworkGameManager] I am CLIENT (O) - Opponent Turn"
✓ "[NetworkGameManager] Game Ready! 2 players connected"
✓ "[GameUIManager] OnOpponentFound called - Opponent has joined!"
✓ "[GameUIManager] SearchingPanel deactivated"
✓ "[GameUIManager] PlayerInfoPanel activated - Game can start!"

[UI - Both Players]
✓ SearchingPanel: HIDDEN
✓ PlayerInfoPanel: VISIBLE
✓ Shows: "Đối thủ (X)    Bạn (O)" with colors

Step 7: Game starts
  ↓
Host can click (isMyTurn = true)
Client cannot click (isMyTurn = false)

[Host Console]
✓ Can click board (isGameReady = true, isMyTurn = true)
✓ "[Click] Requesting move at cell (9,9)"

[Client Console]
✓ Cannot click (isMyTurn = false, only watching)
✓ After host moves → isMyTurn becomes true
✓ Can click now
```

---

## ⚠️ Common Issues & Solutions

### **Issue 1: SearchingPanel disappears immediately**
- ❌ `OnNetworkSpawned()` checking `connectedPlayers = 2` directly
- ❌ For Host, `connectedPlayers` was hardcoded to 2
- ✅ Solution: Use `runner.SessionInfo.PlayerCount`

### **Issue 2: Can click board when Host alone**
- ❌ `isGameReady = true` set immediately
- ✅ Solution: Only set `isGameReady = true` when `PlayerCount >= 2`

### **Issue 3: PlayerInfoPanel never shows when Client joins**
- ❌ `OnOpponentFound()` not called when Client joins
- ✅ Solution: `OnPlayerJoined()` calls `OnNetworkSpawned()` again

### **Issue 4: Console shows "Waiting for second player (1/2)" forever**
- ❌ `OnPlayerJoined()` not implemented or not working
- ✓ Check if OnPlayerJoined is being called
- ✓ Use: `Debug.Log($"PlayerCount: {runner.SessionInfo.PlayerCount}");`

---

## 📊 State Variables Over Time

| Event | Host.isGameReady | Client.isGameReady | Can Click | SearchingPanel | PlayerInfoPanel |
|-------|-----|-----|---------|--------|---------|
| Host clicks "Host" | ❌ false | - | ❌ NO | ✅ visible | ❌ hidden |
| Client clicks "Client" | ❌ false (before sync) | ❌ false | ❌ NO | ✅ visible | ❌ hidden |
| Players sync & OnPlayerJoined | ✅ true | ✅ true | ✅ YES (Host's turn) | ❌ hidden | ✅ visible |
| Host moves | ✅ true | ✅ true | ✅ YES (Client's turn) | ❌ hidden | ✅ visible |

---

## 🧪 Manual Testing Steps

### **Test 1: Single Player (Host only)**
1. Open game, click "Host"
2. Wait 5 seconds
3. Expected:
   - ✅ Searching panel shows "Đang tìm kiếm đối thủ..."
   - ✅ Cannot click board
   - ✅ Console shows: `"Waiting for second player... (1/2 players)"`
4. Go back to menu

### **Test 2: Two Players**
1. Open game 1 (Window 1)
2. Click "Host" in Window 1
3. Verify: SearchingPanel shows ✅
4. Open game 2 (Window 2)
5. Click "Client" in Window 2
6. Expected within 2 seconds:
   - ✅ Window 1: SearchingPanel hides, PlayerInfoPanel shows
   - ✅ Window 2: SearchingPanel hides, PlayerInfoPanel shows
   - ✅ Both show: "Đối thủ (X)    Bạn (O)"
   - ✅ Window 1: Can click (Host's turn)
   - ✅ Window 2: Cannot click (Client waits)
7. Host clicks a cell:
   - ✅ Symbol appears on both screens
   - ✅ Window 1: Cannot click anymore
   - ✅ Window 2: Can click now
8. Continue until win/draw
   - ✅ Game over panel shows result

---

## 🔍 Key Console Log Indicators

| Log | Meaning |
|-----|---------|
| `"Waiting for second player... (1/2 players)"` | ✅ Searching state - correct |
| `"Game Ready! 2 players connected"` | ✅ Both players ready - correct |
| `"OnPlayerJoined! Player count: 2"` | ✅ Player 2 detected - correct |
| `"SearchingPanel activated"` | ✅ Searching UI shown |
| `"PlayerInfoPanel activated - Game can start!"` | ✅ Game UI shown |

---

## 📌 Critical Code Sections

### **NetworkGameManager.OnNetworkSpawned():**
```csharp
// ⭐ THIS IS THE KEY CHECK
if (runner.SessionInfo.PlayerCount >= 2)
{
    isGameReady = true;  // ← Only here!
    gameUIManager.OnOpponentFound();
}
else
{
    isGameReady = false;  // ← Not here - stay searching
}
```

### **NetworkedLauncher.OnPlayerJoined():**
```csharp
// ⭐ THIS TRIGGERS WHEN PLAYER 2 JOINS
if (runner.SessionInfo.PlayerCount >= 2)
{
    networkGameManager.OnNetworkSpawned();  // ← Update UI!
}
```

### **NetworkGameManager.Update():**
```csharp
// ⭐ DOUBLE CHECK EVERY FRAME
if (runner.SessionInfo.PlayerCount < 2)
{
    isGameReady = false;
    return;  // ← Block input if only 1 player
}
```

---

**Now when Player 2 joins, everything should transition correctly!** 🚀

If it still doesn't work, check:
1. Console logs for the exact sequence
2. PlayerCount values in logs
3. If OnPlayerJoined() is being called
4. If gameUIManager is found (check for warnings)
