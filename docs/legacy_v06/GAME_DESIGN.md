# Thiết kế v0.6 – Cổ ngữ chiến binh
Game 2D physics puzzle-platformer hành động hầm ngục, 10 ải, mỗi ải hai phòng. Box là điều kiện qua ải, không thể bỏ qua bằng sát thương. Cơ chế v0.4 giữ lại: 5 loại hộp Gỗ/Đá/Lửa/Băng/Sét, nạp L, giữ U đẩy/kéo, ấn khóa hộp, công tắc cao, cầu băng, bè sét, phân vùng thứ tự, hồi sinh và 3 sao.

## Nhịp chơi
Chiến đấu → vật phẩm rơi → nhặt vàng/chìa → rương xuất hiện → J mở rương → học/trang bị → giải cơ quan phụ → vận chuyển hộp → ấn → cửa → vượt địa hình → phòng tiếp theo. Không cộng vàng quái vào ví ngay lúc chết. Vật phẩm hút khi lại gần, không rơi khỏi map. Rương chính và rương bí mật chỉ xuất hiện khi dọn sạch phòng tương ứng.

## Trang bị và kỹ năng
|Vũ khí|Giá|Đánh thường|K tuyệt chiêu|
|---|---:|---|---|
|Kiếm|0|Combo nhanh, đòn 3 +1|Tam trảm, ba nhát theo thời gian|
|Gậy phép|55|Cầu phép 7,5m|Năm cầu phép hình quạt|
|Cung|50|Tên 9m|Ba tên xuyên nhiều quái|
|Giáo|65|Đâm dài 2,65m|Xuyên kích tầm xa hơn|
|Đao|75|Quét hai phía|Trăng khuyết, diện rộng|
|Rìu|90|Đòn chậm, 3 sát thương cơ bản|Địa chấn hai phía|
J có đệm đầu vào cuối thời gian hồi; K có hồi riêng 5,5s. L nạp hộp hoặc phép học: lửa đạn 3 damage, băng vùng làm chậm 2, sét xuyên mục tiêu 2. 1/2/3 chọn nguyên tố. 9 kỹ năng học cũ; 6 nâng cấp cao: Lửa +2, Băng +1, Sét +2, Tinh thông K +1, Thể lực +2 máu, Tập trung giảm hồi L/K. Máu 6–10, vẫn giữ miễn thương, giáp, hồi rương và checkpoint v0.4. Không mua trang bị tùy chọn nếu phần tiền còn lại không đủ học kỹ năng bắt buộc hiện tại. Rương phòng 1 bảo đảm giá kỹ năng + ít nhất 8 vàng. Save riêng BPA.Dungeon.v06.

## Hộp và khóa
Hộp caged bị khóa vị trí X/Y; bộ đếm khóa độc lập bảo đảm gỡ một khóa không giải phóng hộp khi còn khóa khác. Lồng sắt mở bằng J với chìa từ quái cuối. Gương quay 45 độ, tính phản xạ theo tiếp tuyến, nguồn -> A -> B -> receiver; đúng hướng gỡ khóa ánh sáng. Bố trí mạch độc lập, không mô phỏng quang học toàn cảnh. Y nhấc hộp trên đất, giữ phía trên đầu bằng Rigidbody2D kinematic, cast kiểm tra vật cản; bỏ nếu vật cản, đặt sang bên nhìn, khôi phục dynamic; không lướt/đánh/thi triển phép khi đang nhấc. Hộp nặng vẫn cần Might. Hộp đã neo không thể nhấc hoặc reset. Bệ nâng cao 0,92m đầu game, 0,73m + 0,79m về sau.

## Tăng độ khó
|Ải|Cơ chế chủ đạo|
|---|---|
|1 Cổng lãng quên|Slime, vàng rơi, J mở rương, hộp gỗ|
|2 Tàn tích rêu phong|Lướt, lồng sắt, chìa khóa|
|3 Hang pha lê|Sức mạnh, hộp đá, công tắc cao, ấn nâng|
|4 Ngục lửa|Lửa, gương, công tắc, khóa tuần tự|
|5 Vực băng giá|Băng, cầu băng, boss mini|
|6 Điện sấm sét|Sét, bè, pháp sư|
|7 Đền chìm|Nhảy đôi, bệ hai tầng|
|8 Hầm mộ đỏ|Cage + mirror độc lập, nhiều nguyên tố, boss mini|
|9 Vực ma thuật|Nhiều khóa, Guardian, mạch gương|
|10 Vua cổ ngữ|Boss 28 HP, bốn ấn, công tắc cao, gương/lồng/bệ|
Boss luân phiên đạn quạt, địa chấn, đạn mạnh; báo trước, nhịp nhanh hơn khi <=50% HP. Quái thường có lấy đà, đánh, hồi phục và chết, không sát thương chạm liên tục. Mỗi môi trường giữ bộ nền/tile riêng, thêm chuỗi xích, pha lê trần, bệ né và địa hình theo cụm. Đây là thiết kế và source thực tế, không phải playtest đã hoàn thành.

## v0.6 – Mana và phản hồi chiến đấu
100 MP đầu ải; K Kiếm/Gậy/Cung/Giáo/Đao/Rìu 24/36/30/28/32/40 MP; L Lửa/Băng/Sét 20/24/26 MP. Nạp hộp miễn phí. Sau .85s hồi 9 MP/s; đánh thường trúng +3 MP, rương chính +45, bí mật +20. Địa chấn rìu chỉ dùng khi đứng đất, trúng địch cùng tầng. Giáo đâm theo dải hẹp, cung tên xuyên khi K, gậy K cầu năng lượng nổ lan. J mở rương, lồng, gương khi phòng đã sạch; nếu chưa sạch ưu tiên đánh. ←←/→→ trong .30s lướt khi học; ↑ lần 2 trên không khi học. U giữ kéo/đẩy; Y nhấc/đặt; P shop; L phép/nạp. UI icon và xu, giá, mana.
