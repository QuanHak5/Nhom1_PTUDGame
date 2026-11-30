# Thiết kế game

## Đã triển khai theo source

Giải đố platformer 2D: đưa thùng lên công tắc áp lực, mở cửa hoặc vận hành thang nâng, nhảy qua chướng ngại và đến cửa thoát. Người chơi có thể đẩy/kéo thùng khi giữ E. Thùng gỗ khối lượng 1.65; thùng thép 6; công tắc thường yêu cầu 1, công tắc tải nặng yêu cầu 5 (`LevelCatalog`). Nhân vật nhảy với đệm nhảy và coyote time (`Player`).

Sáu phòng (`Assets/Scripts/LevelCatalog.cs`):

1. **Intake Gate** — thùng giữ công tắc mở cổng.
2. **Quarry Ledge** — dùng thùng làm bậc lên gờ.
3. **Split Circuit** — giữ đồng thời hai công tắc.
4. **Warehouse Return** — kéo thùng lên công tắc chốt rồi đẩy tới công tắc thứ hai.
5. **Load Rating** — công tắc chỉ nhận thùng thép.
6. **Freight Lift** — cấp điện thang nâng, lên tầng cao và tới lối ra.

Menu có Start, Quit và chọn trực tiếp sáu màn. Thắng mở màn hoàn thành; qua màn kế tiếp hoặc về menu khi xong màn cuối. R chơi lại, Esc về menu. Âm thanh gồm loop nhà máy và hiệu ứng grab/jump/switch/victory.

## Chưa thấy bằng chứng

Không có lưu tiến trình, inventory, quest, combat, AI/NPC, multiplayer, thành tích hoặc hỗ trợ tay cầm được triển khai trong script đã khảo sát. Không coi đây là mục tiêu thiết kế đã xác nhận.



## The Lost Core v0.2
10 levels; 6 original plus Broken Rail, Power Failure, Race Against Time, The Lost Core. Goal reach exit; optional three energy shards; two bonus stars for time and grab-move count. Energy socket exact mass, timed door, pits. Future ideas (not implemented): more worlds, online competition, checkpoint, cosmetic unlocks.
