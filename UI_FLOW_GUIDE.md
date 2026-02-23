# 🎯 UI Flow - Detailed Guide

## 📊 State Transitions

### **State 1: Initial Load (Player 1 creates/joins room)**

```
Timeline:
1. Player clicks "Host" or "Client" button
2. NetworkedLauncher.StartAsHost/Client() → LaunchNetwork()
3. Scene Game loads
4. OnSceneLoadStart() called
   ↓
5. ShowSearchingStateNextFrame() → GameUIManager.ShowSearchingState()
   
Result: 
✓ SearchingPanel: VISIBLE
✓ SearchingPanel shows: "👤 Đang tìm kiếm đối thủ..."
✓ PlayerInfoPanel: HIDDEN
✓ Player CANNOT click board (isGameReady = false)
✓ Console log: "[GameUIManager] ShowSearchingState called"
```

---

### **State 2: Opponent Joins (Player 2 joins the room)**

```
Timeline:
1. Player 2 clicks "Host" or "Client" button
2. NetworkRunner detects 2 players connected
3. OnSceneLoadDone() called
   ↓
4. GameUIManager.OnOpponentFound() → SearchingPanel HIDDEN, PlayerInfoPanel VISIBLE
5. NetworkGameManager.OnNetworkSpawned() → Update UI with symbols
   
Result:
✓ SearchingPanel: HIDDEN
✓ PlayerInfoPanel: VISIBLE
✓ Shows: "Đối thủ (X/O)" and "Bạn (X/O)"
✓ isGameReady = true
✓ connectedPlayers = 2
✓ Player CAN click board if it's their turn
✓ Console logs:
  - "[GameUIManager] OnOpponentFound called - Opponent has joined!"
  - "[GameUIManager] PlayerInfoPanel activated - Game can start!"
  - "[NetworkGameManager] OnNetworkSpawned called!"
```

---

## 🎮 Key Points

### **What Prevents Clicking the Board:**

```csharp
// In NetworkGameManager.Update():
if (!isGameReady || !isMyTurn)
    return;  // ← Block input

// In HandleMouseInput():
if (connectedPlayers < 2)
{
    return;  // ← Double check: must have 2 players
}
```

### **What Triggers "Opponent Found":**

✅ `OnNetworkSpawned()` is called when:
- Both players have connected to NetworkRunner
- NetworkBehaviour's Spawned() method is invoked
- This is the moment when game can truly start

❌ NOT triggered by:
- Player 1 clicking "Host"
- Player 1 waiting in the room
- Player 2 just starting to connect

---

## 🔍 Debug Checklist

**When you click "Host/Client":**
- [ ] Console: `[NetworkedLauncher] OnSceneLoadStart - Scene loading...`
- [ ] Console: `[NetworkedLauncher] Found GameUIManager, calling ShowSearchingState`
- [ ] Console: `[GameUIManager] ShowSearchingState called`
- [ ] Console: `[GameUIManager] SearchingPanel activated`
- [ ] Console: `[GameUIManager] PlayerInfoPanel deactivated`
- [ ] UI shows: Searching panel with "Đang tìm kiếm đối thủ..."
- [ ] You CANNOT click the board (try clicking - no moves)

