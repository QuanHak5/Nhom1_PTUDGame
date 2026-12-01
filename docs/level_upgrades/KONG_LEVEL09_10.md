# BOX PUSHER ADVENTURE RC6 — KONG LEVEL 09–10

**Trạng thái:** bản nâng cấp mã nguồn candidate, chưa nghiệm thu Unity. Unity mục tiêu: 6000.6.2f1. Nền duy nhất: ZIP `BoxPusherAdventure_v1.0_RC6_Reference_Edition_Unity(1).zip` do người dùng cung cấp. Không clone, commit, push hay merge GitHub; ZIP không có `.git` (`git status --short` báo not a git repository). Không xác nhận đồng bộ với nhánh GitHub hiện hành. Mở bản này trong thư mục mới, sao lưu save trước khi thử nghiệm. Không chạy lại generator lịch sử.

## 1. Phân tích nền RC6

Đã đọc README.md, AGENTS.md, HUONG_DAN_VUOT_10_AI.md, docs/RC6_QA.md; xem Level09.unity và Level10.unity (`levelIndex` 8 và 9, `baked: 0`). `DemoScene.Awake` dùng `DungeonFactory.Build` → `BuildWorld20` → `BuildChamber20`. Scene chỉ là bootstrap; chỉnh runtime factory thay vì sửa scene YAML. `LevelCatalog` là catalog hình học của demo cổ, còn campaign dùng `DungeonDesign`, `DungeonFactory.World20`, `DungeonRun` cùng các partial.

RC6 có 2 phòng/màn. Level 09 có 5+5 Box thường và 1 Box Sét boss; Level 10 có 6+5 Box thường và 1 Box Từ tính boss. 21 Box thường + 2 Box boss được giữ nguyên. `DungeonSeal` yêu cầu đúng Box riêng, đúng nguyên tố, đã nạp, không bị khóa, đặt ổn định; `DungeonSealLink` phụ thuộc ấn trước; `DungeonMirror` mở khóa bằng tia phản xạ; `DungeonCage` yêu cầu chìa; `DungeonArrowReceiver` yêu cầu đúng vũ khí; `DungeonElementBarrier` giữ các phản ứng Lửa/Băng/Sét/Gió/Ánh sáng/Bóng tối/Từ tính tùy vị trí; `CrystalChargeStation` đặc thù các màn trước không bị sửa. Nạp Q với nguyên tố phù hợp, hoặc nhận năng lượng từ ấn nguồn theo RC6. Không thay đổi nguồn cung vũ khí/kỹ năng miễn phí.

`DungeonArenaGate` chỉ mở nếu `BossReady` (quái thường đã dọn và đủ ấn). Boss có giáp theo `DungeonBossPuzzle`; `DungeonEnemy.Hit` chặn sát thương khi giáp còn, chặn vượt ngưỡng HP pha. Cổng cuối phòng chỉ mở khi đủ ấn và toàn bộ quái/boss bị hạ. `DungeonRun.Win` yêu cầu cả hai phòng Open và người chơi tới đúng cổng. Save namespace `BPA.Dungeon.v012.` giữ nguyên, gồm tiến trình, vàng, vũ khí, kỹ năng, sao và record RC4. Không thay logic Level 01–08, prefab, scene, input, art/audio hay Unity settings.

## 2. Quy ước chơi và giải đố

Tọa độ dưới đây là **x/y tương đối theo phòng**, không phải toàn scene. B01…B11 là số Box của cả màn. R1–R4 là cần cũ được gắn thứ tự; A–D là cần mới, không phải tên gương A/B/C... Cần chỉ click khi đứng cạnh, đã dọn quái thường trong phòng, không giữ Box/đang thi triển; click sai thứ tự chỉ báo thiếu điều kiện, không khóa vĩnh viễn và không tốn tài nguyên. Với điều khiển cổ, dùng phím tương tác đã gán. Mỗi relay đã bật duy trì đến khi chơi lại ải. Ấn đã neo không reset bằng X. X phục hồi Box chưa neo về vị trí ban đầu nếu chỗ đó không bị chắn; dời người hoặc Box khác rồi thử lại nếu báo vướng. Có thể dùng menu Chơi lại để reset toàn màn. Checkpoint phòng 2 và đấu trường của RC6 giữ tiến trình puzzle khi hồi sinh.

