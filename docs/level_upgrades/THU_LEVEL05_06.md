# Bàn giao nâng cấp Level 05–06 của Thụ

Box Pusher Adventure RC6 · Unity `6000.6.2f1` · nhánh `feature/thu-level-05-06`

## Phạm vi

Hai scene vẫn dùng `DemoScene` để dựng màn lúc chạy. Level 05 dùng chỉ số 4, Level 06 dùng chỉ số 5. Các component mới được gắn riêng vào từng scene. Cơ chế ấn chính, mở cổng, bè Sét, tiến trình lưu và GUID hiện có được giữ nguyên. Các báo cáo Level 01–02 và 03–04 trên nhánh tham chiếu được dùng làm mẫu bố cục. File phân công riêng chưa tìm thấy trong workspace và các nhánh tham chiếu hiện có.

Tọa độ dưới đây tính từ đầu màn, trừ tọa độ ghi rõ là tương đối theo phòng. Các phím là phím mặc định.

## Level 05 — Vực băng giá

### Đường chính và thử thách B01

1. Ở phòng đầu, hạ quái, bật cần ở kho cao `(8,3; 2,1)` và trong hầm `(8,2; −1,35)`. Từ trạng thái gương ban đầu, xoay A, B và C mỗi gương một lần. Chọn Băng bằng **2** rồi nhấn **Q** cạnh B01 để nạp hộp.
2. Đẩy B01 từ `x ≈ 13,35` qua màn lửa tại `x ≈ 15,65`. Dải băng nằm ở `x = 15,80–17,72` ngay sau màn lửa. Giữ **E + D** đến khoảng `x = 16,1` rồi thả cả hai phím để thử cho hộp trượt về ấn ở `x = 17,90`. Có thể đẩy hoặc kéo lại nếu hộp dừng lệch.
3. Trước khi B01 neo, **U** hoàn tác vị trí trước lượt đẩy/kéo hoặc nhấc/đặt gần nhất được ghi nhận. Hãy bước khỏi chỗ hộp sẽ về nếu bị chắn. **X** đặt lại các hộp chưa neo theo cơ chế chung.
4. Giải B02 Gỗ trên hành lang cao bằng bia cung và ấn sau B01. Dọn quái và hoàn tất hai ấn để qua cầu chính. Ở phòng hai, lấy chìa mở lồng và giải B03 Băng, B04 Đá, B05 Lửa, B06 Gỗ theo thứ tự. Dùng cung cho bia B04 và trượng miễn phí cho bia B05. Chi tiết các vị trí và điều kiện cũ nằm trong [hướng dẫn 10 ải](../../HUONG_DAN_VUOT_10_AI.md).

### Cầu Băng và rương phụ

- Trước khi neo B01, đưa hộp đã nạp Băng sang trái tới dấu **Lối thưởng** ở `(12,4; 0,68)`. Cầu xuất hiện giữa kho cao và hành lang B02, kèm hiệu ứng Băng và âm `CastFrost`.
- Leo kho cao hoặc hành lang B02, giữ **Space** để nhảy lên cầu rồi theo mũi tên vàng. Rương giữa cầu ở gần `(16,5; 3,26)`. Đứng gần, nhấp chuột trái để nhận **35 vàng và hồi tối đa 20 mana**. Có thể tiếp tục giải B01 và hoàn thành ải mà bỏ qua cả cầu lẫn rương.

### Golem Lửa

- Sau các ấn thường của phòng hai, dùng hộp Băng đấu trường. Giữ hộp yên trên ấn I ít nhất **0,65 giây**, đánh khi vỡ giáp, rồi lặp lại trên ấn II ở pha hai. Hạ Golem và đi tới cổng cuối.
- Trong lúc Golem lấy đà, viền sáng làm rõ vùng nổ tròn và elip chuyển pha. Địa chấn có dải màu chỉ vùng trúng đòn và mép trên. Loạt cầu lửa có vệt chỉ hướng tới **7,5 unit đầu**, giới hạn bởi biên phòng và vật cản lúc vẽ dấu. HP, sát thương, thời gian lấy đà, điều kiện phá giáp và điều kiện thắng dùng mã hiện có.

