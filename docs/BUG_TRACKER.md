# BUG_TRACKER — cập nhật v0.8

Tài liệu hiện hành: `../README.md`, `../HUONG_DAN_VUOT_10_AI.md`, `QA_REPORT_V08.md`, `CONTROLS_V08.md`, `PUZZLE_DEPENDENCY_GRAPH.md`. Bản trước lưu ở `legacy_v07/BUG_TRACKER.md`.

Thay đổi: khóa theo ID và điểm rơi an toàn; chuột + bàn phím, receiver vũ khí, 63 hộp thường, 5 hộp boss riêng; AI vùng, 7 nhóm quái; 5 boss biến thể; tài nguyên đồ họa/WAV procedural; menu HUD và save v08.

# QA v0.8 — BẢN THỬ NGHIỆM

## Đã thực hiện
- Kiểm tra tĩnh: sprite/import metadata, clip WAV, GUID duy nhất, 11 scene và build settings, cân bằng dấu phân cách C# (không phải biên dịch).
- Kiểm tra cấu trúc source: khóa theo ID, nguồn chìa và phục hồi, thao tác chuột, receiver theo vũ khí, AI vùng, boss, save v08, hai ô, nạp hộp miễn mana.
- Bảng 3/4/5/5/6/6/7/8/9/10 hộp thường; tổng 63 + 5 hộp boss. Kiểm tra số học giá kỹ năng, bounds và độ cao nhảy lý thuyết. Không phải bằng chứng rằng các map giải được trong Unity.

## Cần nghiệm thu trong Unity
- Import và compile không lỗi, Scene MainMenu chạy, 1280×720 và 1920×1080.
- Thử ải 2, 8, 9, 10: hạ quái giữ chìa (kể cả bay), chìa gần rương, nhặt đúng từng ID, mở vàng; gương lam riêng; khóa kép; reset, hồi sinh phòng 2; không nhân bản chìa.
- A/D, Space, Shift, E/F, hướng chuột, bắn góc chéo, HUD không gây đòn đánh; đổi hai vũ khí, thả và nhặt.
- Từng loại vũ khí thường/tuyệt chiêu: MP, cooldown, ảnh cầm, hitbox, âm thanh, đạn không xuyên tường; bia không nhận sai vũ khí, giá miễn phí luôn khả dụng.
- Quái patrol, phát hiện, bay bắn, đòn cảnh báo, vàng/rương. Hộp boss I-II và I-II-I ở cuối.
- Chín loại hộp, nhấc/đặt, phản ứng, công tắc cao, gương, nền, vực, bè và cầu, khóa thứ tự, 63 ấn; chạy theo hướng dẫn từng ải, thử reset khi kẹt.
- Save/challenge, menu, âm lượng, camera shake; đo Profiler CPU/GPU/GC, FPS; build Windows khi toàn bộ đạt.

## Giới hạn còn lại
Không có Unity Editor/biên dịch C# trong môi trường tạo bản này, chưa chạy spawn audit thực tế, chưa xác minh va chạm/đường giải, chưa có EXE hay số liệu FPS. Tài nguyên đồ họa/âm thanh procedural tạo mới; preview là ảnh ghép tài nguyên, không phải screenshot runtime. AI/địa hình/boss vẫn dùng hệ thống factory và các biến thể hiện hành, chưa đạt mức game thương mại. Không có AudioMixer asset hoặc key rebinding tùy ý; cài đặt volume bằng AudioSource/PlayerPrefs, preset chuột và phím cũ. Không có hệ vật lý phản ứng tùy ý toàn thế giới, boss và cơ chế phản ứng được cấu hình theo từng ô. Chưa làm riêng tất cả hoạt ảnh nâng cao/cảnh chết/thắng, chưa nghiệm thu hiệu ứng accessibility. Không tuyên bố hoàn thành mọi hạng mục trong Master Development Order.


# v0.9.1 — Hotfix CS0136

Lỗi người chơi báo: Assets/Scripts/DungeonElementBarrier.cs(23,265), CS0136.
Nguyên nhân: biến cục bộ `p` trong nhánh Wind/foreach xung đột với biến `p` trong phạm vi bao ngoài của FixedUpdate.
Sửa: đổi biến trong foreach thành `otherPosition` và cả ba tham chiếu. Giữ nguyên điều kiện và vật lý, không đổi GUID, asset, scene hay save v09.
Kiểm tra: đối chiếu source và ZIP; chưa biên dịch bằng Unity. Mở lại bằng Unity 6000.6.2f1, xác nhận Console không còn CS0136; kiểm thử hộp Gió nâng hộp nhẹ và các phản ứng nguyên tố. 10 cảnh báo CS0618 không thuộc hotfix này.


## Cập nhật v0.10
Đọc QA_REPORT_V010.md, LEVEL_SOLUTION_V010.md, STATIC_VALIDATION_V010.txt và README.md ở thư mục gốc. Quy tắc v0.10 thay thế yêu cầu mua kỹ năng và mở rương trong tài liệu cũ. Không có dữ liệu runtime mới; không coi các mục tiêu là đã nghiệm thu. Nguồn V10 PNG/WAV nguyên bản procedural được tạo bằng tools/generate_v10_art.py và tools/generate_v10_ambient.py.