- A/D di chuyển, W/S leo dây; E giữ đẩy/kéo; F nhấc/đặt; Q nạp; 1 Lửa, 2 Băng, 3 Sét; X reset (theo WASD mặc định, nếu đổi phím xem settings).
- Dùng đúng nguyên tố và đi qua cơ quan phản ứng trước khi đặt Box vào ấn. Dọn quái thường trước khi tương tác. Gương/cage/bia vũ khí, nguồn nạp và điều kiện riêng vẫn theo hướng dẫn RC6.
- Gợi ý 3 cấp cũ vẫn dùng được. Gợi ý relay mới hiển thị tên, điều kiện và tọa độ thế giới. Nhãn môi trường cạnh relay cung cấp thứ tự. Không có giới hạn thời gian bắt buộc giữa các bước mới.

## 3. Level 09 — Vực Ma Thuật

### Phòng 1: Mạch hội tụ 5 nguyên tố (rộng 50)

1. Dọn quái. Gạt lần lượt R1 (9.05, 2.8) → R2 (39.05, -1.35) → R3 (47, 3.4) → R4 (21.95, 2.5). Gương ở kho cao: từ trạng thái đầu A×4, B×1, C×5, D×2, E×6; nhìn đường tia thực tế nếu đã xoay. Nạp Sét, đưa B01 qua cột dẫn và neo ấn.
2. Dùng cung miễn phí đánh bia, nhận mở khóa liên kết B01. Nạp Lửa nếu chưa nạp, neo B02.
3. Leo hành lang cao y=2.5, bật **A — Bóng tối** tại (28.1, 2.5). A không sáng trước B02. Đưa B03 qua cơ quan chặn tia, neo ấn.
4. Xuống hầm, đưa B04 Từ tính qua chốt kim loại và neo ấn.
5. Bật **B — Gió** tại (39.4, 0); bắt buộc đã bật A và neo B04. Leo tầng cao y=3.4, đưa B05 qua cơ quan Gió và neo ấn. Cổng/cầu mở khi đủ 5 ấn và đã dọn quái.
6. Nhánh thưởng tùy chọn: quay lại x=14.6, theo dấu vàng leo dây lên gác cao y=4.4. Rương ở (16.7, 4.92), chỉ hiện sau B05 và dọn quái, thưởng **90 vàng + tối đa 20 mana**. Không cần rương để qua màn; leo xuống bằng S hoặc nhảy xuống an toàn. Không tạo vật phẩm trang bị mới.

| Box | Nguyên tố | Từ x → ấn x | y |
|---|---|---|---:|
| B01 | Sét | 13.35 → 17.90 | 0 |
| B02 | Lửa | 26.90 → 22.35 | 0 |
| B03 | Bóng tối | 22.35 → 26.90 | 2.5 |
| B04 | Từ tính | 33.35 → 37.90 | -1.35 |
| B05 | Gió | 41.35 → 45.90 | 3.4 |

### Phòng 2: Mạch tiến vào đấu trường (rộng 51 + 18)

1. Dọn quái, lấy chìa mở lồng B06, giải gương 5 nút theo số lượt như phòng 1; nạp Sét, neo B06.
2. Dùng cung đánh bia, neo B07 Lửa (năng lượng theo liên kết nếu có).
3. Bật **C — Băng** tại (29.2, 0), cần B07 đã neo; lấy chìa liên kết, mở lồng B08, đánh bia bằng **gậy phép (Staff)** miễn phí, nạp Băng rồi neo.
4. Neo B09 Đá ở tầng cao.
5. Bật **D — Gỗ** tại (40.3, 0), cần C và B09; neo B10 Gỗ. Cổng đấu trường vẫn kiểm tra toàn bộ 5 ấn và quái thường.