## Level 06 — Điện sấm sét

### Đường chính, vùng điện và mạch phụ

1. Ở phòng đầu, hạ quái, bật cần kho cao `(9,05; 2,2)` và cần hầm `(36,05; −1,35)`. Từ trạng thái ban đầu, xoay A, B, C và D mỗi gương hai lần. Chọn Sét bằng **3** rồi **Q** nạp B01, đưa hộp qua cơ quan Sét và neo tại `x = 17,90`.
2. Trên sàn chính dưới hành lang B02, vùng điện nằm ở `x = 24–26,4`. Chờ trên nền ở khoảng `x = 23,3` hoặc `27,1`; qua khi vạch xanh báo an toàn. Tam giác vàng và âm báo xuất hiện trước pha có điện màu tím. **X** đưa vùng điện về đủ pha an toàn. Xác nhận **Chơi lại** cũng khởi tạo chu kỳ ở pha an toàn.
3. **Mạch phụ tùy chọn.** Sau khi neo B01, đứng gần mỗi cần rồi nhấn **E** theo thứ tự **Nguồn** `x ≈ 21,1` → **Rơ-le** `x ≈ 22,6` → **Tải** `x ≈ 19,6`. Gợi ý trong màn mô tả đường truyền điện. Cần đã bật đổi hình và hiện tiến độ. Bấm sai thứ tự hoặc bấm **X** khi mạch còn dở sẽ tắt các cần để thử lại. Mạch hoàn tất mở một bệ vượt trên vùng điện. Có thể nhảy lên bệ từ hai phía; bệ đã mở được giữ khi bấm **X**.
4. Đưa B02 Đá tới ấn trên hành lang sau khi bắn bia cung. Xuống hầm, dùng rìu miễn phí kích hoạt bia B03 Gỗ rồi đưa B03 vào ấn. Cổng và bè Sét được cấp điện sau khi dọn quái và hoàn tất ba ấn. Nếu bỏ qua chở hàng, đứng chờ bè rồi bước lên như cũ. Bên kia, lấy chìa mở lồng và giải B04 Sét, B05 Lửa, B06 Gỗ, dọn quái rồi tới cổng cuối. [Hướng dẫn 10 ải](../../HUONG_DAN_VUOT_10_AI.md)

### Chở hộp và rương bến phải

1. Sau khi mở cổng phòng đầu, đứng gần biển bến trái ở `x ≈ 38,3` rồi nhấn **E** để nhận hộp Gỗ. Hộp hàng xuất hiện ở `x = 39,2`. Nếu ô xuất hiện bị chắn, dời người hoặc hộp đang chắn rồi chờ hộp hàng xuất hiện.
2. Khi biển báo bè cập bến, giữ **E + D** đưa hộp tới vạch giữa bè. Khi người và hộp đã lên bè, thả hai phím và chờ sang bờ. Bến phải ở `x ≈ 46,4`. Khi biển báo dỡ hàng, giữ **E + D** đẩy hộp tới ô nhận tại `x = 48,25`.
3. Khi giao đúng ô sau khi bè đã chở hộp, hộp hàng được thu lại. Vạch xanh, hiệu ứng và âm `V11Awaken` báo mở lối thưởng. Đứng ở vạch và giữ **W** để leo lên bệ, rồi nhấp chuột trái vào rương gần `(48,73; 3,26)`. Rương trả **40 vàng và hồi tối đa 20 mana** một lần. Giữ **S** tại dây hoặc bước khỏi mép bệ để về sàn chính.
4. Nếu đẩy hụt, **U** gần bến gọi riêng hộp hàng về bến trái; **X** cũng gọi hộp về và thực hiện Reset như cũ. Hộp rơi tự quay về khi ô xuất hiện trống. Sau khi giao, **U** và **X** giữ dây leo, bệ và trạng thái rương. Rương đã mở vẫn mở và không trả thưởng lại trong cùng lượt. Xác nhận **Chơi lại** tải lại scene và tạo lượt mới.

