# Box Pusher Adventure RC6 — nâng cấp Level 03–04

## Phạm vi và phân tích dự án

Bản nâng cấp dựa trên RC6 và dùng Unity 6000.6.2f1. `DungeonFactory` dựng các cơ quan khi mở scene. `DungeonFactory.Crystal.cs` dựng ải 03 (`level == 2`) và `DungeonFactory.World20.cs` dựng ải 04 (`level == 3`).

`DungeonRoom` mở cổng sau khi quái đã bị hạ và toàn bộ ấn của phòng đã sáng. Ấn theo thứ tự yêu cầu hộp đúng loại, đã nạp, vượt khóa chìa/gương, bia cung, phản ứng và cần gạt nếu có. `DungeonMirror` dò tia theo hình học; `CrystalChargeStation` nạp miễn phí hộp Sét/Băng đúng trạm. `DungeonRuneBox` giữ trạng thái neo; `DungeonSealReward` hiện cầu sau ấn; `CrystalPoweredLift` chạy sau B03 Sét. Hint/Undo/Reset/save vẫn dùng các đường mã gốc, không đổi dữ liệu save hay GUID cũ.

## Level 03 — Hang pha lê

- Giữ B01 Đá, B02 Gỗ, chìa trên cao, hai trạm miễn phí, B03 Sét, B04 Băng, cầu Băng, thang Sét và B05 Gỗ.
- Mạch ánh sáng R03 có ba gương A→B→C. Tia phải đi qua cả ba gương rồi tới tinh thể. Gương được tia chiếu có màu xanh ngọc. Tinh thể báo vàng khi mạch còn thiếu và chuyển xanh khi nối thành công.
- Ấn Sét cấp điện cho thang nâng. Sau ấn Sét, hoàn thành ấn Băng để hiện cầu và sàn kho bí mật. Sàn là bệ một chiều, có thể leo xuyên qua từ dưới bằng thang x=35.25. Rương phụ hiện khi đã hoàn thành ấn Băng và dọn quái trong phòng.
- Lời giải R03 từ trạng thái ban đầu: xoay A hai lần, B hai lần, C hai lần. Hạ quái, lấy chìa, mở lồng B03 và xoay gương; chọn Z rồi Q nạp Sét tại trạm, đặt B03 lên ấn. Xuống hầm, chọn Z rồi Q nạp Băng, đưa B04 lên ấn; cầu và sàn hốc hiện. Quay lại leo thang hốc để lấy rương tùy chọn. Dùng thang Sét, bật công tắc sảnh cao và đưa B05 lên ấn; hạ quái còn lại rồi qua cổng.

## Level 04 — Ngục lửa

- Giữ hộp Lửa, Băng, Gỗ, Đá và các khóa, bia cung, rương, cần gạt, trạm nạp, cầu và cổng trước đó. Mỗi phòng có một miệng phun lửa riêng tại `start+11.6`, sau khu xuất hiện. Chu kỳ: 2 giây tắt, 1.1 giây cảnh báo đèn đỏ với âm báo, 1.2 giây phun kèm ánh lửa, hiệu ứng hạt và âm thanh. Có thể đứng đợi, qua lúc tắt; hộp Đá hoặc hộp Băng đã nạp có thể chắn ngọn lửa. Thời lượng, tầm và sát thương là trường Inspector của `Level04FlameJet`.
- Phòng 1 có chuỗi **tia sáng → hộp Lửa → công tắc**: xoay gương A/B/C để dẫn tia tới đích; nạp Lửa và đưa B01 qua cơ quan phản ứng tới cảm biến ở x=16.75; lúc này mới bật được cần gạt kho cao. Cần gạt hầm vẫn phải bật. Hướng dẫn 1–2–3 gần hộp; nhấn cần gạt quá sớm sẽ nhận thông báo còn thiếu điều kiện. Đưa hộp Lửa lên ấn; bắn bia cung, đưa hộp Gỗ B02 lên ấn; hạ quái để mở cổng. Nghiệm góc gương phòng 1 từ trạng thái ban đầu: A ba lần, B ba lần, C ba lần. Khoản thưởng phụ có thang và sàn trên cao x≈19–22; rương chỉ hiện khi B01 hoàn tất. Rương cũ ở kho/hầm vẫn giữ.
- Phòng 2: tránh lửa theo tín hiệu, nhặt chìa mở lồng B03 Băng, chọn Z rồi Q tại trạm; đưa qua cơ quan phản ứng lên ấn. Dùng cung bắn bia cho B04 Đá, dùng đúng vũ khí trên giá bắn/đánh bia B05 Gỗ và đưa từng hộp lên ấn. Hạ quái còn lại để mở cổng. Rương nhánh chỉ là phần thưởng, không là điều kiện thắng.
- Lửa dùng sprite hiện có, `V09Light` thay đổi theo pha; tiếng `Warn` trước đợt phun và hiệu ứng/tiếng `Rune` khi phun. Chưa thêm bản thu âm môi trường mới.

## Tệp nguồn

Factory dựng cơ quan qua `DungeonFactory.Crystal.cs` và `DungeonFactory.World20.cs`. `DungeonMirror`, `DungeonRelay` và `DungeonSeal` xử lý mạch gương và điều kiện kích hoạt. Các component mới là `Level04FlameJet`, `Level04CircuitPrerequisite`, `LevelCircuitIndicator` và `LevelPuzzleGlow`.

## Kiểm thử bằng Unity

- Chạy `KIEM_TRA_RC6.bat` để biên dịch và kiểm tra tài nguyên bằng Unity 6000.6.2f1.
- Trong Editor, chọn **Tools > Box Pusher Dungeon > Run All-Chamber Spawn Audit**. Bài kiểm tra mở cả 10 ải và xác nhận ải 03 có 3 gương, 7 thang, 3 rương phụ cùng bệ kho một chiều đang khóa lúc bắt đầu.
- Trong Play Mode, thử nghiệm gương `A×2, B×2, C×2` ở ải 03 và `A×3, B×3, C×3` ở ải 04. Kiểm tra rằng thang dẫn lên được bệ kho sau ấn Băng, cần gạt kho cao chỉ sáng sau gương và cảm biến Lửa, và bẫy lửa chỉ gây sát thương trong pha phun.