| Box | Nguyên tố | Từ x → ấn x | y |
|---|---|---|---:|
| B06 | Sét | 13.35 → 17.90 | 0 |
| B07 | Lửa | 22.35 → 26.90 | 2.2 |
| B08 | Băng | 31.35 → 35.90 | 0 |
| B09 | Đá | 35.90 → 31.35 | 3.5 |
| B10 | Gỗ | 42.35 → 46.90 | 0 |

### Vệ binh Sấm sét

- Pha 1: Box Sét nạp sẵn → ấn I rồi II, giữ ổn định 0.30 giây mỗi ấn. Khi giáp vỡ mới đánh.
- Pha 2: ở 1/2 HP, giáp tái tạo → ấn II rồi I. HUD hiện `PHA 2/2 • GIẢI ẤN` hoặc `GIÁP VỠ`; ấn hoàn tất chuyển xanh lục, mục tiêu mới sáng. Hiệu ứng chuyển pha, âm cảnh báo, 2.2 giây chờ trước đòn kế tiếp. Cảnh báo đòn đặc thù tối thiểu 1 giây (pattern 2) hoặc 1.15 giây (pattern 3). Không đổi HP hoặc sát thương boss.
- Cột sét môi trường tại x=58.5, giữa hai ấn đấu trường (x=56,61). Chỉ hoạt động khi pha 2 **đã phá giáp**, không tác động Box. Chu kỳ 7 giây: 5 giây an toàn, 1.35 giây báo vàng, 0.65 giây sét hoạt động; bề rộng 1.44 unit; tối đa một lần gọi Damage(1) mỗi chu kỳ, chịu invulnerability/dash cũ. Né sang hai bên; không có điều kiện bắt buộc phải đứng trong cột sét. Tắt sau khi hạ boss hoặc chưa đủ điều kiện.
- Hạ boss, đi qua cổng cuối tới vùng Exit; không chỉ đứng tại vị trí boss chết.

## 4. Level 10 — Thánh điện Hư Vô

Tên scene/`DungeonDesign` gốc vẫn là `Chúa Tể Hư Vô`; tài liệu và đoạn kết dùng Vua Cổ ngữ theo đề bài. Không đổi định danh. Mục tiêu tổng hợp kỹ năng đã học: hộp Đá nặng, nạp nguyên tố, cung/cơ quan vũ khí, cần gạt, gương, chìa/lồng, phản ứng, liên kết năng lượng, tầng cao, hầm, và ấn phá giáp boss.

### Phòng 1: Mạch cổng phân nhánh (rộng 51)

1. R1 (9.05, 2.7) → R2 (48.05, -1.35) → R3 (38, 3.4) → R4 (21.95, 2.3). Gương 6 nút từ trạng thái đầu: A×1, B×5, C×2, D×6, E×3, F×7. Đặt B01 Đá vào ấn.
2. Bắn bia bằng cung miễn phí, chờ liên kết B01, neo B02 Băng.
3. Bật **A — Từ tính** tại (28.1, 2.3) khi B01 và B02 đã neo. Đưa B03 qua cơ quan Từ tính, neo ấn. Không thể neo B04/B05 trước B03.
4. Hai nhánh song song: B04 Ánh sáng qua tinh thể ở sàn chính; B05 Gỗ trên tầng y=3.4. Thứ tự hai nhánh tùy ý.
5. Bật **B — Gió** tại (40.0, 0), chỉ sau A và cả B04/B05; xuống hầm đưa B06 Gió qua cơ quan, neo. Dọn quái để mở cổng/cầu. Đây là thay đổi từ phòng 1 không có thứ tự hoàn toàn của RC6.

