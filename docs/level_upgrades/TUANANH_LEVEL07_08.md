# Tài Liệu Nâng Cấp Level 07 & Level 08 — Box Pusher Adventure

| Thông tin | Chi tiết |
| :--- | :--- |
| **Người thực hiện** | Tuấn Anh |
| **Phạm vi màn chơi** | Level 07 — Đền Chìm (`levelIndex = 6`) & Level 08 — Hầm Mộ Đỏ (`levelIndex = 7`) |
| **Kiến trúc tích hợp** | Mở rộng cộng thêm (Additive) qua `partial class DungeonFactory` |
| **Ngày cập nhật** | 30/11/2026 |

---

## 1. Nội dung nâng cấp

Toàn bộ nâng cấp được thiết kế độc lập theo hướng cộng thêm vào các tầng hành lang phụ và lớp hiệu ứng đấu trường, **bảo toàn nguyên vẹn trình tự giải đố chính, cơ chế hộp gốc và điều kiện thắng cốt lõi** của cả hai màn chơi.

### 1.1. Level 07 — Đền Chìm (`Level07`)
* **Bảo toàn cốt lõi:** Giữ nguyên chuỗi ấn cổ ngữ chính và cấu trúc phá giáp/hạ gục **Nữ hoàng Băng**.
* **Câu đố nhiều bước Gió + Băng:** Bổ sung hành lang phụ trên cao kết hợp hộp Gió (`Rune.Storm`), vùng luồng khí đẩy ngang, mặt sàn trượt băng ma sát thấp (`friction = 0.03f`) và hộp Băng (`Rune.Frost`).
* **Thử thách nhảy đôi kết hợp địa hình di chuyển:** Bổ sung 2 bệ di chuyển (1 bệ trượt ngang, 1 bệ nâng dọc) kết hợp gờ cao trung gian chỉ mở sau khi hoàn tất câu đố Gió + Băng.
* **Khu vực bí mật với gương phụ:** Thêm cơ chế xoay gương phản chiếu ánh sáng vào bộ thu để mở cổng tường ẩn phía cuối hành lang.
* **Rương vật phẩm thưởng tùy chọn:** Đặt rương huyền thoại (`V11ChestLegend`, +75 vàng vào `run.BonusChests`) cùng vật phẩm tùy chọn **Tinh thể Hộ Giáp Băng** tạo hào quang bảo vệ quanh người chơi.
* **Nâng cấp trận Nữ hoàng Băng:** Thêm chuỗi tín hiệu chuyển pha (Pha II ở 65% HP, Pha III ở 30% HP), cảnh báo vùng nguy hiểm tương phản cao và thử thách phụ phá 2 Tinh thể Cộng Hưởng trong đấu trường.

### 1.2. Level 08 — Hầm Mộ Đỏ (`Level08`)
* **Bảo toàn cốt lõi:** Giữ nguyên cơ chế hộp Ánh sáng gốc và điều kiện chiến thắng trận **Kỵ sĩ Bóng tối**.
* **Khu vực tối có thể chiếu sáng độc lập:** Xây dựng component `Level08DarknessZone` phủ màn tối (`Order in Layer = 13`) lên hành lang phụ; màn tối tự giãn dần khi đưa hộp Ánh sáng có hào quang (`Order = 14`) vào vùng tối và tan hoàn toàn khi giải xong câu đố ánh sáng.
* **Câu đố phối hợp hộp Ánh sáng và gương:** Đưa hộp Ánh sáng vào bệ tụ sáng để cấp nguồn tia sáng, sau đó xoay gương hướng tia trúng tinh thể thu sáng.
* **Chuỗi giải đố nhiều công tắc phụ thuộc:** Bổ sung chuỗi 3 **Huyết Ấn** (`I → II → III`) buộc kích hoạt đúng thứ tự, trong đó Huyết Ấn I chỉ mở khóa sau khi hoàn thành câu đố hộp Ánh sáng + gương và Huyết Ấn II nằm trên bệ cao.
* **Phòng bí mật chứa vật phẩm hiếm:** Cổng phòng bí mật mở khi hoàn tất cả 3 Huyết Ấn, chứa rương `V11ChestLegend` (+100 vàng) và vật phẩm hiếm **Lõi Huyết Quang**.
* **Nâng cấp trận Kỵ sĩ Bóng tối:** Cải thiện tín hiệu chuyển pha và cảnh báo đòn **Trụ Huyết Ảnh**, thêm chuyển đổi môi trường theo pha (**Huyết Nguyệt** ở Pha II, **Nhật Thực Đỏ** ở Pha III) kèm 2 bệ né trên cao, và cân bằng thời gian báo trước để người chơi đủ thời gian phản ứng.

