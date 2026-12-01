# GDD v0.7 — Nguyên giới cổ ngữ
## Mục tiêu
Physics puzzle-platformer 2D: chiến đấu tạo tài nguyên, kỹ năng mở khả năng, hộp và môi trường quyết định thắng. Tham khảo nguyên tắc thiết kế từ Dead Cells (phản hồi/nhịp), Trine (vật lý/kết hợp), Celeste (điều khiển/bố cục), Soul Knight (vũ khí/phần thưởng), không sao chép asset.
## Gameplay
Cốt truyện 10 ải, hai phòng/ải, 41 ấn. Kỹ năng bắt buộc được mở theo ải 2–7. Cơ chế: chìa khóa, lồng, gương phản xạ, relay cao, hộp nặng, bệ, cầu băng, bè sét, phản ứng môi trường, boss 2 giai đoạn. Chi tiết xem HUONG_DAN_VUOT_10_AI.md.
## Chiến đấu
6 vũ khí như v06, mana 100; đánh thường miễn phí, K/L phép tiêu hao, nạp hộp miễn phí. Hai ô vũ khí, kho, H/G/J, 5 cấp rèn. Cấp rèn: Thường/Hiếm/Tinh anh/Sử thi/Huyền thoại; bonus ST lần lượt 0/1/1/2/2, tuyệt chiêu cấp Huyền thoại thêm 1. Nâng bằng vàng; không loot ngẫu nhiên cấp hiếm. Rung camera có thể tắt; âm SFX tách khỏi nhạc.
## Nguyên tố
Gỗ = công tắc, Đá = trọng lượng; Lửa đốt dây leo/làm tan băng, Băng dập màn lửa/tạo cầu, Sét cấp điện/bè; Gió tạo luồng nâng, Ánh sáng truyền tia đến tinh thể, Bóng tối chặn tia, Từ tính hút chốt kim loại chuyên dụng. Tất cả neo đúng ấn riêng; 4 loại mới xuất hiện lần lượt ở ải 7–10, nạp sẵn; không thêm phép chiến đấu mới. Không mô phỏng mọi phản ứng chéo giữa các vật thể.
## Replay
Story và 3 thử thách có tiêu chí riêng, thử thách ngày offline chọn ải đã qua. Không lưu kinh tế của challenge vào story. Mục tiêu sao, thời gian/lượt trong DungeonDesign.cs.
## Phạm vi
20 bố cục với bảng layout định sẵn và bệ cao phụ; chưa thiết kế nhánh map độc lập hay editor level. Boss cùng họ Guardian với 3 mẫu đòn, chưa có 5 model/AI boss hoàn toàn khác nhau.
