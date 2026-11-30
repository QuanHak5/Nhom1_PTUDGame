# BOX PUSHER ADVENTURE — HẦM NGỤC NGUYÊN TỐ v0.4

## Mục tiêu phiên bản
Giải đố vật lý với hộp là trọng tâm. Chiến đấu, kỹ năng, vàng và kho báu hỗ trợ việc vượt ải, không thay thế câu đố. Giữ Unity 6000.6.2f1, Scene runtime, Built-in pipeline, Input Manager, GUID cũ.

## Luật chính thức
- Mỗi ải có hai phòng; hạ quái, mở rương nhiệm vụ bằng J, mua kỹ năng bắt buộc (ải 2–7), giải đủ ấn, rồi vượt địa hình và đến cổng.
- J gần rương mở được ưu tiên mở rương; nếu rương khóa do còn quái, J vẫn chém. Không còn phím F. J chém theo hướng nhìn, combo 3 đòn, đòn 3 mạnh hơn. Q tự nạp hộp nguyên tố chưa nạp trong tầm nhìn/tầm tương tác; nếu không có hộp, Q thi triển phép đang chọn; 1/2/3 chọn Lửa/Băng/Sét.
- Gỗ không cần kỹ năng; Đá nặng cần Sức mạnh; Lửa/Băng/Sét cần kỹ năng tương ứng và nạp Q. Hộp đúng loại, đã nạp, đứng yên gần tâm ấn ít nhất 0,28s mới khóa. Hộp khóa gắn tĩnh vào bệ, không thể tái sử dụng, T không dời hộp này. T chỉ đưa hộp chưa khóa về chỗ xuất phát, bỏ qua vị trí đang có nhân vật đứng. Hộp rơi vực tự khôi phục nếu chỗ xuất phát trống.
- Công tắc cao: ải 3, 4, 8, 10 ở phòng 1; dùng hộp làm bậc leo lên công tắc, sau đó trở lại đưa hộp vào ấn. Các phòng có nhiều ấn từ ải 4 có vách khóa theo thứ tự trái sang phải. Hộp băng mở cầu băng ải 5; hộp sét mở bè ải 6.
- Máu 6 mặc định, 8 khi mua Sinh lực; mở rương thường hồi 3 máu ở ải 1–3, 2 máu về sau, không vượt tối đa. Trúng đòn có miễn sát thương 1,35s đầu game / 1,05s về sau, phản hồi nhấp nháy và đẩy lùi. Giáp giảm đòn nặng, tối thiểu 1. Lướt miễn sát thương đòn đánh, không miễn rơi vực. Rơi vực mất 1 máu và hồi về đầu phòng 1 hoặc checkpoint phòng 2; hết máu mới thất bại. Hồi sinh ở checkpoint được hồi đầy, giữ tiến độ, giảm điểm.
- Đánh thường có khung lấy đà và trúng đòn sau khoảng 0,10s; phép trúng sau khoảng 0,21s. Bị thương hủy đòn chưa trúng. Chạy có gia tốc/hãm, 8 khung chạy; 4 khung chém, 4 khung phép, pose rơi/đáp/lướt, hiệu ứng chém và 3 phép. Không đổi collider theo animation.
- 3 sao: hoàn thành, đạt thời gian mục tiêu, đạt lượt đẩy và không rơi/đặt lại hộp. Điểm dùng vàng kiếm trong ải, không dùng số dư vàng cũ. Vàng/kỹ năng chỉ lưu khi thắng. Save mới `BPA.Dungeon.v04.` tách biệt v0.3, không xóa save cũ. Kỹ năng nhiệm vụ phải mua trước trang bị khác nếu chưa học; vàng rương đầu cộng quái đủ theo thiết kế. Các mốc điểm và độ khó cần playtest thực tế.

## Tình trạng xác minh
Chỉ kiểm tra tĩnh; chưa có Unity Editor để biên dịch hoặc chơi thử. Không tuyên bố ổn định cho đến khi chạy bộ test trong docs/DUNGEON_TEST_PLAN.md.

Nguồn chính: DungeonDesign, DungeonFactory, DungeonRun, Player, DungeonRoom, DungeonRuneBox, DungeonSeal, DungeonRelay, DungeonPuzzleGate. Không chạy legacy builder. Tài liệu v0.3 nằm trong legacy_v03. Link ChatGPT share do người dùng cung cấp chỉ hiện tiêu đề khi truy cập; không lấy nội dung chưa xem được làm căn cứ.
