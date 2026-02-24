# 💬 Chat System - Setup & Implementation

## 📋 Overview
Hệ thống chat real-time cho 2 player trong game Gomoku.

**Scripts Created:**
- ✅ `ChatManager.cs` - Network RPC handler
- ✅ `ChatUIManager.cs` - UI controller
- ✅ `GameUIManager.cs` - Updated to open chat

---

## 🎨 UI Structure - Visual Guide

```
┌─────────────────────────────────────────────────────────┐
│                        CANVAS                           │
│                                                         │
│  ┌──────────────────────────────────────────────────┐  │
│  │              GAME CONTENT (existing)             │  │
│  │                                                  │  │
│  │  [Game Board Area]                               │  │
│  │                                                  │  │
│  └──────────────────────────────────────────────────┘  │
│                                                         │
│  ┌─────────────────────────────────────┐               │
│  │         CHAT PANEL (NEW)      ✕     │ ← Close Btn  │
│  │  ─────────────────────────────────  │               │
│  │                                   │ │               │
│  │  HOST (X): Hello!               │ │               │
│  │  CLIENT (O): Hi there!          │ │ ← Chat Display│
│  │  HOST (X): How are you?         │ │ (Scroll View) │
│  │  CLIENT (O): I'm fine!          │ │               │
│  │                                   │ │               │
│  │  ─────────────────────────────────  │               │
│  │  [Input: Type message...] [Send]    │ ← Input + Btn│
│  │  ─────────────────────────────────  │               │
│  └─────────────────────────────────────┘               │
│          (Bottom-Right position)                        │
│                                                         │
└─────────────────────────────────────────────────────────┘
```

---

## 🎮 Step-by-Step Setup (5 Minutes)

### **Step 1: Create ChatPanel Container**
```
Action: Right-click Canvas → UI → Panel
Settings:
├─ Name: ChatPanel
├─ RectTransform:
│  ├─ Anchor: Bottom-Right (or Bottom-Center)
│  ├─ Pos X: -200, Y: 200 (adjust as needed)
│  └─ Size: Width 400, Height 400
├─ Image Component:
│  └─ Color: White
└─ Add Component: Vertical Layout Group
   ├─ Child Force Expand: Width ON, Height OFF
   ├─ Space Between Children: 5
   └─ Padding: 10 all sides
```

✅ **ChatPanel created**

---

### **Step 2: Create Chat Display (Scroll View)**
```
Action: Right-click ChatPanel → UI → Scroll View - Vertical
Settings:
├─ Name: ChatDisplayPanel
├─ RectTransform:
│  └─ Layout Element: Preferred Height: 300
├─ ScrollRect (auto-added):
│  └─ Vertical Scroll Bar: [None]
│
└─ Inside Scroll View, select "Content":
   ├─ Right-click → UI → TextMeshPro - Text
   ├─ Name: ChatDisplayText
   ├─ RectTransform:
   │  ├─ Layout Element: Layout Height = Preferred
   │  └─ Preferred Height: 0
   └─ TextMeshProUGUI Settings:
      ├─ Text: (leave empty)
      ├─ Font Size: 16
      ├─ Alignment: Top-Left
      ├─ Word Wrap: ON
      ├─ Color: Black
      └─ Overflow: Overflow
```

✅ **Chat display created**

---

### **Step 3: Create Input Section**
```
Action: Right-click ChatPanel → UI → Panel
Settings:
├─ Name: InputPanel
├─ RectTransform:
│  ├─ Height: 60
│  └─ Layout Element: Preferred Height: 60
├─ Image Component:
│  └─ Color: Light Gray (240, 240, 240)
└─ Add Component: Horizontal Layout Group
   ├─ Child Force Expand: Width ON, Height ON
   ├─ Space Between Children: 5
   └─ Padding: 5 all sides
```

✅ **Input panel created**

---