| Box | Nguyên tố | Từ x → ấn x | y |
|---|---|---|---:|
| B01 | Đá | 13.35 → 17.90 | 0 |
| B02 | Băng | 26.90 → 22.35 | 0 |
| B03 | Từ tính | 22.35 → 26.90 | 2.3 |
| B04 | Ánh sáng | 32.35 → 36.90 | 0 |
| B05 | Gỗ | 32.35 → 36.90 | 3.4 |
| B06 | Gió | 42.35 → 46.90 | -1.35 |

### Phòng 2: Năm ấn phong ấn cuối (rộng 51 + 18)

1. Dọn quái, lấy chìa mở lồng B07; giải gương 6 nút như phòng 1. Nạp Lửa, neo B07.
2. Bắn bia bằng cung miễn phí, nạp Băng, neo B08.
3. Bật **C — Sét** tại (29.2, 0) sau B08; lấy chìa liên kết, mở lồng B09, đánh bia bằng **rìu (Axe)** miễn phí, nhận liên kết ấn trước, neo B09.
4. Neo B10 Đá ở tầng cao.
5. Bật **D — Bóng tối** tại (40.3, 0) sau C và B10. Xuống hầm đưa B11 qua cơ quan Bóng tối, neo; cửa đấu trường mở khi đủ ấn và quái thường.
6. Rương Cổ ngữ tùy chọn ở gác (16.7, 4.92), dây leo x=14.6, chỉ hiện sau B11 và dọn quái; **150 vàng + tối đa 20 mana**. Rương này nằm trước boss, có thể lấy để hỗ trợ trận cuối. Không phải điều kiện chiến thắng và không thêm trang bị mới.

| Box | Nguyên tố | Từ x → ấn x | y |
|---|---|---|---:|
| B07 | Lửa | 13.35 → 17.90 | 0 |
| B08 | Băng | 22.35 → 26.90 | 2.3 |
| B09 | Sét | 31.35 → 35.90 | 0 |
| B10 | Đá | 35.90 → 31.35 | 3.5 |
| B11 | Bóng tối | 42.35 → 46.90 | -1.35 |

### Vua Cổ ngữ — 3 pha và đoạn kết

- Pha 1: Box Từ tính nạp sẵn → ấn I, phá giáp rồi tấn công tới ngưỡng 2/3 HP.
- Pha 2: → ấn II, phá giáp rồi tấn công tới 1/3 HP.
- Pha 3: → I rồi II, lõi giữa sáng xanh, đứng gần và click lõi; tấn công khi giáp vỡ tới HP 0. Không cần mua phép, không cần thao tác đúng mili giây. Ấn giữ ổn định 0.30 giây. Phase HUD, màu xác nhận ấn, hiệu ứng chuyển pha và thời gian cảnh báo như Level 09. Giữ nguyên pattern/HP/damage cơ bản.
- Khi boss chết, thêm burst vàng + lam, thông báo tiến tới cổng cuối. Điều kiện Win gốc giữ nguyên: `Rooms.All(Open)` tương đương vòng lặp kiểm tra mọi phòng, Hero vào vùng Exit. Chưa đủ ấn/quái không thể thắng kể cả nếu vượt hình học cổng.
- Màn hình hoàn thành campaign riêng: lời kết, sao, điểm, thời gian chơi **riêng Level 10** (mm:ss), lượt Box, reset, vàng nhận, lượt ngã/gục, HP mất, kỷ lục lưu, nút menu và chơi lại. Kỷ lục dùng schema cũ, nên best cũ có thể thuộc layout RC6 trước nâng cấp. Không có đồng hồ toàn bộ 10 ải trong schema hiện tại; không giả lập số liệu đó. Challenge mode vẫn dùng màn hình và điều kiện gốc. Các par time/par moves cũ giữ nguyên; cần playtest lại độ công bằng của mục tiêu thời gian.

## 5. Kiến trúc và danh sách file

3 file mới (kèm .cs.meta với GUID mới duy nhất):
- `Assets/Scripts/DungeonFactory.Kong.cs`: xây mạch phụ, nhánh thưởng, gắn hazard theo màn/phòng.
- `Assets/Scripts/KongArenaHazard.cs`: cột sét có báo trước, chỉ Level09 P2 pha 2 đã phá giáp.
- `Assets/Scripts/DungeonRun.Kong.cs`: overlay đoạn kết campaign Level10.

