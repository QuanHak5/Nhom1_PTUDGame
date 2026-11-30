# Box Pusher Adventure RC6 — nâng cấp Level 03–04

## Phạm vi và phân tích dự án

Nguồn: bản RC6 Unity 6000.6.2f1 do nhóm cung cấp. Đã đọc `AGENTS.md`, `README.md`, `HUONG_DAN_VUOT_10_AI.md`, `docs/RC6_QA.md`, `docs/PHASE3_CRYSTAL_QA.md` và kiểm tra hai scene `Assets/Scenes/Level03.unity`, `Assets/Scenes/Level04.unity`. Scene chứa bootstrap; `DungeonFactory` dựng các cơ quan lúc chạy. Ải 03 là `level==2`, dựng trong `DungeonFactory.Crystal.cs`; ải 04 là `level==3`, dựng bởi `DungeonFactory.World20.cs`. Nguồn ZIP không có thư mục `.git`, nên không thể kiểm tra trạng thái nhánh/commit Git; không commit, push hoặc merge.

`DungeonRoom` mở cổng sau khi quái đã bị hạ và toàn bộ ấn của phòng đã sáng. Ấn theo thứ tự yêu cầu hộp đúng loại, đã nạp, vượt khóa chìa/gương, bia cung, phản ứng và cần gạt nếu có. `DungeonMirror` dò tia theo hình học; `CrystalChargeStation` nạp miễn phí hộp Sét/Băng đúng trạm. `DungeonRuneBox` giữ trạng thái neo; `DungeonSealReward` hiện cầu sau ấn; `CrystalPoweredLift` chạy sau B03 Sét. Hint/Undo/Reset/save vẫn dùng các đường mã gốc, không đổi dữ liệu save hay GUID cũ.

## Level 03 — Hang pha lê

- Giữ B01 Đá, B02 Gỗ, chìa trên cao, hai trạm miễn phí, B03 Sét, B04 Băng, cầu Băng, thang Sét và B05 Gỗ.
- Mạch ánh sáng R03 có ba gương A→B→C. Tia phải đi qua **cả ba** gương theo thứ tự rồi mới tới tinh thể. Gương được tia chiếu có màu xanh ngọc; tinh thể vàng khi mạch đang đi tiếp, xanh khi đã nối, lõi đỏ vẫn hấp thụ tia sai. Đèn báo đỏ/vàng/xanh đặt ở gần mạch. Có nhãn thứ tự A→B→C; ánh sáng quanh gương và trạm nhấp nháy theo trạng thái.
- Cơ chế phụ: ấn Sét cấp điện thang nâng; sau ấn Sét mới hoàn thành được ấn Băng theo thứ tự phòng. Ấn Băng tạo cầu và làm hiện sàn hốc bí mật ở phía trên; thang leo riêng tại x=35.25. Rương thưởng trong hốc chỉ hiện sau Băng, không bắt buộc để mở cổng. Sàn hốc có collider bị tắt đến khi ấn Băng hoàn tất.
- Lời giải R03 từ trạng thái ban đầu: xoay A hai lần, B hai lần, C hai lần. Hạ quái, lấy chìa, mở lồng B03 và xoay gương; chọn Z rồi Q nạp Sét tại trạm, đặt B03 lên ấn. Xuống hầm, chọn Z rồi Q nạp Băng, đưa B04 lên ấn; cầu và sàn hốc hiện. Quay lại leo thang hốc để lấy rương tùy chọn. Dùng thang Sét, bật công tắc sảnh cao và đưa B05 lên ấn; hạ quái còn lại rồi qua cổng.

## Level 04 — Ngục lửa