---

## 2. Sơ đồ và mô tả câu đố

### 2.1. Sơ đồ hành lang phụ Level 07 — Đền Chìm

```text
[Sảnh chính Level 07]
       │
       ▼ (Leo thang dây RC2Vine lên tầng cao L7GalleryBaseY = 4.65)
┌─────────────────────────────────────────────────────────────────────────┐
│ 1. CÂU ĐỐ GIÓ + BĂNG (Level07WindIcePuzzle)                             │
│    [Hộp Gió] ──đẩy──▶ (Ấn Gió) ══bật══▶ [Luồng khí đẩy + Sàn trượt băng]│
│                                                  │                      │
│                                            đẩy [Hộp Băng]               │
│                                                  ▼                      │
│                                              (Ấn Băng)                  │
└──────────────────────────────────────────────────┬──────────────────────┘
                                                   │ Kích hoạt 2 bệ di chuyển
                                                   ▼
┌─────────────────────────────────────────────────────────────────────────┐
│ 2. NHẢY ĐÔI + ĐỊA HÌNH DI CHUYỂN (Level07MovingPlatform)                │
│    [Bệ trượt ngang] ──nhảy đôi──▶ [Gờ cao giữa] ──nhảy đôi──▶ [Bệ nâng] │
└──────────────────────────────────────────────────┬──────────────────────┘
                                                   │ Nhảy sang khu trên cao
                                                   ▼
┌─────────────────────────────────────────────────────────────────────────┐
│ 3 & 4. KHU BÍ MẬT & RƯƠNG THƯỞNG (Level07SecretMirror)                  │
│    [Gương bí mật] ──xoay (nấc 2)──▶ [Bộ thu sáng] ──mở──▶ [Cổng ẩn]     │
│                                                              │          │
│                                                              ▼          │
│                                        [Rương +75G] + [Tinh thể Hộ Giáp]│
└─────────────────────────────────────────────────────────────────────────┘
```

### 2.2. Sơ đồ hành lang tối Level 08 — Hầm Mộ Đỏ

```text
[Sảnh chính Level 08]
       │
       ▼ (Leo thang dây RC2Vine lên hành lang tối L8GalleryBaseY = 4.75)
╔═════════════════════════════════════════════════════════════════════════╗
║ KHU VỰC TỐI ĐỘC LẬP (Level08DarknessZone — Màn tối alpha 0.84 -> 0.08)  ║
║                                                                         ║
║ 1 & 2. HỘP ÁNH SÁNG + GƯƠNG (Level08LightMirrorPuzzle)                  ║
║    [Hộp Ánh sáng (Hào quang)] ──đẩy──▶ (Bệ tụ sáng)                     ║
║                                            │ Cấp nguồn tia sáng         ║
║                                            ▼                            ║
║                                    [Gương phản chiếu]                   ║
║                                            │ Xoay khớp góc (nấc 2)      ║
║                                            ▼                            ║
║                                    [Tinh thể thu sáng]                  ║
║                                            │ Xua tan bóng tối + Mở khóa ║
║                                            ▼                            ║
║ 3. CHUỖI CÔNG TẮC PHỤ THUỘC (Level08SwitchChain)                        ║
║    [Huyết Ấn I (Thấp)] ──▶ [Huyết Ấn II (Bệ cao)] ──▶ [Huyết Ấn III]    ║
╚═══════════════════════════════════════════════════════════════╤═════════╝
                                                                │ Mở cổng ẩn
                                                                ▼
                                  ┌───────────────────────────────────────┐
                                  │ 4. PHÒNG BÍ MẬT                       │
                                  │    [Rương +100G] + [Lõi Huyết Quang]  │
                                  └───────────────────────────────────────┘
```

---

## 3. Cách giải từng thử thách

