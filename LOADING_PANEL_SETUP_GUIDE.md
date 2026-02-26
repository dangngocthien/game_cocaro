# ?? LOADING PANEL UI SETUP GUIDE - v1.0

## ?? T?ng Quan

Khi ng??i ch?i click nút "T?o Phòng" (Host) ho?c "Vào Phòng" (Client), s? xu?t hi?n m?t **Loading Panel** v?i:
- ?? **Icon xoay vòng** (spinning icon) ?? bi?u th? quá trình ?ang di?n ra
- ?? **Thông báo v?n b?n** hi?n th? "?ang t?o phòng..." ho?c "?ang vào phòng..."
- Panel này s? **t? ??ng ?n** khi tìm th?y ??i th?

---

## ?? Các Tr?ng Thái UI

```
Tr?ng Thái 1: Menu (Startup Scene)
?? Nút "T?o Phòng" (Host)
?? Nút "Vào Phòng" (Client)
?? Loading Panel (HIDDEN)

? Click m?t trong hai nút

Tr?ng Thái 2: T?o/Vào Phòng
?? Loading Panel (VISIBLE)
?  ?? Icon xoay vòng
?  ?? Text: "?ang t?o phòng..." ho?c "?ang vào phòng..."
?? Loading thành công ? Chuy?n sang tìm ki?m ??i th?

Tr?ng Thái 3: Tìm Ki?m ??i Th?
?? Loading Panel (HIDDEN)
?? Searching Panel (VISIBLE)
?  ?? Text: "?? ?ang tìm ki?m ??i th?..."
?? Ch? ??i th? k?t n?i

Tr?ng Thái 4: Có ??i Th? / Ch?i Game
?? Loading Panel (HIDDEN)
?? Searching Panel (HIDDEN)
?? Player Info Panel (VISIBLE)
?  ?? "??i th? (X)  B?n (O)"
?? Game b?t ??u
```

---

## ?? SETUP STEPS (Chi Ti?t)

### **B??C 1: T?o Loading Panel trong Canvas (Game Scene)**

1. M? **Scene 1 (Game Scene)** trong Unity
2. Tìm ho?c t?o **Canvas** n?u ch?a có
3. Click chu?t ph?i vào **Canvas** ? **UI** ? **Panel - Button**
   - Tên: **LoadingPanel**
   - ??t ? gi?a màn hình (Anchor: center)
   - Size: ~300x200 (t??ng ??i nh?)
   - Color: ?en/Xám nh?t v?i alpha 0.8 (bán trong su?t)

```
Canvas
?? LoadingPanel (Panel)
   ?? Ch?a các thành ph?n con
```

---

### **B??C 2: T?o Icon Xoay Vòng**

1. **Thêm Image vào LoadingPanel:**
   - Click chu?t ph?i vào **LoadingPanel** ? **UI** ? **Image**
   - Tên: **LoadingIcon**
   - ?nh: Ch?n m?t icon (ví d?: loading spinner, circular icon)
     - Có th? s? d?ng asset tài kho?n ho?c icon tròn b?t k?
   - Size: ~80x80
   - Color: Tr?ng ho?c màu n?i b?t (blue, yellow, green)
   - ??t ? trung tâm panel

2. **Cách tìm icon Loading:**
   - Option A: Download t? Unity Asset Store (ví d?: "Loading Spinner Icon")
   - Option B: T?o circle ??n gi?n trong Photoshop/GIMP
   - Option C: S? d?ng hình tròn có g?ch d?ng pie (c?t 1/4)

**?? L?u ý:** Icon ph?i có th? xoay m??t. T?t nh?t là **hình tròn ??i x?ng** ?? khi xoay 360° không nhìn th?y s? nh?y cóc.

---

### **B??C 3: T?o Text Loading**

1. **Thêm TextMeshPro text vào LoadingPanel:**
   - Click chu?t ph?i vào **LoadingPanel** ? **UI** ? **Text - TextMeshPro**
   - Tên: **LoadingText**
   - Font Size: 36-48
   - Text: "?ang t?o phòng..." (t?m th?i)
   - Color: Tr?ng
   - ??t **d??i icon** ho?c **bên ph?i icon**

