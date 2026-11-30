# AI v0.8
Slime, Skeleton, Bat, Mage, Guardian, Archer, Shield. Tuần tra theo vùng sinh, giới hạn đuổi, kiểm tra nền và đường nhìn; quái bay bắn xuống theo hướng người chơi. Boss có biến thể hình, đòn và giáp theo hộp. Xem DungeonEnemy.cs, DungeonRoom.cs, DungeonFactory.cs.
 trong Unity
- Import và compile không lỗi, Scene MainMenu chạy, 1280×720 và 1920×1080.
- Thử ải 2, 8, 9, 10: hạ quái giữ chìa (kể cả bay), chìa gần rương, nhặt đúng từng ID, mở vàng; gương lam riêng; khóa kép; reset, hồi sinh phòng 2; không nhân bản chìa.
- A/D, Space, Shift, E/F, hướng chuột, bắn góc chéo, HUD không gây đòn đánh; đổi hai vũ khí, thả và nhặt.
- Từng loại vũ khí thường/tuyệt chiêu: MP, cooldown, ảnh cầm, hitbox, âm thanh, đạn không xuyên tường; bia không nhận sai vũ khí, giá miễn phí luôn khả dụng.
- Quái patrol, phát hiện, bay bắn, đòn cảnh báo, vàng/rương. Hộp boss I-II và I-II-I ở cuối.
- Chín loại hộp, nhấc/đặt, phản ứng, công tắc cao, gương, nền, vực, bè và cầu, khóa thứ tự, 63 ấn; chạy theo hướng dẫn từng ải, thử reset khi kẹt.
- Save/challenge, menu, âm lượng, camera shake; đo Profiler CPU/GPU/GC, FPS; build Windows khi toàn bộ đạt.