### 3.1. Level 07 — Đền Chìm
1. **Lên hành lang phụ:** Từ khu vực khởi đầu của phòng đầu tiên, leo thang dây `Thang lên hành lang Gió - Băng` lên bệ cao.
2. **Giải câu đố Gió + Băng:**
   * Đẩy **Hộp Gió (`Rune.Storm`)** vào đúng **Ấn Gió** để ấn đổi màu xanh ngọc và kích hoạt luồng khí phía trước.
   * Đẩy **Hộp Băng (`Rune.Frost`)** vào vùng luồng khí trên đoạn sàn trượt băng ma sát thấp; lực gió sẽ đẩy hộp Băng trượt thẳng vào **Ấn Băng**.
   * Khi thông báo mở cơ quan hiện lên, cả 2 bệ di chuyển phía bên phải sẽ bắt đầu hoạt động.
3. **Vượt thử thách nhảy đôi + địa hình di chuyển:**
   * Canh nhịp bước lên **Bệ trượt ngang**, dùng **nhảy đôi** để lên **Gờ cao trung gian**.
   * Tiếp tục căn nhịp **Bệ nâng dọc** ở vị trí thuận lợi rồi nhảy đôi lên sàn khu vực bí mật.
4. **Mở khu bí mật và nhận thưởng tùy chọn:**
   * Tiến lại chạm **Gương bí mật** 2 lần (cách nhau ~0.85s) để tia sáng xoay đúng vào **Bộ thu ánh sáng**.
   * Cổng ẩn tự tắt va chạm và mờ đi; đi vào mở rương `V11ChestLegend` (+75 vàng) và chạm **Tinh thể Hộ Giáp Băng** để nhận hiệu ứng hào quang tùy chọn.
5. **Hoàn thành thử thách phụ trong đấu trường Nữ hoàng Băng:**
   * Khi boss xuống dưới 65% HP (Pha II), 2 **Tinh thể Cộng Hưởng** xuất hiện trên 2 bệ cao hai bên đấu trường.
   * Nhảy lên phá cả 2 tinh thể để tạm ngưng toàn bộ vùng nguy hiểm trong **10 giây** (có thể bỏ qua và vẫn hạ boss bình thường).

### 3.2. Level 08 — Hầm Mộ Đỏ
1. **Tiến vào khu vực tối:** Leo thang dây `Thang lên Hầm Tối Đỏ` lên hành lang trên cao. Sử dụng **Hộp Ánh sáng** có sẵn hào quang phát sáng để soi đường và làm dịu độ tối xung quanh.
2. **Giải câu đố Hộp Ánh sáng + Gương:**
   * Đẩy **Hộp Ánh sáng** lên **Bệ tụ sáng** để cấp nguồn cho hệ thống tia sáng.
   * Chạm **Gương phản chiếu** 2 lần (mỗi lần cách nhau ~0.8s) để điều chỉnh tia sáng bắn trúng **Tinh thể thu sáng**.
   * Khi thành công, màn tối tan vĩnh viễn (`alpha = 0.08`), hai đuốc cộng hưởng sáng lên và mở khóa chuỗi công tắc.
3. **Giải chuỗi 3 công tắc phụ thuộc:**
   * Quan sát màu đèn: **Xám** (đang khóa), **Vàng cam nhấp nháy** (công tắc cần bật kế tiếp), **Xanh ngọc** (đã bật).
   * Kích hoạt lần lượt: **Huyết Ấn I** (sàn chính) → nhảy lên bệ cao chạm **Huyết Ấn II** → xuống sàn chạm **Huyết Ấn III**. Nếu chạm sai thứ tự, hệ thống hiện thông báo nhắc công tắc cần kích hoạt trước.
4. **Nhận vật phẩm hiếm trong phòng bí mật:**
   * Sau khi bật Huyết Ấn III, cổng phòng bí mật mở ra. Đi vào mở rương `V11ChestLegend` (+100 vàng) và nhặt **Lõi Huyết Quang**.

---

## 4. Các thay đổi trong trận Boss

### 4.1. Level 07 — Trận Nữ hoàng Băng (`Level07IceQueenEnhancer`)

