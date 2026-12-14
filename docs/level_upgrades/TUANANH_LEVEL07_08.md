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
* **Câu đố nhiều bước Gió + Băng:** Bổ sung hành lang phụ trên cao kết hợp hộp Gió (`Rune.Wind`), vùng luồng khí đẩy ngang, mặt sàn trượt băng ma sát thấp (`friction = 0.03f`) và hộp Băng (`Rune.Frost`).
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

Dọn quái ở phòng đầu của mỗi màn để rương thưởng hiện ra. Mở cổng riêng của từng hành lang theo các bước dưới đây.

### 3.1. Level 07 — Đền Chìm
1. **Lên hành lang phụ:** Từ khu vực khởi đầu của phòng đầu tiên, leo thang dây `Thang lên hành lang Gió - Băng` lên bệ cao.
2. **Giải câu đố Gió + Băng:**
   * Đẩy **Hộp Gió (`Rune.Wind`)** vào đúng **Ấn Gió** để ấn đổi màu xanh ngọc và kích hoạt luồng khí phía trước.
   * Để **Hộp Băng (`Rune.Frost`)** ở vị trí ban đầu. Gió sẽ đẩy hộp trượt và dừng trên **Ấn Băng**. Cả hai hộp phải ở đúng ấn khi kích hoạt.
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

## 6. Kiểm thử tích hợp ngày 14/12/2026

Đã chạy trên bản sao riêng của nhánh `feature/ha-level-01-02` bằng Unity 6000.6.2f1. Bản thử dùng vùng PlayerPrefs riêng. Mã thử tạm và tên sản phẩm dùng cho QA được loại bỏ trước khi build.

| Phạm vi | Kết quả quan sát |
| --- | --- |
| Tài nguyên | RC3 Active Asset check đạt. Kiểm tra RC6 xác nhận 2.280 sprite tư thế và 5.700 GUID duy nhất. Thiếu hai ZIP lịch sử để so sánh với RC5. |
| Preview và Play Mode | Cả 10 màn qua kiểm tra Schematic, Visual và DungeonAuditRunner. Kiểm tra số hộp đã tính thêm hai hộp phụ ở Level07 và một ở Level08. |
| Level07 | Hộp Băng riêng lẻ không kích hoạt bệ. Sau khi đặt Gió lên ấn, vật lý đẩy Băng từ X 10,60 tới 15,90, dừng gần tâm ấn X 16,05. Cả hai bệ di chuyển, gương mở cổng, rương thưởng đúng 75 vàng một lần. Đã thử đặt lại cả hai hộp và nhặt tinh thể. |
| Level08 | Hộp Ánh sáng và gương mở khóa chuỗi, vùng tối chuyển sang trạng thái sáng. Chạm sai thứ tự không mở cửa. I → II → III mở cửa, rương thưởng 100 vàng một lần. Đã thử đặt lại hộp và nhặt lõi. |
| Boss và FX | Cả hai bộ điều khiển dùng `IsBoss`, `HP` và `MaxHP`. Đã thử pha II, III và cảnh báo bằng cách đặt máu và bộ đếm trong bài thử. Hai tinh thể và hai bệ né xuất hiện đúng màn. Cả hai màn có hạt đang phát với vật liệu URP. |
| Nạp lại | Mỗi màn 07 và 08 có đúng một Player, một DungeonRun và một hệ hạt môi trường sau khi nạp lại. Cổng phụ trở về trạng thái đóng. |
| Windows x64 | Unity build thành công. Báo cáo có cả ba prefab FX. Tệp chạy khởi tạo Direct3D 11, vật lý và đầu vào trong lần thử ẩn. ZIP gồm 200 tệp, qua kiểm tra CRC và có 11 scene. Chưa chơi trực tiếp trên bản Windows. |

Bài thử Play Mode có 33 kiểm tra đạt, gồm kết quả kiểm tra khởi tạo 10 màn. Bài thử đặt nhân vật và hộp vào một số vị trí để kiểm tra tương tác. Chưa chơi thủ công trọn tuyến, đánh bại boss hoặc đánh giá độ khó nhảy đôi. Nhật ký batch có ngoại lệ khi UnityEditor.Search lập chỉ mục và lỗi kết nối dịch vụ đám mây Unity. Các lỗi này được tách khỏi kết quả gameplay.

### Chạy lại trong Unity

1. Chọn **Tools → Box Pusher Dungeon → Validate Level Preview**.
2. Dừng Play Mode rồi chọn **Tools → Box Pusher Dungeon → Run All-Chamber Spawn Audit**. Công cụ tự vào Play Mode. Kiểm tra thông báo hoàn thành 10 màn trong Console.
3. Mở Level07 và Level08, làm theo mục 3. Kiểm tra thêm việc leo lên từ sảnh, nhảy giữa bệ, phá hai tinh thể, chiến đấu và chuyển sang màn kế tiếp bằng điều khiển thật.
