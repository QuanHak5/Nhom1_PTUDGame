# Bàn giao v0.5
Đã triển khai mã nguồn và tài nguyên vũ khí/kỹ năng, loot, rương ẩn, lồng/gương, nâng hộp, boss và bệ cao. Không có Unity Editor trong môi trường tạo phiên bản.
1. Mở MainMenu.unity Unity 6000.6.2f1, xem Console, chạy Validate Campaign Assets.
2. Chạy Run All-Chamber Spawn Audit (kiểm tra khởi tạo, số lồng/gương/ấn cao/rương ẩn, không xác nhận giải được màn).
3. Chơi từ save trắng, kiểm tra đầy đủ các điều kiện và 10 ải theo DUNGEON_TEST_PLAN.md.
4. Ưu tiên sửa lỗi runtime, collision của C, lồng/gương và ấn cao trước khi thêm tính năng. Điều chỉnh cân bằng boss, tầm đánh, HUD và thời gian theo kết quả thực tế.
