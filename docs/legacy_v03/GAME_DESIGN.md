# Game Design v0.3
Tên: Box Pusher Adventure: Elemental Dungeons — The Rune King. Side-scrolling pixel fantasy puzzle-action, single player Windows. Chiến binh khám phá 10 hầm ngục, giải khóa rune và hạ Rune King. Vòng chơi: combat → chest/gold → upgrade → puzzle → traversal → checkpoint → portal → next.

## Rune và kỹ năng
Wood: cơ bản. Stone: nặng, yêu cầu Titan Grip. Flame: cần sạc lửa. Frost: ma sát/độ giảm tốc thấp hơn, kích hoạt cầu băng ở chương 5. Storm: nhẹ, sạc sét, kích hoạt bè ở chương 6. Bệ nhận đúng nguyên tố và trạng thái sạc. Các bệ chốt lại sau khi đúng; chương 8–10 phòng 2 dùng thứ tự.

9 talent: Dash 30, Might 40, Flame 45, Frost 50, Storm 55, Double Jump 60, Blade 45, Armor 45, Vitality 40. 6 talent đầu mở lần lượt chương 2–7. 3 trang bị tùy chọn (tăng damage, giảm damage, thêm 2 tim). Mỗi chương có phần thưởng đủ cho talent bắt buộc. Không cho phép mua tùy chọn trước talent nhiệm vụ nếu chưa học.

## Quái
Slime áp sát, Skeleton truy đuổi, Bat dao động trên không, Mage bắn đạn, Guardian/Rune King bắn chùm 3 viên với báo trước. Quái thưởng vàng. Rương nhiệm vụ mở khi phòng sạch quái; hồi 2 tim. Rương phụ ở cao từ chương 7.

## Điều kiện kết thúc
2 phòng đều mở + nhân vật ở portal. 3 sao = hoàn thành, đạt thời gian mục tiêu 120+30*levelIndex giây, và còn hơn nửa máu không chết. Điểm = max(0, 2000+gold*3+health*100-floor(time*3)-moves*10-falls*150). Điểm là bản thử nghiệm, phụ thuộc vàng tích lũy, cần cân bằng sau playtest. Không phải leaderboard online.