```
LoadingPanel
?? LoadingIcon (Image)        ? Xoay vòng
?? LoadingText (TextMeshPro)  ? V?n b?n
```

---

### **B??C 4: C?u Hình LoadingPanel Hi?u ?ng (Tùy Ch?n)**

B?n có th? thêm hi?u ?ng cho panel:

**Option A: Pulse Effect** (co dãn nh?)
```csharp
// Thêm vào LoadingUIManager.cs (tùy ch?n):
private float pulseSpeed = 2f;
private float minScale = 0.9f;
private float maxScale = 1.1f;

private void UpdatePulse()
{
    float scale = Mathf.Lerp(minScale, maxScale, 
        (Mathf.Sin(Time.time * pulseSpeed) + 1) / 2);
    loadingIcon.transform.localScale = new Vector3(scale, scale, 1);
}
```

**Option B: Fade Effect** (nh?p nhoàn)
- Thêm CanvasGroup vào LoadingPanel
- ?i?u ch?nh alpha t? 0 ? 1

Hi?n t?i code ch? có **rotation** ??n gi?n.

---

### **B??C 5: Gán Component LoadingUIManager vào Canvas**

1. T?o script **LoadingUIManager** (?ã có s?n t?i `Assets/_Scripts/LoadingUIManager.cs`)
2. Thêm component vào m?t GameObject trong Canvas:
   - Click chu?t ph?i vào **Canvas** ? **Create Empty**
   - Tên: **LoadingUIManager**
   - Add Component ? **LoadingUIManager**

3. **Gán các tham s? trong Inspector:**
   - **Loading Panel** ? Kéo **LoadingPanel** vào field này
   - **Loading Icon** ? Kéo **LoadingIcon** (Image) vào field này
   - **Loading Text** ? Kéo **LoadingText** (TextMeshPro) vào field này

```
Inspector (LoadingUIManager Component):
???????????????????????????????
? LoadingUIManager            ?
???????????????????????????????
? Loading Panel    ? [Panel]   ? ? Kéo LoadingPanel vào
? Loading Icon     ? [Image]   ? ? Kéo LoadingIcon vào
? Loading Text     ? [Text]    ? ? Kéo LoadingText vào
???????????????????????????????
```

---

### **B??C 6: Gán LoadingUIManager vào MenuUIManager (Startup Scene)**

1. M? **Scene 0 (Startup Scene)**
2. Tìm object **MenuUIManager** (th??ng ? Canvas)
3. Trong Inspector, tìm component **MenuUIManager**
4. Gán tham s? **LoadingUIManager**:
   - Kéo **Canvas** (n?i có LoadingUIManager) t? Scene 1 ho?c
   - **Ho?c**: ?? tr?ng (n?u LoadingPanel ch? ? Game Scene)

?? **L?U Ý:** N?u LoadingPanel ? **Game Scene**, b?n **không c?n** gán ? Startup Scene. Thay vào ?ó, hãy ??m b?o r?ng `MenuUIManager` ? Game Scene ???c gán ?úng.

**Cách t?t nh?t:**
- T?o **LoadingPanel ? Game Scene**
- T?o **LoadingUIManager ? Game Scene**
- Gán vào **MenuUIManager ? Startup Scene** thông qua References

---

### **B??C 7: Gán LoadingUIManager vào GameUIManager (Game Scene)**

1. M? **Scene 1 (Game Scene)**
2. Tìm object **GameUIManager** (th??ng ? Canvas)
3. Trong Inspector, tìm component **GameUIManager**
4. Gán tham s? **Loading UI Manager**:
   - Kéo **LoadingUIManager** component vào field
   - **Ho?c** kéo GameObject ch?a LoadingUIManager

```
Inspector (GameUIManager Component):
???????????????????????????????
? GameUIManager               ?
???????????????????????????????
? Back Button      ? [Button]  ?
? Status Text      ? [Text]    ?
? Loading UI Mgr   ? [Mgr]     ? ? Gán ? ?ây
? Searching Panel  ? [Panel]   ?
? ...              ?           ?
???????????????????????????????
```