| Hạng mục | Chi tiết thay đổi |
| :--- | :--- |
| **Ngưỡng chuyển pha** | **Pha II:** HP ≤ 65% · **Pha III:** HP ≤ 30% (đọc chỉ số máu an toàn từ `DungeonEnemy`, không sửa logic cốt lõi). |
| **Tín hiệu chuyển pha** | Hit-stop nhẹ (`Time.timeScale = 0.25f` trong `0.18s`), vòng sóng băng tỏa tròn (`Order = 12`), rung nhẹ camera trong `0.45s` và hiện dải thông báo `Level07ToastUI`. |
| **Cảnh báo vùng nguy hiểm** | Xuất hiện định kỳ từ Pha II (`3.8s`/lần, Pha III `2.6s`/lần). Hiển thị khung đỏ san hô (`Order = 9`) + lõi cam nạp dần trong **`0.85s`** + đèn báo phía trên trước khi gai băng (`DHazardIce`) trồi lên và đẩy lùi nếu người chơi đứng trong vùng. |
| **Thử thách phụ đấu trường** | Triệu hồi 2 **Tinh thể Cộng Hưởng** (`Level07ArenaCrystal`) trên 2 bệ cao hai bên khi vào Pha II. Phá đủ 2 tinh thể giúp tạm ngưng vùng nguy hiểm trong **10 giây**. Không thay đổi điều kiện thắng cốt lõi. |

### 4.2. Level 08 — Trận Kỵ sĩ Bóng tối (`Level08DarkKnightEnhancer`)

| Hạng mục | Chi tiết thay đổi |
| :--- | :--- |
| **Ngưỡng chuyển pha** | **Pha II:** HP ≤ 65% · **Pha III:** HP ≤ 30%. |
| **Tín hiệu chuyển pha & cảnh báo đòn** | Hit-stop (`Time.timeScale = 0.28f` trong `0.16s`), sóng xung kích, rung camera, thông báo `Level08BannerUI`. Đòn **Trụ Huyết Ảnh** có đồng thời thanh nạp sàn vàng-đỏ (`Order = 9..10`) và cột sáng dọc báo trước từ xa trước khi trụ `DHazardBlood` bùng nổ. |
| **Thay đổi môi trường theo pha** | **Pha II (Huyết Nguyệt):** Phủ lớp khí quyển đỏ đậm (`Order = -14`), thắp sáng 2 đài lửa đấu trường và kích hoạt **2 bệ né một chiều trên cao** (`Bệ né Pha II`) mà không ảnh hưởng collider hay AI gốc.<br>**Pha III (Nhật Thực Đỏ):** Chuyển tông nền sang đỏ tím thẫm, tăng độ sáng 2 đài lửa để giữ tương phản sắc nét. |
| **Cân bằng độ khó & thời gian phản ứng** | Thời gian báo trước **1.15s** (chu kỳ **4.4s**) ở Pha II và **0.95s** (chu kỳ **3.4s**) ở Pha III; vị trí đòn giới hạn trong biên đấu trường và chỉ gây lực đẩy vừa phải khi trúng tâm trụ để người chơi đủ thời gian quan sát và né tránh. |

---

## 5. File đã sửa và thêm mới

| Đường dẫn tệp | Trạng thái | Mô tả thay đổi |
| :--- | :--- | :--- |
| `Assets/Scripts/DungeonFactory.cs` | **Đã sửa** | Thêm duy nhất 1 dòng điều hướng `if (level == 6 \|\| level == 7) BuildLevel78FX(cam);` sau `BuildWorld20(cam);` trong hàm `Build()`. |
| `Assets/Scripts/DungeonFactory.Level78FX.cs` | **Thêm mới** | Điều phối FX cho Level 07 & 08 và chứa toàn bộ logic nâng cấp Level 07 (`Level07WindIcePuzzle`, `Level07MovingPlatform`, `Level07SecretMirror`, `Level07OptionalRelic`, `Level07IceQueenEnhancer`, `Level07ArenaCrystal`, `Level07ToastUI`). |
| `Assets/Scripts/DungeonFactory.Level08Upgrade.cs` | **Thêm mới** | Chứa toàn bộ logic nâng cấp Level 08 (`Level08DarknessZone`, `Level08LightMirrorPuzzle`, `Level08SwitchChain`, `Level08RareRelic`, `Level08DarkKnightEnhancer`, `Level08BannerUI`). |
| `Assets/Resources/Level07_08_FX/` | **Thêm mới** | Thư mục chứa các Prefab hiệu ứng Particle/cảnh báo riêng (`FX_Level07_Ambience`, `FX_Level08_Ambience`, `FX_DangerZone`) kèm tệp `.meta`. |
| `docs/level_upgrades/TUANANH_LEVEL07_08.md` | **Thêm mới** | Tài liệu đặc tả nâng cấp, sơ đồ, hướng dẫn giải, thông số boss và báo cáo kiểm thử cho Level 07 & 08. |