9 file C# sửa:
- `DungeonFactory.World20.cs`: một hook `if(level==8||level==9)` sau khi tạo ấn; không sửa Plans20.
- `DungeonRelay.cs`: tiền điều kiện tùy chọn, thông báo sai thứ tự và xác nhận; hành vi cũ nếu chưa configure.
- `DungeonSeal.cs`: tiền điều kiện ấn tùy chọn, configure R1–R4, hint và VFX theo level.
- `DungeonRoom.cs`: phản hồi hoàn tất ấn cho 09–10; không đổi điều kiện BossReady/Open.
- `DungeonBossPuzzle.cs`: tín hiệu pha, màu xác nhận và hướng dẫn mạch hai ấn, chỉ 09–10.
- `DungeonEnemy.cs`: giãn báo đòn 2/3, chuyển pha ở 09–10, burst hạ boss 10.
- `DungeonRun.InventoryV07.cs`: HUD pha chỉ 09–10.
- `DungeonRun.cs`: gợi ý tiền điều kiện, hook ending chỉ Level10 campaign; Win/save/reset không đổi.
- `DungeonAuditRunner.cs`: số lượng relay dự kiến 8 ở Level09/10 (4 cũ + 4 mới), Level01–08 không đổi.

Tài liệu và kiểm tra:
- `HUONG_DAN_VUOT_10_AI.md`: dẫn tới hướng dẫn bổ sung tại mục 09/10.
- `docs/level_upgrades/KONG_LEVEL09_10.md`: tài liệu này.
- `docs/level_upgrades/KONG_STATIC_QA.txt`: log thực thi mô hình/kiểm tra tĩnh.
- `tools/check_kong_level09_10.py`: kiểm tra ZIP baseline, scope, GUID, cú pháp delimiter, nguồn/graph, mô hình gương/boss kế thừa. Chạy `python tools/check_kong_level09_10.py "đường/dẫn/RC6-gốc.zip"` (Pillow).

## 6. Kết quả QA thực hiện

| Hạng mục | Kết quả tại môi trường bàn giao |
|---|---|
| So sánh baseline | PASS: không xóa file; chỉ thay 9 C# + hướng dẫn; 3 C# mới và 3 meta; mọi meta/scene/prefab/asset/settings cũ giữ byte-for-byte |
| GUID | PASS: 5.662 GUID duy nhất, meta đầy đủ |
| Sprite sử dụng mới | PASS: các PNG tham chiếu kiểm tra mở được |
| C# | PASS lexical delimiter; **không phải compile** |
| Mạch phòng | PASS mô hình: 42 trạng thái có thể đạt, 164 chuyển sai bị từ chối, cả 4 phòng có đường tới đích, không bỏ qua relay bắt buộc trong mô hình |
| Gương | PASS mô hình kế thừa 11 mạch, 6 absorber; không thay gương |
| Boss | PASS mô hình kế thừa 11 pha của 5 boss; không thay số pha/logic ấn; chưa đấu thật |
| Reset và save | Kiểm tra source: hàm cũ không đổi, điều kiện neo/gate/Win vẫn có; **chưa test thao tác X/hồi sinh/save/reload** |
| Level 01–08 | Kiểm tra source scope và byte comparison; **chưa regression Play Mode** |
| Unity import, compile, Windows build | **NOT RUN** — không có Unity Editor/compiler tương ứng |
| `tools/validate_project.py` | FAIL do tham chiếu sprite legacy đã thiếu ở ZIP RC6 gốc (quan sát DHeroPSaber1.png); không sửa art ngoài phạm vi |
| `tools/check_rc6.py` đầy đủ | NOT RUN vì cần ZIP RC5 và retired scarf archive không có trong input; dùng kiểm tra mới và mô hình kế thừa |

## 7. Checklist nghiệm thu Unity trên máy nhóm