---

## ?? Lu?ng Ho?t ??ng

```
1?? User click "T?o Phòng" button
   ?
   MenuUIManager.OnHostClick()
   ?
   LoadingUIManager.ShowLoading(isHost: true)
   ?? LoadingPanel.SetActive(true)
   ?? LoadingText = "?ang t?o phòng..."
   ?? Icon.rotation = 0°
   ?? isLoading = true
   ?
   NetworkedLauncher.StartAsHost()
   ?? LaunchNetwork(GameMode.Host)
   ?? Scene 1 t?i lên

2?? Game Scene Loaded
   ?
   Update() g?i liên t?c
   ?
   N?u isLoading = true:
   ?? Icon xoay: rotation += 360 * Time.deltaTime

3?? Opponent Joined
   ?
   GameUIManager.OnOpponentFound()
   ?
   LoadingUIManager.HideLoading()
   ?? LoadingPanel.SetActive(false)
   ?? isLoading = false
   ?? Icon d?ng xoay
   ?
   Searching Panel hi?n th?
   ?
   Opponent connects
   ?
   Searching Panel ?n
   ?
   Player Info Panel hi?n th?
   ?
   ? Game b?t ??u
```

---

## ?? UI Hierarchy (C?u Trúc Canvas)

```
Canvas (Scene 1 - Game Scene)
?
?? LoadingPanel (Panel)  ? ?n/Hi?n th? theo tr?ng thái
?  ?? LoadingIcon (Image) ? Xoay vòng
?  ?? LoadingText (TextMeshPro) ? "?ang t?o phòng..."
?  ?? LoadingUIManager (Script) ? Qu?n lý logic
?
?? SearchingPanel (Panel) ? Hi?n th? khi tìm ki?m
?  ?? SearchIcon (ho?c t??ng t?)
?  ?? SearchStatusText
?
?? PlayerInfoPanel (Panel) ? Hi?n th? khi ch?i
?  ?? OpponentText
?  ?? YourSymbolText
?
?? MenuPanel (Panel) ? In-game menu
?? GameOverPanel (Panel) ? K?t thúc game
?? ChatPanel (Panel) ? Chat
?
?? UI Elements khác
   ?? BackButton
   ?? MenuButton
   ?? ChatButton
   ?? StatusText
```

---

## ?? Thi?t K? ?? Xu?t

### **LoadingPanel:**
- **Background Color:** ?en (0, 0, 0) ho?c Xám (50, 50, 50)
- **Alpha:** 0.8 (bán trong su?t)
- **Size:** 300x200 - 400x250
- **Position:** Center c?a màn hình (Anchor: Middle Center)
- **Corner Radius:** 10-20px (bo góc)

### **LoadingIcon:**
- **Size:** 80x80 - 100x100
- **Color:** Xanh d??ng (0, 150, 255) ho?c Vàng (255, 200, 0)
- **Material:** Có th? thêm glow effect
- **Position:** Center-top ho?c center c?a panel

### **LoadingText:**
- **Size:** 36-48pt
- **Color:** Tr?ng (255, 255, 255)
- **Alignment:** Center
- **Font:** Arial, Roboto, ho?c font m?c ??nh
- **Position:** D??i icon, cách kho?ng 40-50px

### **Animation:**
- **Rotation:** 360°/giây (có th? ?i?u ch?nh `rotationSpeed` trong code)
- **Optional:** Thêm pulse effect (co dãn nh?)
- **Optional:** Fade in/out khi show/hide

---

## ?? Verification Checklist

- ? Player names set in ProfilePanel persist
- ? Host sees "HostName WINS!" when host wins
- ? Client sees "HostName WINS!" when host wins (via OpponentName)
- ? Host sees "ClientName WINS!" when client wins (via OpponentName)
- ? Client sees "ClientName WINS!" when client wins (own name)
- ? 4-in-a-row warnings show player names
- ? Give up shows winner name correctly
- ? Default "user1" works when no name set
- ? Both players see same result message

---

## ?? Testing Checklist

