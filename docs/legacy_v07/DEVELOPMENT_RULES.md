# Box Pusher Adventure v0.7 — Nguyên giới cổ ngữ
- Đọc docs/PROJECT_MEMORY.md, docs/SESSION_HANDOVER.md, docs/GAME_DESIGN.md, docs/DUNGEON_TEST_PLAN.md và HUONG_DAN_VUOT_10_AI.md. Các thư mục legacy_v* là lịch sử, không dùng làm yêu cầu hiện hành.
- Unity 6000.6.2f1, Built-in, Input Manager, runtime factory. Giữ GUID; không nâng Unity/URP hoặc package khi chưa được phép; không chạy legacy builder.
- Giữ Box là trọng tâm. Không bỏ khóa, không phá hộp neo, không bỏ điều kiện giải đố/boss để sửa lỗi. Kiểm tra T phục hồi, phòng 1/2, lồng/gương/relay/phản ứng, 41 ấn thường và 5 hộp boss độc lập.
- Điều khiển: ←/→ hoặc A/D, ↑/Space/W nhảy và nhảy đôi nếu học, Shift lướt nếu học, U giữ kéo/đẩy, Y nhấc/đặt, J đánh/rương/lồng/gương/nhặt vũ khí nếu an toàn, K tuyệt chiêu, L nạp hộp/phép, 1/2/3 chọn nguyên tố, P shop, H đổi 2 ô, G thả ô đang cầm, I hồ sơ, T reset hộp chưa neo, R restart, Esc pause.
- Hai ô mang theo, tối đa 1 vũ khí hoạt động; các loại đã mua khác ở kho. Giữ ít nhất 1 vũ khí. Hủy đòn đang chờ khi đổi. Không nhân bản vũ khí, không mất kết nối mana/cooldown. Cấp rèn theo loại vũ khí, không theo vật thể rơi.
- L nạp hộp miễn mana; hộp Gió/Ánh sáng/Bóng tối/Từ tính đã nạp sẵn, dùng cho giải đố; skill chiến đấu vẫn 3 nguyên tố. Giữ vàng kỹ năng bắt buộc. Boss phải giải hai ấn bằng hộp riêng trước khi đánh hết HP.
- Save v07 riêng; challenge chỉ ải đã qua, không ghi vàng/kỹ năng/đồ vào story. Không xóa save v06, không reset/clean/push/commit khi chưa được phép.
- Trước sửa: đọc code và phụ thuộc, git status nếu có. Sau sửa: review, chạy tools/validate_project.py và tools/check_v07_contract.py, kiểm thử Unity nếu có, cập nhật docs. Không tuyên bố FPS/biên dịch/playtest đã đạt nếu chưa chạy.