## Thông số vật lý và bố trí

| Hạng mục | Thông số trong mã |
| --- | --- |
| Level 05 · băng B01 | Phạm vi ngang `15,80–17,72`. Collider B01 dùng `friction = 0` với `PhysicsMaterialCombine2D.Minimum` khi hộp nằm trong vùng và gần mặt sàn. Ra khỏi vùng thì khôi phục material gốc. Dải băng cũng dùng danh sách vùng trượt sẵn có cho nhân vật. |
| Level 05 · cầu phụ | Một chiều, dày `0,22`, mặt bệ `y = 2,70`, ngang `9,97–23,03`. Bán kính kích hoạt dấu Băng là `0,60`. |
| Level 06 · vùng điện | Rộng `2,40`, tính vị trí tâm nhân vật từ `y = 0` đến dưới `0,95`. An toàn **2,30 giây** → cảnh báo **1,30 giây** → có điện **0,85 giây**. Có điện gọi `Damage(1, ...)` qua cơ chế sát thương hiện có. Vùng điện dùng kiểm tra vị trí và không thêm vật cản. |
| Level 06 · bệ mạch phụ | Một chiều, ngang `22,80–27,65`, mặt bệ `y = 1,06`, dày `0,10`. Đáy bệ ở `y = 0,96`, phía trên vùng điện. |
| Level 06 · bè và hộp hàng | Bè giữ tốc độ **2,1 unit/giây**, dừng **1,1 giây** ở mỗi đầu và giữ kích thước collider **2,25 × 0,22**. Hộp Gỗ dùng collider **0,90 × 0,90** và tốc độ đẩy chuẩn **2,65 unit/giây**. Hộp ở trên bè được bù tốc độ ngang của bè. Khi đẩy lên bến trái, chỉ hộp hàng được nâng qua gờ tối đa `0,045`. Hộp rơi xuống dưới `y = −1,20` được gọi về. |
| Level 06 · ô nhận và bệ thưởng | Ô nhận có tâm `x = 48,25`, sai số ngang `±0,42`, đáy hộp phải cách mặt sàn tối đa `0,09`. Bệ thưởng một chiều ở `y = 2,70`, rộng `1,65`, dày `0,22`, ngang khoảng `47,575–49,225`. Dây leo ở `x = 48,25`. |

## Tệp thay đổi

| Tệp | Nội dung |
| --- | --- |
| `Assets/Scenes/Level05.unity`, `Assets/Scenes/Level06.unity` | Gắn component riêng cho hai màn. |
| `Assets/Scripts/Level05IceChallenge.cs` và `.cs.meta` | Dải băng B01, ma sát cục bộ và Undo vị trí hộp. |
| `Assets/Scripts/Level05IceBridge.cs` và `.cs.meta` | Dấu Băng, cầu, chỉ dẫn và rương tùy chọn. |
| `Assets/Scripts/Level05GolemTelegraph.cs` và `.cs.meta` | Tín hiệu lấy đà, vùng nổ, địa chấn và hướng cầu lửa. |
| `Assets/Scripts/Level06StormZone.cs` và `.cs.meta` | Chu kỳ vùng điện, báo đòn và Reset. |
| `Assets/Scripts/Level06StormSequence.cs` và `.cs.meta` | Mạch Nguồn → Rơ-le → Tải và bệ vượt vùng điện. |
| `Assets/Scripts/Level06FerryCargo.cs` và `.cs.meta` | Hộp hàng, biển bến, gọi lại hộp, ô giao, dây leo và rương bến phải. |
| `docs/level_upgrades/THU_LEVEL05_06.md` | Báo cáo bàn giao này. |

`ProjectSettings/ProjectAuditorSettings.asset` và `ProjectSettings/ShaderGraphSettings.asset` là các mục đã có trong working tree và nằm ngoài danh sách nâng cấp.