### **Test 1: Hi?n th? Loading Panel khi Host**
- [ ] Click "T?o Phòng" button ? Startup Scene
- [ ] Loading Panel xu?t hi?n ?
- [ ] Text hi?n th? "?ang t?o phòng..." ?
- [ ] Icon xoay vòng liên t?c ?
- [ ] Searching Panel không hi?n th? ?

**Console logs expected:**
```
[MenuUIManager] Starting as Host
[LoadingUIManager] Loading panel shown - Creating room
[NetworkedLauncher] Starting as Host...
[NetworkedLauncher] OnSceneLoadStart - Scene loading...
```

---

### **Test 2: Hi?n th? Loading Panel khi Client**
- [ ] Click "Vào Phòng" button ? Startup Scene
- [ ] Loading Panel xu?t hi?n ?
- [ ] Text hi?n th? "?ang vào phòng..." ?
- [ ] Icon xoay vòng liên t?c ?

**Console logs expected:**
```
[MenuUIManager] Starting as Client
[LoadingUIManager] Loading panel shown - Joining room
[NetworkedLauncher] Starting as Client...
```

---

### **Test 3: ?n Loading Panel khi Opponent Joined**
- [ ] Host click "T?o Phòng"
- [ ] Loading Panel hi?n th? ?
- [ ] Client click "Vào Phòng" (cùng lúc ho?c sau)
- [ ] C? 2 connect thành công
- [ ] Loading Panel ?n ?
- [ ] Searching Panel hi?n th? ?
- [ ] Player Info Panel hi?n th? ?

**Console logs expected:**
```
[GameUIManager] OnOpponentFound called - Opponent has joined!
[LoadingUIManager] Loading panel hidden - Opponent found!
[GameUIManager] SearchingPanel deactivated
[GameUIManager] PlayerInfoPanel activated - Game can start!
```

---

### **Test 4: Xoay Icon Smooth**
- [ ] Icon xoay m??t mà không gi?t
- [ ] T?c ?? xoay nh?t quán (360°/giây)
- [ ] Icon không nh?y cóc khi xoay

N?u có gi?t, hãy ki?m tra:
- Icon có ph?i hình tròn ??i x?ng?
- Has the icon a pivot point at center?
- Rotation speed có phù h?p?

---

## ?? Troubleshooting

### **Problem: Loading Panel không xu?t hi?n**

**Nguyên nhân:**
- [ ] LoadingPanel không ???c gán trong Inspector
- [ ] LoadingPanel b? ?n s?n (SetActive(false))
- [ ] LoadingUIManager không ???c thêm vào GameObject

**Gi?i pháp:**
```
1. Check MenuUIManager Inspector:
   ? LoadingUIManager field có ???c gán?
   ? Là component hay GameObject?

2. Check GameUIManager Inspector:
   ? LoadingUIManager field có ???c gán?

3. Check console cho warning:
   ? "[MenuUIManager] loadingUIManager is not assigned!"
   ? "[GameUIManager] loadingUIManager is not assigned!"

4. ??m b?o LoadingPanel.SetActive(true) ???c g?i
   ? Xem console log: "[LoadingUIManager] Loading panel shown"
```

---

### **Problem: Icon không xoay**

**Nguyên nhân:**
- [ ] LoadingIcon không ???c gán trong Inspector
- [ ] LoadingIcon không ph?i là Image component
- [ ] Script LoadingUIManager có l?i

**Gi?i pháp:**
```
1. Check LoadingUIManager Inspector:
   ? Loading Icon field có ???c gán?
   ? Là component Image không?

2. Check code Update():
   ? isLoading = true?
   ? loadingIcon != null?

3. Th? hardcode xoay trong Update:
   if (loadingIcon != null)
       loadingIcon.transform.Rotate(0, 0, -5);

4. Ki?m tra pivot point c?a icon:
   ? Ph?i là center (0.5, 0.5)
```

---

### **Problem: Icon xoay nh?ng text không ??i**

**Nguyên nhân:**
- [ ] LoadingText không ???c gán trong Inspector
- [ ] Text component không ???c update