**When second player joins:**
- [ ] Console: `[NetworkedLauncher] OnSceneLoadDone - Scene synced and loaded! Both players connected!`
- [ ] Console: `[NetworkedLauncher] GameUIManager found, calling OnOpponentFound`
- [ ] Console: `[GameUIManager] OnOpponentFound called - Opponent has joined!`
- [ ] Console: `[GameUIManager] SearchingPanel deactivated`
- [ ] Console: `[GameUIManager] PlayerInfoPanel activated - Game can start!`
- [ ] Console: `[NetworkGameManager] OnNetworkSpawned called!`
- [ ] UI hides: Searching panel
- [ ] UI shows: Player info "Đối thủ (X)" and "Bạn (O)"
- [ ] You CAN click the board (if it's your turn)

---

## 🎨 UI States

### **Searching State:**
```
┌────────────────────────────┐
│ SearchingPanel (VISIBLE)   │
│ 👤 Đang tìm kiếm đối thủ..│
└────────────────────────────┘

PlayerInfoPanel (HIDDEN)
```

### **Playing State:**
```
PlayerInfoPanel (VISIBLE)
┌────────────────────────────┐
│ Đối thủ (X)    Bạn (O)    │
└────────────────────────────┘

SearchingPanel (HIDDEN)
```

---

## 📝 Code Flow Summary

```csharp
// Step 1: Player clicks Host/Client
MenuUIManager.OnHostClick() 
  → NetworkedLauncher.StartAsHost()
  → LaunchNetwork(GameMode.Host)

// Step 2: Scene loads
GameScene loads
  → OnSceneLoadStart() called
  → ShowSearchingStateNextFrame()
  → GameUIManager.ShowSearchingState()
  ✓ isGameReady = false (cannot play)
  ✓ isSearching = true
  ✓ SearchingPanel visible

// Step 3: Second player connects
Both players connected
  → OnSceneLoadDone() called
  → GameUIManager.OnOpponentFound()
  → NetworkGameManager.OnNetworkSpawned()
  ✓ isGameReady = true (can play if your turn)
  ✓ connectedPlayers = 2
  ✓ PlayerInfoPanel visible

// Step 4: Game plays
HandleMouseInput() runs
  → Checks: isGameReady && isMyTurn && connectedPlayers >= 2
  ✓ If all true: Can place symbol
  ✓ If any false: Input ignored
```

---

## ⚠️ Common Issues

### **Issue: Can click board when should not**
- ❌ isGameReady is still `true` from previous game
- ✓ Solution: ShowSearchingState() sets `isGameReady = false`

### **Issue: Cannot click board after opponent joins**
- ❌ isMyTurn is false (it's opponent's turn)
- ✓ This is correct! Only Host starts with `isMyTurn = true`
- ✓ Client has `isMyTurn = false` until Host moves

### **Issue: Searching panel never disappears**
- ❌ OnSceneLoadDone() not called
- ❌ Check if both players really connected to NetworkRunner
- ✓ Look for errors in console about network issues

### **Issue: PlayerInfoPanel doesn't show**
- ❌ PlayerInfoPanel not assigned in Inspector
- ✓ Must drag the UI GameObject to Inspector field
- ✓ Check console: `[GameUIManager] playerInfoPanel is not assigned in Inspector!`

---

## 🧪 Manual Testing

### **Test 1: Single Player (Host only)**
1. Click "Host" button
2. Game loads
3. Searching panel shows ✓
4. Try clicking board - cannot click ✓
5. Go back to menu ✓

### **Test 2: Two Players**
1. Open game with 2 instances (or 2 devices on same network)
2. First player clicks "Host"
3. Searching panel shows ✓
4. Second player clicks "Client"
5. Both connect
6. Searching panel hides on both ✓
7. Player info shows on both ✓
8. Host can click (it's host's turn) ✓
9. Client cannot click (it's host's turn) ✓
10. Host clicks a cell - symbol appears ✓
11. Client can now click (it's client's turn) ✓
12. Continue until someone wins ✓
13. Game over panel shows result ✓

---

## 📊 State Variables Tracking

| Variable | Searching | Playing |
|----------|-----------|---------|
| `isSearching` | `true` | `false` |
| `isGameStarted` | `false` | `true` |
| `isGameReady` | `false` | `true` |
| `connectedPlayers` | `1` | `2` |
| `isMyTurn` | N/A | varies |
| SearchingPanel | visible | hidden |
| PlayerInfoPanel | hidden | visible |
| Can click board | ❌ NO | ✅ YES (if your turn) |

---

**Ready to test!** Run the game and check console logs! 🚀