- Giữ hộp Lửa, Băng, Gỗ, Đá và các khóa, bia cung, rương, cần gạt, trạm nạp, cầu và cổng trước đó. Mỗi phòng có một miệng phun lửa riêng tại `start+11.6`, sau khu xuất hiện. Chu kỳ: 2 giây tắt, 1.1 giây cảnh báo đèn đỏ với âm báo, 1.2 giây phun kèm ánh lửa, hiệu ứng hạt và âm thanh. Có thể đứng đợi, qua lúc tắt; hộp Đá hoặc hộp Băng đã nạp có thể chắn ngọn lửa. Thời lượng, tầm và sát thương là trường Inspector của `Level04FlameJet`.
- Phòng 1 có chuỗi **tia sáng → hộp Lửa → công tắc**: xoay gương A/B/C để dẫn tia tới đích; nạp Lửa và đưa B01 qua cơ quan phản ứng tới cảm biến ở x=16.75; lúc này mới bật được cần gạt kho cao. Cần gạt hầm vẫn phải bật. Hướng dẫn 1–2–3 gần hộp; nhấn cần gạt quá sớm sẽ nhận thông báo còn thiếu điều kiện. Đưa hộp Lửa lên ấn; bắn bia cung, đưa hộp Gỗ B02 lên ấn; hạ quái để mở cổng. Nghiệm góc gương phòng 1 từ trạng thái ban đầu: A ba lần, B ba lần, C ba lần. Khoản thưởng phụ có thang và sàn trên cao x≈19–22; rương chỉ hiện khi B01 hoàn tất. Rương cũ ở kho/hầm vẫn giữ.
- Phòng 2: tránh lửa theo tín hiệu, nhặt chìa mở lồng B03 Băng, chọn Z rồi Q tại trạm; đưa qua cơ quan phản ứng lên ấn. Dùng cung bắn bia cho B04 Đá, dùng đúng vũ khí trên giá bắn/đánh bia B05 Gỗ và đưa từng hộp lên ấn. Hạ quái còn lại để mở cổng. Rương nhánh chỉ là phần thưởng, không là điều kiện thắng.
- Lửa dùng sprite hiện có, `V09Light` thay đổi theo pha; tiếng `Warn` trước đợt phun và hiệu ứng/tiếng `Rune` khi phun. Chưa thêm bản thu âm môi trường mới.

## Tệp nguồn

Chỉnh sửa: `Assets/Scripts/DungeonFactory.Crystal.cs`, `DungeonFactory.World20.cs`, `DungeonMirror.cs`, `DungeonRelay.cs`, `DungeonSeal.cs`.

Tạo mới: `Assets/Scripts/Level04FlameJet.cs`, `Level04CircuitPrerequisite.cs`, `LevelCircuitIndicator.cs`, `LevelPuzzleGlow.cs` và bốn `.meta` mới; `tools/check_level03_04_upgrade.py`; tài liệu này. Không tạo prefab asset riêng: factory sinh các GameObject và gắn component khi chạy. Không sửa hai scene hoặc dữ liệu màn khác, không thay GUID cũ. `DungeonMirror` chỉ thay hành vi giải đủ gương và màu phản hồi cho `run.Level==2||run.Level==3`; `DungeonRelay` chỉ kiểm tra điều kiện mới nếu factory của ải 04 gán.

## Kiểm thử thực sự chạy và hạn chế

- **PASS (tĩnh):** `python tools/check_level03_04_upgrade.py <ZIP RC6 gốc>`: kiểm tra chuỗi điều kiện, nghiệm phản xạ góc A/B/C bằng mô hình toán, tọa độ cảm biến/bẫy, so sánh mọi file gốc và GUID gốc với ZIP. Mô hình cho nghiệm ải 03 `[2,2,2]`, ải 04 `[3,3,3]`.
- **PASS (đóng gói):** `unzip -tq` xác minh ZIP giao hàng đọc được.
- **Chưa chạy:** Unity 6000.6.2f1 Editor không có trong môi trường. Chưa có PASS cho compile/import, Play Mode, khả năng cầm/đẩy hộp trên từng địa hình, vượt bẫy, Reset/Undo/Hint/save, qua cổng hoặc hồi quy các level khác. `check_rc2.py` là phép kiểm tra chuỗi mã gương cũ từ trước RC4 và lỗi assertion đã lỗi thời; không coi là kiểm chứng bản nâng cấp.
- **Bước nghiệm thu Unity:** import dự án vào Unity 6000.6.2f1, xem Console; Play Level03 rồi Level04 với save thử mới; chạy từng nghiệm gương, hai trạm, cảm biến Lửa, hai cần gạt, bẫy, các rương, Reset/Undo, chết/checkpoint, chuyển màn. Cuối cùng chơi các màn còn lại. Nếu đường đi hoặc ngắm gương bị vướng collider, ghi vị trí và điều chỉnh sau Play Mode; mã nguồn tĩnh chưa chứng minh vận hành thực tế.
