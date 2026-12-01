# v1.0 RC2 — Puzzle Clarity & Combat Balance

Base: v1.0 RC1, Unity 6000.6.2f1. Three screenshots and user playtest were reviewed. This is a source candidate, not a tested Windows release.

## Thay đổi
- Nạp Box thường bằng Q: `DungeonRuneBox.Charge(int selected)` kiểm tra Lửa=1/Băng=2/Sét=3, kỹ năng đã mở, trạng thái khóa/neo/mang và nguồn liên kết. Q sai hệ gần Box chưa nạp không tiêu mana và không nạp Box. Box đã nạp đúng vẫn giữ năng lượng khi đổi hệ. Ấn chỉ nhận Box được chỉ định, đúng loại, đã nạp. Trạm miễn phí ải 3 và Box Băng ải 4 cần Z (trung tính) hoặc đúng hệ; chọn sai bị từ chối. Truyền năng lượng từ ấn nguồn và Box boss nạp sẵn là ngoại lệ có chủ đích.
- Archer tầm bắn thường 9 unit (cung), Mage/Bat 7,5 unit (trượng). Dùng chung thông số tầm cơ bản, không tính tụ lực/rèn. Phạm vi phát hiện/ra đòn và quãng đường bay bị giới hạn, vẫn kiểm tra tường, biên phòng. Boss không đổi thông số.
- Thêm 38 quái cận chiến toàn chiến dịch: ải 1 không đổi, 2–3 thêm 2/ải, 4–7 thêm 4/ải, 8–10 thêm 6/ải. Slime/Skeleton/Shield trên các mặt sàn có sẵn. Giữ giới hạn tấn công đồng thời và số đạn. Quái mới cần bị hạ để mở phòng; cần kiểm thử cân bằng.
- 18 sprite cần gạt (9 loại x bật/tắt), màu đầu gạt theo hệ, khác hình ấn phẳng. Đứng cạnh trên mặt sàn để tự bật, có thông báo số cần gạt đã bật. Di chuyển cần gạt tới cuối kho cao/hầm; ải 7–8 thêm cần thứ ba tại tầng xa, 9–10 thêm cần thứ tư. Tọa độ trong hướng dẫn mới.
- Mạch gương 2–6 gương, 4/8 hướng xoay. Ải 3: 2; 4–5: 3; 6–7: 4; 8–9: 5; 10: 6. Từ ải 8 có hai mạch mỗi ải. Gương 4–10 trên kho cao; trạng thái đầu khác theo phòng. Click đúng tâm gương sau khi dọn quái. Chỉ mở khóa khi mọi phản xạ tới nút kế tiếp. Đây là mạch ánh sáng theo tuyến thiết kế, không phải ray tracing tự do qua mọi vật cản.
- Thay hình thang leo bằng sprite dây leo, giữ nguyên W/S, tọa độ và vật lý leo; giữ thang nâng cơ khí. Không phải animation leo mới.
- HUD hồi chiêu trên giữa màn, hai ô 116×40 đơn vị giao diện, icon/phím/số giây hoặc trạng thái/thanh nhỏ. Bỏ timer Dash cả ô riêng và trạng thái góc trái. Sửa vùng chặn chuột cũ dưới màn hình sang vùng mới; HP/Mana/Box/nhắc tương tác giữ nguyên.
- Giữ save namespace, 11 scene, 67 Box thường, art/nhạc và bộ phím RC1. Kỷ lục RC2 dùng key riêng, không ghi đè kỷ lục RC1; backup có cả trường cũ và mới. Daily reward không đổi.

## Kiểm tra
14 bộ kiểm tra tĩnh (13 kế thừa + RC2) đạt trong container. Hai kiểm tra lịch sử cập nhật số quái và đồ thị phụ thuộc có chủ đích; không bỏ kiểm tra hình học/asset. RC2 có mô hình 36 tổ hợp nguyên tố/Box, góc phản xạ hợp lệ duy nhất mỗi gương, 14 phòng, 18 mô phỏng quãng bay, 19 PNG/hash/GUID, bốn chiều rộng HUD logic, kiểm tra vùng chuột và backup. Unity audit bổ sung kiểm tra nạp sai, số gương, cần gạt và quái; chưa chạy trong Editor.

## Retest
1. Sao lưu tiến trình; giải nén thư mục mới, mở MainMenu Unity 6000.6.2f1. Console không lỗi đỏ. Dừng Play và chạy Tools > Box Pusher Dungeon > Run All-Chamber Spawn Audit. Đây là audit cấu trúc, không phải vượt màn.
2. Ải 4 B01 Lửa: mở khóa gương, dọn quái, đứng cạnh Box chưa nạp. Chọn Băng (nếu đã học, dùng save chơi lại) hoặc Z rồi Q => không nạp, thông báo sai hệ; chọn Lửa rồi Q => nạp. Đưa qua cơ quan phản ứng và vào ấn sau khi bật đủ cần gạt. Lặp với Box Băng và Sét, cả trường hợp Box đang khóa. Test nguồn ấn liên kết riêng.
3. Trạm ải 3/4: Z + Q nạp đúng Box; sai hệ không nạp; không mở phép chiến đấu sớm. Box boss vẫn nạp sẵn.
4. Đứng trên sàn mở, so tầm Archer với cung thường, Mage/Bat với trượng thường; kiểm tra đạn hết tầm và không xuyên tường. Test quái tăng thêm ở kho cao, độ công bằng của báo trước và lượt đánh.
5. Ải 1–10: leo dây W/S, bật đủ cần gạt, xoay gương đúng tuyến, kiểm tra X và chơi lại; không mua kỹ năng tùy chọn, chọn độ khó Tiêu chuẩn, không di vật. Test các boss và cổng cuối. Dùng lời giải mới nếu kẹt.
6. 720p/1080p: hai ô hồi chiêu trên, không timer Dash, vùng dưới màn hình ngắm/bắn bình thường; kiểm tra không chồng HUD. Kiểm tra save cũ, kỷ lục mới, âm thanh và FPS khi giao tranh đông quái.

## Hạn chế / kế hoạch phát hành
Chưa có Unity Editor/compiler: biên dịch C#, Play Mode, vật lý, đường giải thực tế, cân bằng, nghe nhạc, Profiler, Windows build đều NOT RUN. Các mô hình không bảo đảm leo/đẩy Box, tầm nhìn AI hoặc thao tác gương trong vật lý thực tế. 19 sprite raster mới không phải cuộc đại tu mỹ thuật vẽ tay; giữ animation leo cũ. Không thêm hệ phép, quái mới hoặc mở rộng RPG trong bản sửa lỗi này.
Ưu tiên phát hành: zero compile error, zero crash/softlock/mất save; playtest đủ 10 ải bằng trang bị miễn phí, chỉnh quái và gương theo dữ liệu người chơi; polish độ đọc hình ảnh, ánh sáng, VFX, âm thanh; Profiler trên PC xác định; build Windows, kiểm tra trên máy độc lập, kiểm tra bản quyền asset và âm thanh, beta. Chỉ bỏ RC khi các cổng nghiệm thu đạt.
