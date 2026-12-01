# Bộ nhớ hiện hành v0.5
- Yêu cầu mới nhất: tiếng Việt; box nguyên tố trung tâm; giết quái rơi vàng/chìa, rương chỉ hiện sau hết quái; vũ khí đa dạng, tuyệt chiêu riêng, kỹ năng học và nâng cao; C nhấc/đặt; F lồng/gương; map nhiều bước, boss, đồ họa/âm thanh riêng.
- Unity 6000.6.2f1, Built-in, Input Manager, 11 Scene runtime, 10 ải/20 phòng. Giữ GUID và các cơ chế v0.4 đã có.
- Save prefix BPA.Dungeon.v05., tách v04. Save khi thắng: vàng, skills, weapons, equipped, masteries, unlocked, thời gian/điểm/sao. Reset chỉ xóa key v05.
- J ưu tiên rương trong tầm; K tuyệt chiêu; Q nạp/phép; C nhấc/đặt; F tương tác; E đẩy/kéo; T chỉ reset hộp chưa neo. Không nhấc hộp chưa mở khóa, không nhấc hộp đá nếu thiếu Sức mạnh.
- Room.NeedsKey quyết định quái cuối rơi chìa. DungeonRuneBox.LockPuzzle/UnlockPuzzle là số khóa, không boolean đơn. DungeonSeal kiểm tra đúng nguyên tố, nạp, thứ tự, relay, khóa phụ, vận tốc, vị trí và dwell.
- Rương chính đủ tiền kỹ năng nhiệm vụ, mua tùy chọn giữ lại ReservedGold. Không tính vàng từ ải trước vào điểm.
- Kiểm tra tĩnh đã chạy; chưa chạy Unity compile, spawn audit, playthrough, build EXE. Xem DUNGEON_TEST_PLAN.md.