### **Step 4: Add Input Field**
```
Action: Right-click InputPanel → UI → TextMeshPro - Input Field
Settings:
├─ Name: ChatInputField
├─ RectTransform:
│  └─ Layout Element: Flex: 1 (takes remaining space)
├─ TMP_InputField Component:
│  ├─ Text Component: TextMeshProUGUI
│  ├─ Placeholder: "Type message..."
│  ├─ Content Type: Standard
│  ├─ Line Type: Multi Line Submit
│  ├─ Submit Button: Submit
│  ├─ Keyboard Type: Default
│  └─ Character Validation: None
└─ Text Component Settings:
   ├─ Font Size: 18
   ├─ Color: Black
   └─ Alignment: Left
```

✅ **Input field created**

---

### **Step 5: Add Send Button**
```
Action: Right-click InputPanel → UI → Button - TextMeshPro
Settings:
├─ Name: SendButton
├─ RectTransform:
│  └─ Layout Element: 
│     ├─ Preferred Width: 60
│     └─ Preferred Height: 60
├─ Button Component:
│  └─ Image: Color Green (0, 200, 0)
└─ Text Child:
   ├─ Text: "Send" (or "📤")
   ├─ Font Size: 14
   └─ Color: White
```

✅ **Send button created**

---

### **Step 6: Add Close Button**
```
Action: Right-click ChatPanel → UI → Button - TextMeshPro
Settings:
├─ Name: CloseButton
├─ RectTransform:
│  ├─ Anchor: Top-Right
│  ├─ Pos: X -20, Y -20
│  └─ Size: Width 40, Height 40
├─ Button Component:
│  └─ Image: Color Red (200, 0, 0)
└─ Text Child:
   ├─ Text: "✕"
   ├─ Font Size: 20
   └─ Color: White
```

✅ **Close button created**

---

## 🔗 Step 7: Assign Scripts & References

### **Add ChatManager Script**
```
Action: Select NetworkGameManager or any GameObject
├─ Add Component → Chat Manager
└─ Inspector:
   └─ Chat UI Manager: [Leave empty - will auto-find]
```

### **Add ChatUIManager Script**
```
Action: Select Canvas
├─ Add Component → Chat UI Manager
└─ Inspector - Assign References:
   ├─ Chat Panel → ChatPanel ⬅️ DRAG HERE
   ├─ Chat Display Text → ChatDisplayText ⬅️ DRAG HERE
   ├─ Chat Input Field → ChatInputField ⬅️ DRAG HERE
   ├─ Send Button → SendButton ⬅️ DRAG HERE
   └─ Close Chat Button → CloseButton ⬅️ DRAG HERE
```

✅ **All scripts assigned**

---

## 🎮 How To Use

### **For Players:**
```
1. Click "📋 TRUYỆN" button (or press T key)
   ↓
2. Chat panel opens at bottom-right
   ↓
3. Type message in input field
   ↓
4. Press ENTER or Click "Send" button
   ↓
5. Message appears: "HOST (X): Your message"
   ↓
6. Other player sees same message instantly
   ↓
7. Click "✕" or press T to close chat
```

### **Message Format:**
```
HOST (X): Hello there!
CLIENT (O): Hi, ready to play?
HOST (X): Yes, let's go!
```

---

## 💻 Code Architecture

### **ChatManager.cs** (Network Handler)
```csharp
Key Method: SendMessage(string messageText)
  └─ Gets player name (HOST or CLIENT)
  └─ Sends RPC_BroadcastMessage() to all
  └─ Both players execute callback
  └─ ChatUIManager displays on both screens

Network Flow:
Player 1 Input → ChatManager.SendMessage()
              → RPC_BroadcastMessage()
              → [Network RPC Sent]
              → Player 1 & 2 Receive
              → ChatUIManager.AddMessageToUI()
              → Both See Message
```

### **ChatUIManager.cs** (UI Handler)
```csharp
Key Methods:
  - OpenChat()          → Show panel + focus input
  - CloseChat()         → Hide panel + unfocus
  - ToggleChat()        → Open/close toggle
  - AddMessageToUI()    → Display message
  - SendMessage()       → Send via ChatManager

Hotkeys:
  - T Key: Toggle chat open/close
  - Enter: Send message
  - Click Send: Send message
  - Click Close: Close chat
```