1. Giải nén full ZIP vào thư mục riêng, backup PlayerPrefs/save. Dùng Unity Hub → Add project → Unity 6000.6.2f1; chờ import, Console không có compile error. Chạy `KIEM_TRA_RC6.bat` theo tài liệu gốc. Nếu không có executable ở đường mặc định, truyền đường dẫn tới Unity.exe.
2. Chạy `Tools > Box Pusher Dungeon > Run All-Chamber Spawn Audit` theo RC6; kiểm tra 8 relay ở mỗi màn cuối, Box và quái đúng count. Đây là audit khởi tạo, không thay Play Mode full run.
3. Open Level09, Play; thử R2 trước R1 và B trước A: không sáng. Thử A khi B02 chưa neo. Giải theo hướng dẫn; test sai nguyên tố, không nạp, Box chưa qua reaction, gương sai, lồng chưa mở, vũ khí sai; ấn không được neo. Thử cả X khi chỗ spawn trống và bị chắn. Thử nhánh gác trước/sau đủ ấn; chỉ mở rương một lần, bỏ rương vẫn qua được.
4. Đấu Vệ binh: thử đánh khi có giáp, 2 pha đúng thứ tự, không skip ngưỡng HP; kiểm tra cảnh báo sét và vùng an toàn. Thử chết/hồi sinh ở checkpoint và X trong từng pha; test không kẹt Box boss. Hạ boss, đi cổng cuối.
5. Level10: thử B04/B05 trước B03; thử B khi mới có một trong B04/B05; hai thứ tự B04→B05 và B05→B04 đều hợp lệ. Thử C/D trước ấn nguồn; test đầy đủ cơ chế cũ ở cả hai phòng, rương Cổ ngữ tùy chọn.
6. Đấu boss cuối: I, II, I→II→click lõi. Kiểm tra 3 pha và không thể đánh bypass giáp. Kiểm tra cả lối thoát khi chưa hạ boss. Sau hạ boss kiểm tra burst/notice, đi Exit và ending đúng ải, thời gian và điểm, menu/replay, gold/stars/unlocked/save. Thử challenge mode và các độ khó, giảm VFX/flash; không coi hiển thị chưa chạy là đã đạt.
7. Chạy thật Level01–08 (đặc biệt relay, ấn, boss 05/07/08, challenge và save cũ); test cài đặt và đổi phím. Kiểm tra Console, FPS, collision, box reset/respawn. Chỉ build `BUILD_WINDOWS_RC6.bat` khi pass compile và Play Mode. Nếu phát hiện lỗi, dùng delta diff và bản gốc để rollback.

## 8. Vấn đề còn tồn tại / quyết định thiết kế

- Đây là nâng cấp có phạm vi hẹp, không phải một build game đã chứng minh hoàn thành. Vị trí gác, dây leo, phạm vi click, khả năng đi lại, camera và độ khó cột sét cần chơi thật để cân chỉnh. Không thêm khóa có timer hay biến đổi hệ combat chung.
- Rương sử dụng vàng/mana có sẵn thay vì item mới để giữ schema inventory. Đường bí mật là gác tùy chọn có dấu vàng, không phải màn ẩn độc lập. Không dùng rương để khóa cổng.
- Thứ tự R1–R4 tận dụng bố cục cũ (có quay lại giữa tầng/hầm); chủ đích là tư duy và điều hướng, chưa có đo thời gian thực tế. Chỉ báo phase/cảnh báo được tăng thời gian ở 09–10, chưa đo tác động balance từng difficulty.
- Giữ tên scene, `DungeonDesign.Names`, record, difficulty, HP, số pha, save namespace. Tên Vua Cổ ngữ là cách gọi trong phần kết, không đổi dữ liệu boss gốc.
- Không chỉnh repository từ xa, không có Unity Editor, không nhận được RC5/retired archive. Các lỗi có sẵn từ RC6 ngoài phạm vi không được sửa hoặc đánh dấu đã đạt.
