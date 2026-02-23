# 🎯 Quick UI Setup Guide (5 Minutes)

## 📋 What You Need to Create

```
Canvas (Main)
├── TopBar (60px height, Dark Blue)
│   ├── BackButton (←)
│   └── StatusText ("Gomoku (Lượt tự do): 19x19")
│
├── GameContent (Main game area)
│   ├── SearchingPanel (Centered, shows on start)
│   │   ├── PlayerIcon (👤 image)
│   │   └── SearchStatusText ("Đang tìm kiếm đối thủ...")
│   │
│   ├── PlayerInfoPanel (Top area, hidden on start)
│   │   ├── OpponentText ("Đối thủ (X)") - Left
│   │   └── YourSymbolText ("Bạn (O)") - Right
│   │
│   └── TilemapParent (Board goes here)
│
├── BottomBar (60px height, Dark Blue)
│   ├── MenuButton (≡ MENU)
│   └── ChatButton (📋 TRUYỆN)
│
└── GameOverPanel (Fullscreen overlay, hidden initially)
    ├── ResultPanel (Centered white box)
    │   ├── ResultText ("HOST (X) WINS!")
    │   └── BackToMenuButton ("Back to Menu")
```

---

## ⚡ 5-Step Setup

### **Step 1: Top Bar (1 min)**

```
1. Right-click Canvas → UI → Panel
   Rename: TopBar
   
2. RectTransform:
   - Anchor: Top Stretch
   - Height: 60
   
3. Image: Color = Dark Blue (45, 85, 120)

4. Add HorizontalLayoutGroup component

5. Add child Button:
   - Name: BackButton
   - Text: "←"
   - Color: White

6. Add child Text:
   - Name: StatusText
   - Text: "Gomoku (Lượt tự do): 19x19"
   - Font Size: 24
   - Color: White
```

✅ **Top bar done**

---

### **Step 2: Main Content Area (1 min)**

```
1. Right-click Canvas → UI → Panel
   Rename: GameContent
   
2. RectTransform:
   - Anchor: Stretch All
   - Top offset: 60
   - Bottom offset: 60
   
3. Image: White background
```

✅ **Main area created**

---

### **Step 3: Searching Panel (1 min)**

```
1. Right-click GameContent → UI → Panel
   Rename: SearchingPanel
   
2. RectTransform:
   - Center Anchor
   - Size: 400 x 200
   
3. Image: Light Gray (240, 240, 240)

4. Add child Image:
   - Name: PlayerIcon
   - Size: 100 x 100
   - Color: Purple/Blue
   - Text: "👤" (or use image)

5. Add child Text:
   - Name: SearchStatusText
   - Text: "Đang tìm kiếm đối thủ..."
   - Font Size: 20
   - Alignment: Center
   
6. Set SearchingPanel Active = TRUE (initial)
```

✅ **Searching panel done**

---

### **Step 4: Player Info Panel (1 min)**

```
1. Right-click GameContent → UI → Panel
   Rename: PlayerInfoPanel
   
2. RectTransform:
   - Anchor: Top Stretch
   - Height: 60
   
3. Image: Transparent/White

4. Add child Text (LEFT side):
   - Name: OpponentText
   - Anchor: Left
   - Text: "Đối thủ (X)"
   - Color: Red
   
5. Add child Text (RIGHT side):
   - Name: YourSymbolText
   - Anchor: Right
   - Text: "Bạn (O)"
   - Color: Blue
   
6. Set PlayerInfoPanel Active = FALSE (hidden initially)
```

✅ **Player info panel done**    

---

### **Step 5: Bottom Bar (1 min)**

```
1. Right-click Canvas → UI → Panel
   Rename: BottomBar
   
2. RectTransform:
   - Anchor: Bottom Stretch
   - Height: 60
   
3. Image: Dark Blue (45, 85, 120)

4. Add HorizontalLayoutGroup

5. Add child Button:
   - Name: MenuButton
   - Text: "≡ MENU"
   - Width: 100
   
6. Add child Button:
   - Name: ChatButton
   - Text: "📋 TRUYỆN"
   - Width: 120
```

✅ **Bottom bar done**

---

### **Step 6: Game Over Panel (Optional)**

```
1. Right-click Canvas → UI → Panel
   Rename: GameOverPanel
   
2. RectTransform:
   - Anchor: Stretch All
   - Offset: 0 (fullscreen)
   
3. Image: Black, Alpha = 0.5

4. Add child Panel (centered):
   - Name: ResultPanel
   - Size: 600 x 300
   - Anchor: Center
   - Image: White
   
5. Add child Text:
   - Name: ResultText
   - Text: "HOST (X) WINS!"
   - Font Size: 36
   
6. Add child Button:
   - Name: BackToMenuButton
   - Text: "Back to Menu"
   
7. Set GameOverPanel Active = FALSE
```

✅ **Game over panel done**

---

## 🔗 Assign Script References

In **GameUIManager** Inspector, drag:

```
✓ Back Button → BackButton
✓ Status Text → StatusText
✓ Searching Panel → SearchingPanel
✓ Search Status Text → SearchStatusText
✓ Opponent Text → OpponentText
✓ Your Symbol Text → YourSymbolText
✓ Menu Button → MenuButton
✓ Chat Button → ChatButton
✓ Game Over Panel → GameOverPanel
✓ Result Text → ResultText
✓ Back To Menu Button → BackToMenuButton
```

---

## 🎮 Test in Play Mode

```
✓ Searching panel visible on start
✓ Shows "Đang tìm kiếm đối thủ..."
✓ Bottom bar buttons visible
✓ Can click buttons (no errors)
✓ Opponent info hidden initially
✓ After clicking Start, opponent info shows
✓ Win condition shows game over panel
```

---

## 🎨 Color Quick Reference

- **Dark Blue:** #2D5578 (45, 85, 120) - Top/Bottom bars
- **Light Gray:** #F0F0F0 (240, 240, 240) - Searching panel
- **Red:** #FF0000 (255, 0, 0) - X player
- **Blue:** #0064FF (0, 100, 255) - O player
- **White:** #FFFFFF (255, 255, 255) - Text, backgrounds
- **Dark Gray:** #808080 (128, 128, 128) - Text

---

## ✅ Done!

Your new UI is ready to test! 🚀

All 5 major UI sections created in ~5 minutes.

Next: Test in Play mode to verify everything works.


