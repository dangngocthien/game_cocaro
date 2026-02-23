# Camera Zoom & Pan Guide

## 🎥 Tính Năng

Hệ thống camera cho phép bạn **zoom vào/ra** và **di chuyển** bàn cờ để nhìn chi tiết các nước đi.

---

## ⌨️ Các Phím Điều Khiển

### Zoom
| Phím | Tác Dụng | Ghi Chú |
|------|---------|--------|
| **Scroll Wheel ⬆️** | Zoom in | Nhìn chi tiết hơn |
| **Scroll Wheel ⬇️** | Zoom out | Nhìn toàn bộ bàn cờ |
| **+/= Key** (giữ) | Zoom in mượt | Tốc độ có thể điều chỉnh |
| **- Key** (giữ) | Zoom out mượt | Để xem rộng hơn |

### Di Chuyển (Pan)
| Phím | Tác Dụng | Ghi Chú |
|------|---------|--------|
| **Chuột phải + Drag** | Di chuyển camera | Giống Google Maps |

### Khác
| Phím | Tác Dụng | Ghi Chú |
|------|---------|--------|
| **R** | Reset camera | Về tâm bàn cờ (9.5, 9.5) |

---

## 🎛️ Cài Đặt Tuỳ Chỉnh

File: `CameraZoomController.cs`

```csharp
[SerializeField] private float minZoom = 5f;      // Zoom out tối đa (nhìn toàn bộ)
[SerializeField] private float maxZoom = 15f;     // Zoom in tối đa (nhìn chi tiết)
[SerializeField] private float zoomSpeed = 2f;    // Tốc độ zoom (scroll/phím)
[SerializeField] private float panSpeed = 0.1f;   // Tốc độ di chuyển camera
```

### Điều Chỉnh
- **minZoom = 5** → Camera xa, nhìn toàn 19x19 board
- **maxZoom = 15** → Camera gần, detail view
- **zoomSpeed = 2** → Tăng để zoom nhanh hơn
- **panSpeed = 0.1** → Tăng để drag nhanh hơn

---

## 📊 Zoom Level Reference

| Zoom Level | Hiển Thị | Dùng Cho |
|-----------|---------|----------|
| **5** (min) | Toàn bộ 19x19 board | Nhìn overview, lên kế hoạch |
| **7-8** | Khoảng 13x13 ô | Balanced view |
| **10** | Khoảng 9x9 ô | Chơi thoải mái |
| **15** (max) | Khoảng 6x6 ô | Chi tiết, nhìn rõ symbol |

---

## 🎮 Ví Dụ Sử Dụng

### Scenario 1: Nhìn Toàn Bộ Bàn Cờ
1. Nhấn **Scroll Wheel ⬇️** nhiều lần
2. Zoom ra đến level 5 (xem `ZoomInfoUI` hiển thị ~0%)
3. Nhìn toàn bộ tình hình game

### Scenario 2: Đánh Chi Tiết
1. Nhấn **Scroll Wheel ⬆️** để zoom in
2. Nhấn **Chuột phải + drag** để di chuyển đến vị trí muốn đánh
3. Zoom mức 10-15 để nhìn rõ các symbol

### Scenario 3: Reset Nhanh
1. Bất kỳ lúc nào → Nhấn **R**
2. Camera quay về tâm bàn cờ (9.5, 9.5) với zoom 50%

---

## 📱 UI Display

File: `ZoomInfoUI.cs`

Trên màn hình hiển thị:
```
Zoom: 50%
Scroll or +/- to Zoom
Right Mouse Drag to Pan
R to Reset Camera
```

- **Zoom: XX%** → Mức zoom hiện tại (0% = toàn bộ, 100% = chi tiết)
- **Hướng dẫn** → Tự động hiện trên UI

---

## 🔧 Lắp Ráp trong Unity Editor

### Bước 1: Attach Script vào Main Camera
1. Select **Main Camera** trong Scene
2. Inspector → **Add Component** → `CameraZoomController`
3. Điều chỉnh:
   - Min Zoom: 5
   - Max Zoom: 15
   - Zoom Speed: 2
   - Pan Speed: 0.1

### Bước 2: Tạo Canvas cho Zoom Info (nếu chưa có)
1. Right-click Hierarchy → **UI** → **Panel - Text**
2. Đặt tên: `ZoomInfoUI`
3. Select → Add Component → `ZoomInfoUI`
4. [SerializeField] zoomInfoText → Drag chính Text component từ panel

### Bước 3: Kiểm Tra
- Play mode
- Cuộn chuột: Zoom in/out ✅
- Chuột phải + drag: Pan ✅
- Nhấn R: Reset ✅
- UI hiển thị zoom level ✅

---

## 🐛 Troubleshooting

| Vấn Đề | Nguyên Nhân | Giải Pháp |
|--------|-----------|----------|
| Zoom không hoạt động | Script chưa attach | Attach `CameraZoomController` vào Main Camera |
| Pan bị ngược | panSpeed âm | Kiểm tra panSpeed > 0 |
| UI zoom % không update | zoomInfoText null | Drag Text component vào field |
| R key không reset | Script NetworkGameManager lỗi | Kiểm tra `HandleCameraInput()` được gọi |

---

## 💡 Tips

1. **Combo zoom + pan** → Scroll để zoom, drag để di chuyển, R để reset
2. **Chơi tại vị trí quan trọng** → Zoom in 12-15, pan đến nơi cần chú ý
3. **Nước cuối game** → Zoom out để xem pattern chiến thắng
4. **Multiplayer tip** → Một player xem overview, một player xem detail

---

## 📝 Code Structure

```
CameraZoomController.cs
├── HandleMouseScroll() → Xử lý scroll wheel + +/- keys
├── HandlePanning() → Xử lý right-click drag
├── ResetCamera() → Quay về vị trí ban đầu
└── ZoomToPosition() → Zoom đến vị trí cụ thể

ZoomInfoUI.cs
├── UpdateZoomInfo() → Cập nhật % zoom + hướng dẫn
└── ShowNotification() → Thông báo tạm thời

NetworkGameManager.cs
├── HandleCameraInput() → Lắng nghe R key
└── Update() → Gọi HandleCameraInput()
```

---

**Enjoy your enhanced camera system! 🎉**