> **Ghi chú gộp GitHub:** Các tệp Scene (`Assets/Scenes/*`), `ProjectSettings/*`, `DungeonRun.cs` và `DungeonEnemy.cs` được giữ nguyên trên nhánh chính của nhóm nhằm tránh xóa nhầm 8 màn khác hoặc gây xung đột khi merge.

---

## 6. Kết quả kiểm thử và vấn đề còn lại

### 6.1. Bảng kiểm thử (QA Checklist)

| Hạng mục kiểm thử | Màn | Trạng thái | Ghi chú |
| :--- | :--- | :---: | :--- |
| Biên dịch sạch, không lỗi Console khi mở `Level07` và `Level08` | 07 & 08 | `[x]` | Đã tách project test riêng và chạy Play Mode thành công. |
| Câu đố Gió + Băng kích hoạt bệ di chuyển & nhảy đôi | 07 | `[ ]` | Cần kiểm tra trực tiếp cảm giác ma sát sàn băng và khoảng nhảy đôi trên địa hình thực tế. |
| Xoay gương mở khu bí mật, nhận rương + Tinh thể Hộ Giáp | 07 | `[ ]` | Kiểm tra không bị chồng va chạm với `BuildWorld20`. |
| Tín hiệu chuyển pha Nữ hoàng Băng, vùng nguy hiểm, phá 2 Tinh thể | 07 | `[ ]` | Kiểm tra kích hoạt đúng mốc 65% / 30% HP và điều kiện thắng gốc không bị ảnh hưởng. |
| Khu vực tối giãn sáng theo Hộp Ánh sáng & tan khi giải xong gương | 08 | `[ ]` | Kiểm tra độ dễ nhìn của hộp và nền trong bóng tối (`alpha = 0.84`). |
| Chuỗi 3 Huyết Ấn phụ thuộc (chặn bật sai thứ tự) & mở phòng bí mật | 08 | `[ ]` | Kiểm tra tương tác ở cả 3 công tắc và phần thưởng Lõi Huyết Quang. |
| Đổi môi trường Huyết Nguyệt / Nhật Thực Đỏ & cảnh báo Trụ Huyết Ảnh | 08 | `[ ]` | Kiểm tra thời gian phản ứng `1.15s / 0.95s` và 2 bệ né Pha II. |
| Kiểm thử gộp trên repo chung đầy đủ 10 màn | Toàn dự án | `[ ]` | Thực hiện sau khi copy các file nâng cấp sang nhánh `feature/level-7-8-fx` trên repo nhóm. |

### 6.2. Vấn đề còn lại và hướng tinh chỉnh tiếp theo
1. **Căn chỉnh tọa độ theo địa hình thực tế của `BuildWorld20`:** Hai hành lang phụ hiện đặt ở cao độ `L7GalleryBaseY = 4.65f` và `L8GalleryBaseY = 4.75f`. Nếu khi chạy thử thấy chạm trần hoặc giao với bệ sẵn có của `BuildWorld20`, cần tinh chỉnh lại các hằng số `L7GalleryOffsetX / L7GalleryBaseY` và `L8GalleryOffsetX / L8GalleryBaseY` ở đầu hai tệp nâng cấp.
2. **Xác nhận tên biến máu của `DungeonEnemy`:** Bộ giám sát pha boss hiện đọc tỉ lệ máu qua Reflection (tìm `hp`, `health`, `currentHp`, `maxHp`, `maxHealth`) để đảm bảo không lỗi biên dịch. Nếu `DungeonEnemy` dùng tên trường khác khiến boss chưa tự kích hoạt Pha II/III khi tụt máu, cần cập nhật chính xác tên trường máu vào hàm `ReadHpRatioSafe`.
3. **Đồng bộ tài nguyên Sprite & Prefab tùy biến:** Kiểm tra hiển thị của `DHazardIce`, `DHazardBlood` và các Prefab trong `Assets/Resources/Level07_08_FX/`; bổ sung thêm hiệu ứng hạt (Particle) và âm thanh (SFX) riêng khi chuyển pha boss để tăng độ hoàn thiện trước khi gửi Pull Request.
4. **Kiểm thử hồi quy sau khi merge:** Đảm bảo không đẩy nhầm thư mục bản tách đã xóa 8 Scene lên GitHub; sau khi merge cần chạy lại ít nhất `MainMenu`, `Level01`, `Level07`, `Level08` và `Level09` để xác nhận không ảnh hưởng tiến trình 10 màn của cả nhóm.