### **GameUIManager.cs** (Updated)
```csharp
OnChatClick():
  └─ Find ChatUIManager
  └─ Call ToggleChat()
  └─ Chat opens/closes
```

---

## 🧪 Testing Checklist

After setup, verify:

- [ ] ChatPanel is hidden initially
- [ ] Click chat button → panel opens ✓
- [ ] Chat displays "Type message..." placeholder
- [ ] Type text → text appears in input ✓
- [ ] Press Enter → message sends ✓
- [ ] Click Send → message sends ✓
- [ ] Message format: "HOST (X): Your text" ✓
- [ ] Click close button → panel closes ✓
- [ ] Press T key → toggles open/close ✓

**Two Player Test:**
- [ ] Player 1 (Host): Send "Hello"
- [ ] Player 2 (Client): Sees "HOST (X): Hello" ✓
- [ ] Player 2 sends "Hi"
- [ ] Player 1 sees "CLIENT (O): Hi" ✓
- [ ] Messages stay in history ✓
- [ ] Game still playable with chat ✓

---

## 🐛 Troubleshooting

| Problem | Solution |
|---------|----------|
| Chat button doesn't work | ChatUIManager not in Canvas |
| Messages don't appear | ChatDisplayText not assigned |
| Can't type in input | ChatInputField not assigned |
| Messages don't sync | Network not connected (2 players) |
| Chat panel always hidden | Check Start() SetActive(false) |
| Input field not focused | SendMessage() not calling ActivateInputField |

---

## 📊 File Summary

**Scripts Needed:** 2
```
1. Assets/_Scripts/ChatManager.cs ✅ Created
2. Assets/_Scripts/ChatUIManager.cs ✅ Created
3. Assets/_Scripts/GameUIManager.cs ✅ Updated
```

**Key Settings:**
- ChatPanel: 400x400, Bottom-Right
- ChatDisplayText: Font size 16, Word Wrap ON
- ChatInputField: Font size 18, Multi Line ON
- SendButton: Green (0, 200, 0)
- CloseButton: Red (200, 0, 0)

---

## 🚀 Next Steps

1. ✅ **Create ChatPanel** (Step 1-6)
2. ✅ **Assign Scripts** (Step 7)
3. ✅ **Test Single Player** - Open chat, type message
4. ✅ **Test Two Players** - Verify message sync
5. ✅ Done! Chat is ready

---

## 💡 Quick Tips

- **Position:** Bottom-Right keeps chat visible without blocking board
- **Size:** 400x400 is readable but not too large
- **Font:** 16-18 is good balance for readability
- **T Key:** Faster than clicking button for experienced players
- **Auto-scroll:** Automatically scrolls to latest message

---

## ✨ Features Included

✅ Real-time networking (Fusion RPC)
✅ Message history (max 50)
✅ T key toggle
✅ Enter to send
✅ Auto-scroll
✅ Simple, clean UI
✅ Both players see all messages
✅ Works during gameplay

---

## 📝 Script Quick Reference

### Programmatic Usage:
```csharp
// Send message
ChatManager.Instance.SendMessage("Your text");

// Open/close chat
ChatUIManager chatUI = FindObjectOfType<ChatUIManager>();
chatUI.OpenChat();
chatUI.CloseChat();
chatUI.ToggleChat();

// Get history
List<ChatManager.ChatMessage> msgs = ChatManager.Instance.GetAllMessages();

// Clear chat
ChatManager.Instance.ClearMessages();
```

---

**Everything is ready! Just follow the 7 steps above and chat will work!** 💬🎮

For any issues, check console logs:
```
[ChatUIManager] ChatUIManager initialized ✓
[ChatManager] Message from HOST (X): ...
[ChatUIManager] Message sent: ...
```