**Gi?i pháp:**
```
1. Check LoadingUIManager Inspector:
   ? Loading Text field có ???c gán?

2. Check text trong ShowLoading():
   ? loadingText.text = ... ???c g?i?

3. Test b?ng tay:
   ? Gán text trong Inspector
   ? Check console
```

---

### **Problem: Loading Panel không ?n khi opponent joined**

**Nguyên nhân:**
- [ ] GameUIManager.OnOpponentFound() không ???c g?i
- [ ] LoadingUIManager không ???c gán trong GameUIManager

**Gi?i pháp:**
```
1. Check NetworkedLauncher:
   ? OnSceneLoadDone() ???c g?i?
   ? Console có log: "OnSceneLoadDone"?

2. Check GameUIManager.OnOpponentFound():
   ? ???c g?i?
   ? Console log: "[GameUIManager] OnOpponentFound called"?

3. Check LoadingUIManager.HideLoading():
   ? ???c g?i?
   ? Console log: "[LoadingUIManager] Loading panel hidden"?

4. N?u không ???c g?i:
   ? Ki?m tra network connection
   ? Ki?m tra callbacks
```

---

## ?? Performance Tips

1. **Rotation Speed:** 
   - 360°/giây là bình th??ng (có th? t?ng xu?ng 180°-540°)
   - ?i?u ch?nh trong `LoadingUIManager.cs`: `rotationSpeed = 360f;`

2. **Panel Scale:**
   - Nh? h?n ? Nhanh h?n
   - L?n h?n ? Nhìn rõ h?n
   - Khuy?n ngh?: ~300x200

3. **Icon Resolution:**
   - ?? phân gi?i cao (1024x1024) ? Ch?t l??ng cao
   - ?? phân gi?i th?p (128x128) ? Nhanh h?n

---

## ?? Code Summary

### **LoadingUIManager.cs**
```csharp
public class LoadingUIManager : MonoBehaviour
{
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Image loadingIcon;
    [SerializeField] private TextMeshProUGUI loadingText;
    
    private float rotationSpeed = 360f;
    private bool isLoading = false;

    public void ShowLoading(bool isHost) { ... }
    public void HideLoading() { ... }
    public bool IsLoading() => isLoading;
}
```

### **MenuUIManager.cs** (Updated)
```csharp
public void OnHostClick()
{
    loadingUIManager.ShowLoading(isHost: true);
    networkLauncher.StartAsHost();
}

public void OnClientClick()
{
    loadingUIManager.ShowLoading(isHost: false);
    networkLauncher.StartAsClient();
}
```

### **GameUIManager.cs** (Updated)
```csharp
public void OnOpponentFound()
{
    loadingUIManager.HideLoading();
    // ... rest of code
}
```

---

## ? Checklist Setup Final

- [ ] T?o LoadingPanel (Panel) trong Canvas
- [ ] T?o LoadingIcon (Image) trong LoadingPanel
- [ ] T?o LoadingText (TextMeshPro) trong LoadingPanel
- [ ] Thêm LoadingUIManager component vào GameObject
- [ ] Gán Loading Panel vào LoadingUIManager Inspector
- [ ] Gán Loading Icon vào LoadingUIManager Inspector
- [ ] Gán Loading Text vào LoadingUIManager Inspector
- [ ] Gán LoadingUIManager vào MenuUIManager (Startup Scene)
- [ ] Gán LoadingUIManager vào GameUIManager (Game Scene)
- [ ] Test Host: Click "T?o Phòng" ? Loading Panel xu?t hi?n
- [ ] Test Client: Click "Vào Phòng" ? Loading Panel xu?t hi?n
- [ ] Test Opponent Join: Loading Panel ?n t? ??ng
- [ ] Test Icon Rotation: Icon xoay m??t
- [ ] Check Console: Không có warning ho?c error

---

## ?? Next Steps

1. **Setup UI theo guide này**
2. **Test theo Testing Checklist**
3. **N?u có l?i, xem Troubleshooting**
4. **?i?u ch?nh appearance n?u c?n**
5. **Commit code vào Git**

---

**Phiên b?n:** 1.0 | **Ngày c?p nh?t:** January 2025 | **Tr?ng thái:** ? Complete
