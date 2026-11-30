# Kế hoạch nghiệm thu Unity v0.7

## Gate 1 — Import và spawn
- Mở 6000.6.2f1, Console sạch lỗi đỏ. Tools > Box Pusher Dungeon > Validate Campaign Assets. Chạy Run All-Chamber Spawn Audit; kiểm tra 11 Scene, 20 phòng, 41 ấn, 5 hộp boss. Audit chỉ kiểm tra khởi tạo, không phải lời giải.

## Gate 2 — Core regression
- Chơi ải 1: di chuyển trái/phải, jump buffer/coyote, giữ ↑ nhảy cao, thả ↑ nhảy thấp, J đánh, K mana, loot/rương, T không xóa ấn, thắng save. Thử Pause/P/I và R; không nhận hit khi overlay.
- Ải 2: Shift trước/sau mua, giữ hướng, không lướt khi U/Y, thử dash trên không, rơi vực mất 1 HP, hồi sinh. Ải 7 thử ↑ lần hai khi đã học. Không lướt bằng double tap nữa.
- J cạnh rương/lồng/gương/weapon drop; J phải đánh nếu quái gần. U/Y kéo/nhấc đặt trái/phải, bệ, tường/trần, hộp đá thiếu Might, bị đánh, rơi vực. Không để hộp xuyên nền/hộp chồng sai.

## Gate 3 — Vũ khí, kinh tế, hồ sơ
- Mua cung sau kiếm, H đổi, quan sát tay, vũ khí sau lưng và HUD; thử tất cả 6 vũ khí ở Idle/Run/Jump/Attack/K. G thả khi đứng trong phòng, J nhặt; từ chối thả cuối. Mua món thứ ba, kiểm tra kho và hai ô. Thử thả rồi mua lại (bị chặn), J khi hai ô đầy, thoát/qua ải khi món còn dưới đất (mất có chủ ý). Không nhân bản, không đổi vũ khí làm sai đòn chờ. Save/load hai ô và cấp rèn. Kiểm tra đủ vàng/thiếu vàng, giá + coin, dự trữ kỹ năng.
- Vũ khí: kiếm combo/tam trảm, cung 1/3 tên, gậy 1/5 cầu, giáo đâm, đao hai phía, rìu địa chấn đứng đất. Đạn bị hộp/tường cản. K trừ đúng mana và cooldown; L nạp hộp không tốn, phép đúng màu. Kiểm tra âm va chạm, camera shake bật/tắt, FPS/GC bằng Profiler (chưa đo).

## Gate 4 — Puzzle/Boss
- Dùng guide 10 ải, giải từng ấn, thử sai loại, thiếu nạp, thiếu key/mirror, sai thứ tự. Hộp boss không thể neo ấn thường. Ải 5/8/9/10: giáp chặn ST trước I, tại nửa HP yêu cầu II, T khôi phục hộp mà không reset pha; cả 3 mẫu đòn có báo trước, quái cuối chỉ drop một lần. Kiểm tra ải 10 cả hai Guardian.
- Lửa đốt dây leo ải 4, Băng dập màn lửa ải 5, Sét cấp điện ải 6; cầu/bè hoạt động. Gió 7, Ánh sáng 8, Bóng tối 9, Từ tính 10: thử hộp sai, đúng, nạp sẵn, mở đúng vật cản; ấn không sáng nếu chưa giải phản ứng. Kiểm tra tường băng ải 8, gương/relay cao, lồng kép, bậc cuối.
- Ghi video/ảnh bất kỳ lỗi nào, vị trí phòng/ấn và phím. Đánh giá khả năng giải thực tế không dựa riêng vào phép tính.

## Gate 5 — Replay & release
- Hoàn thành ải, mở từng chế độ challenge, kiểm tra chỉ ải đã qua, đạt/trượt theo tiêu chí, record hiển thị; vàng/đồ/kỹ năng story không thay đổi. Daily theo ngày máy, chỉ lưu dấu khi đạt. Chơi story sau challenge và kiểm tra save v06 không bị ảnh hưởng.
- Kiểm tra font/UI 1280x720, 1920x1080 và ultrawide, 60fps mục tiêu với Profiler; không chấm điểm nếu chưa có dữ liệu. Build Windows x64 sau tất cả các gate.