## Kết quả kiểm tra ngoài Unity

| Ca | Kết quả |
| --- | --- |
| C# | Roslyn biên dịch mã runtime với bộ tham chiếu Unity `6000.6.2f1`. Có cảnh báo `UAC0009` sẵn có trong `DemoArt.cs`. |
| Scene, phạm vi và tài nguyên | Kiểm tra liên kết component riêng từng scene, GUID, ảnh và âm thanh tái sử dụng. Đối chiếu hash xác nhận các file Level 05, scene Level 06, vùng điện và mạch phụ giữ nguyên khi thêm rương bến phải. |
| Level 05 | Mô hình trượt đưa B01 từ điểm thả thử `x = 16,12` vào phạm vi ấn. Kiểm tra tĩnh đối chiếu vùng báo của Golem với mã tấn công sẵn có và xác nhận rương cầu phụ chỉ được đăng ký khi cầu mở. |
| Level 06 · vùng điện và mạch phụ | Chạy các component với đối tượng thay thế Unity để kiểm tra chu kỳ, ranh sát thương, tạm dừng, Reset trong pha cảnh báo hoặc có điện, thiếu nguồn, sai thứ tự và Reset mạch giữa chừng. |
| Level 06 · chở hộp | Mô hình theo tốc độ mặc định tính khoảng **0,69 giây** để đưa hộp từ ô xuất hiện tới giữa bè và **0,73 giây** để đưa hộp và người qua mép bến phải, so với **1,1 giây** dừng. Bài kiểm tra mã với đối tượng thay thế chạy qua cập bến, bù tốc độ, rơi, vướng ô xuất hiện, gọi lại và giao hàng. |
| Level 06 · rương bến phải | Bài kiểm tra mã dùng `Level06FerryCargo` và `DungeonBonusChest` với đối tượng thay thế Unity. Bỏ qua thử thách, giao trước khi đi bè hoặc đứng sai ô không mở lối. Giao đúng tạo một dây leo và một rương. Sau **U/X** trước khi nhận, rương vẫn mở được. Sau khi nhận **40 vàng và 20 mana**, lặp **U/X** rồi mở lại không tăng phần thưởng. |

## Chờ Play Mode

- **Level 05.** Kiểm tra người và hộp trượt trên băng, kéo hộp về, Undo khi ô bị chắn, **X** và rơi vực. Kiểm tra nhảy lên cầu từ hai đầu, tín hiệu mở và thao tác nhận rương. Xem cả hai pha Golem để đối chiếu mép cảnh báo, hướng cầu lửa và thời điểm tắt dấu khi đòn kết thúc hoặc bị hủy.
- **Level 06.** Nghe và nhìn đủ ba pha vùng điện, thử nhảy qua bệ phụ từ hai đầu, nhập sai thứ tự rồi dùng **X** giữa chừng. Kiểm tra khả năng đọc bảng gợi ý và thời điểm bẫy gây sát thương.
- **Bè Sét.** Kiểm tra va chạm thật tại mép bè khi cả người và hộp vừa lên hoặc xuống, độ trượt khi thả **E + D**, khoảng dừng **1,1 giây** và thời điểm biển báo đổi trạng thái. Thử hộp rơi hoặc bị kẹt ở mép, ô xuất hiện bị chắn, **U** và **X** trước khi giao.
- **Rương bến phải.** Giao sát rìa ô nhận, quan sát dây và bệ hiện, leo bằng **W**, xuống bằng **S**, rồi thử **U/X** cả trước và sau khi nhận rương với phím và chuột thật. Kiểm tra vàng và mana chỉ tăng một lần.
- **Hồi quy đường chính.** Chơi liền mạch Level 05 tới Victory khi bỏ qua cầu và rương phụ. Chơi liền mạch Level 06 tới Victory khi bỏ qua mạch phụ, hộp hàng và rương, vẫn dùng bè Sét bình thường. Kiểm tra import, Console và All-Chamber Spawn Audit trong Unity trước khi nghiệm thu.
