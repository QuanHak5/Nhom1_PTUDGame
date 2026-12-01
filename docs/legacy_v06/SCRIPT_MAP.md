# Bản đồ script hiện hành
|File trong Assets/Scripts|Chức năng|
|---|---|
|DungeonRun.cs|HUD, lưu, sức khỏe, phép L, tiến trình|
|DungeonRun.Arsenal.cs|Shop 3 trang, vũ khí J/K, Y/J, nâng cấp, hiệu ứng boss|
|DungeonWeapons.cs|Cấu hình 6 vũ khí|
|DungeonHeroBolt.cs|Đạn người chơi, sweep và mục tiêu|
|DungeonLoot.cs|Vàng/chìa rơi, hút và nhận|
|DungeonRoom.cs|Điều kiện phòng, rương ẩn, thả loot, cửa|
|DungeonCage.cs|Khóa chìa|
|DungeonMirror.cs|Khóa ánh sáng, phản xạ hai gương|
|DungeonRuneBox.cs|Khóa độc lập, nâng/đặt, nạp và neo|
|DungeonSeal.cs|Điều kiện đặt đúng hộp|
|DungeonFactory.cs|Tạo map, bệ, lồng, gương, địch|
|DungeonEnemy.cs|AI, windup, boss, chết|
|Player.cs/Box.cs|Vật lý điều khiển và đẩy/kéo|
|DungeonDesign.cs|Tên ải, hộp, quái, chi phí và tiêu chuẩn điểm|
|DungeonAuditRunner.cs / Editor/DungeonEditorTools.cs|Kiểm tra tài nguyên và khởi tạo|
Các script legacy của v0.2 vẫn còn để bảo toàn code; campaign dùng DungeonFactory runtime.

`DungeonRun.CombatV06.cs`: mana, icon, giá, VFX, đâm giáo, địa chấn, frame tam trảm. `DungeonFx.cs`: pulse tăng kích thước và fade.
