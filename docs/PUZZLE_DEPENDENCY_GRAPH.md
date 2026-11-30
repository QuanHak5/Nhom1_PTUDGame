# Phụ thuộc câu đố
Quái giữ chìa → chìa riêng theo ID → lồng vàng. Gương → khóa lam. Giá vũ khí miễn phí → receiver đúng loại → khóa vũ khí. Học phép → nạp miễn MP → phản ứng môi trường → relay nếu có → neo ấn. Boss: hộp đã nạp không bị khóa → I/II(/I) → hạ boss → rương/chìa. Mỗi phòng: dọn quái + rương + đủ ấn + kỹ năng bắt buộc (phòng 1) → mở cửa.
# HƯỚNG DẪN VƯỢT 10 ẢI — v0.8

Đây là lộ trình theo DungeonDesign, DungeonFactory và các điều kiện khóa trong source, chưa xác nhận bằng chơi thực tế. Mỗi ải gồm hai phòng. Tổng 63 hộp thường + 5 hộp boss. Giải đủ ấn, dọn quái, mở rương của cả hai phòng, vượt địa hình cuối tới cổng. Từ ải 4 giải ấn theo thứ tự trái sang phải.

## Cơ chế chung
- Hạ quái, nhặt vàng, click trái rương (chỉ hiện khi hết quái). P học kỹ năng bắt buộc trước khi chi vàng tùy chọn. Rương phòng 1 bảo đảm đủ giá kỹ năng bắt buộc theo bảng cấu hình.
- Lồng VÀNG cần chìa khóa riêng. Quái giữ chìa có dấu nhận biết; khi chết, chìa sinh gần rương trên nền an toàn. Đi nhặt, click sát lồng vàng. Nếu mất vật phẩm, hệ thống kiểm tra và sinh lại khi đủ điều kiện; sau khi sạch phòng mọi chìa còn thiếu sẽ được cung cấp. Không nhầm lồng xanh lam (gương) hoặc khóa xanh lá (cung). Khóa kép cần giải cả hai.
- Gương: click đúng gương khi ở gần. Từ trạng thái đầu, gương A xoay hai lần, gương B ba lần; quan sát tia đi ngang rồi đi lên tinh thể. Xoay đến đúng đường tia nếu trạng thái đã đổi.
- Bia cung: click giá cung miễn phí gần đầu phòng/ô; hướng chuột vào bia xanh lá trên cao, bắn chuột trái (không đứng sau vật cản). Chỉ mũi tên đúng loại mở được khóa. Cơ quan vũ khí khác có giá miễn phí cùng ô: dùng đúng vũ khí, cận chiến ở tầm gần hoặc bắn gậy vào tinh thể. Gỗ/Đá không cần nạp; Lửa/Băng/Sét học phép rồi 1/2/3 và Q sát hộp; Gió/Ánh sáng/Bóng tối/Từ tính đã nạp sẵn.
- E + A/D đẩy/kéo. F nhấc, nhảy giữ Space, nhìn theo hướng đặt rồi F. Đưa hộp tới phản ứng môi trường nếu có trước khi tới ấn. Chờ yên khoảng 0,3 giây để neo. T đặt lại hộp chưa neo; không xóa khóa đã mở. Nếu đặt bị chắn, đổi vị trí. Công tắc cao: dùng hộp làm bậc trước khi neo, đứng trên công tắc; ở ải cao dùng nhảy đôi.
- Boss: hộp chiến đấu riêng đã nạp sẵn, không nằm trong lồng. Đưa vào ấn I vàng, chờ phá giáp. Tấn công J/chuột trái, chuột phải và Q khi có mana. Khi tái giáp, chuyển hộp tới ấn II xanh; trùm cuối thêm lần về ấn I. Hộp boss không neo. Né tín hiệu báo đòn, đạn, địa chấn. Hạ hết quái để rương xuất hiện; không cần chìa khóa của chính boss để phá giáp.

## Từng ải

### Ải 01 — Cổng lãng quên
**Kỹ năng:** Không. **Ấn phòng 1 | phòng 2:** Gỗ | Gỗ, Gỗ.

Phòng 1: hạ Slime, mở rương, E đưa Gỗ vào ấn. Nhảy qua khe 1,25 m. Phòng 2: dọn quái, rương, hai Gỗ; có ô đặt ấn ngược hướng, đứng phía thích hợp để kéo. Qua cổng.

### Ải 02 — Tàn tích rêu phong
**Kỹ năng:** Lướt nhanh (30 vàng). **Ấn phòng 1 | phòng 2:** Gỗ, Gỗ | Gỗ, Gỗ.

Phòng 1: mở rương, học Dash, giải hai Gỗ. Nhảy và Shift qua vực 3,45 m. Phòng 2: hạ quái giữ chìa, nhặt chìa gần rương, mở lồng vàng hộp thứ nhất. Giải tiếp Gỗ thứ hai.

### Ải 03 — Hang pha lê
**Kỹ năng:** Sức mạnh (40 vàng). **Ấn phòng 1 | phòng 2:** Đá, Gỗ | Đá, Gỗ, Gỗ.

Phòng 1: học Sức mạnh; dùng Đá làm bậc bật relay trên cao trước khi neo. Nhận cung miễn phí, bắn bia ô Gỗ. Nhảy qua khe. Phòng 2: mở lồng vàng Đá, bắn bia Gỗ thứ hai, F mang Gỗ cuối lên bệ cao.

### Ải 04 — Ngục lửa
**Kỹ năng:** Ấn Lửa (45 vàng). **Ấn phòng 1 | phòng 2:** Lửa, Gỗ | Lửa, Đá, Gỗ.

Phòng 1: xoay gương, nạp Lửa, đưa sát dây leo và bật relay cao trước khi neo. Bắn bia Gỗ. Phòng 2: lấy chìa mở lồng Lửa, giải theo thứ tự; bắn bia Đá, dùng giá kiếm miễn phí và đánh cơ quan ô Gỗ cuối, sau đó F mang lên bệ.

### Ải 05 — Vực băng giá
**Kỹ năng:** Ấn Băng (50 vàng). **Ấn phòng 1 | phòng 2:** Băng, Gỗ | Băng, Đá, Lửa, Gỗ.

Phòng 1: gương, nạp Băng, dập màn lửa, neo ấn; bắn bia Gỗ. Cầu băng xuất hiện để sang phòng 2. Boss Golem Lửa: hộp Băng riêng vào I rồi II khi boss tái giáp. Dọn quái, mở rương, chìa lồng Băng; bắn bia Đá; dùng trượng ở ô Lửa bắn cơ quan tím, nạp Lửa; mang Gỗ cuối lên bệ.

### Ải 06 — Điện sấm sét
**Kỹ năng:** Ấn Sét (55 vàng). **Ấn phòng 1 | phòng 2:** Sét, Đá, Gỗ | Sét, Lửa, Gỗ.

Phòng 1: gương, nạp Sét, cấp điện và neo; bắn bia Đá; nhận rìu miễn phí và đánh cơ quan Gỗ. Đứng lên bè khi tới bờ, vượt vực 6,4 m. Phòng 2: lấy chìa lồng Sét, bắn bia Lửa, nạp đúng nguyên tố; mang Gỗ cuối lên bệ.

### Ải 07 — Đền chìm
**Kỹ năng:** Nhảy đôi (60 vàng). **Ấn phòng 1 | phòng 2:** Gỗ, Đá, Gió, Băng | Băng, Sét, Gỗ.

Phòng 1: gương Gỗ, bắn bia Đá, nhận giáo đánh cơ quan Gió và đưa Gió tới cơ quan nâng; nạp Băng, giải ấn. Dùng nhảy đôi/Shift vượt vực. Phòng 2: mở lồng Băng, bắn bia Sét; nạp cả hai; mang Gỗ cuối lên bệ qua bậc trung gian.

### Ải 08 — Hầm mộ đỏ
**Kỹ năng:** Các kỹ năng đã học. **Ấn phòng 1 | phòng 2:** Lửa, Băng, Ánh sáng, Đá | Lửa, Băng, Đá, Gỗ.

Phòng 1: gương Lửa, nạp, làm tan vật cản băng, bật relay cao bằng hộp + nhảy đôi; bắn bia Băng, nhận đao đánh cơ quan Ánh sáng và dẫn sáng; neo Đá cuối. Phòng 2: boss Kỵ sĩ Bóng tối, hộp Ánh sáng riêng I rồi II; dọn quái. Hộp Lửa khóa kép vàng và gương, Băng khóa bia, Đá lồng vàng thứ hai, Gỗ trên cao. Nhặt đủ hai chìa ở rương.

### Ải 09 — Vực ma thuật
**Kỹ năng:** Các kỹ năng đã học. **Ấn phòng 1 | phòng 2:** Sét, Lửa, Bóng tối, Gỗ | Sét, Lửa, Băng, Đá, Gỗ.

Phòng 1: gương Sét, cấp điện, bắn bia Lửa; đưa Bóng tối vào tia bảo vệ rồi neo, giải Gỗ. Phòng 2: boss Vệ binh Sấm sét dùng hộp Sét riêng I-II; dọn quái. Sét lồng vàng + gương, Lửa bia cung, Băng lồng vàng thứ hai và cơ quan gậy phép; Đá, Gỗ trên bệ. Nạp nguyên tố đúng trước khi neo.

### Ải 10 — Vua cổ ngữ
**Kỹ năng:** Tất cả kỹ năng đã học. **Ấn phòng 1 | phòng 2:** Đá, Băng, Từ tính, Ánh sáng, Gỗ | Lửa, Băng, Sét, Đá, Bóng tối.

Phòng 1: boss Nữ hoàng Băng dùng hộp Lửa riêng I-II. Dọn quái, giải gương Đá, bật relay cao; bắn bia Băng; đưa Từ tính tới chốt kim loại, Ánh sáng tới cơ quan sáng, Gỗ cuối. Phòng 2: Vua Cổ ngữ dùng hộp Từ tính riêng I-II-I. Sau khi dọn quái: Lửa khóa kép gương + chìa, Băng bia cung, Sét khóa chìa thứ hai + cơ quan rìu, Đá, Bóng tối chặn tia rồi F đưa lên bệ. Qua cổng cuối.

## Nghiệm thu
Nếu hộp bị kẹt thử T khi đứng ngoài điểm xuất phát. Nếu lỗi chưa giải được, báo ải/phòng, số ấn, màu khóa, chìa HUD, ảnh và Console. Không bỏ qua khóa hoặc chỉnh HP boss để giả lập phá đảo.


## Cập nhật v0.10
Đọc QA_REPORT_V010.md, LEVEL_SOLUTION_V010.md, STATIC_VALIDATION_V010.txt và README.md ở thư mục gốc. Quy tắc v0.10 thay thế yêu cầu mua kỹ năng và mở rương trong tài liệu cũ. Không có dữ liệu runtime mới; không coi các mục tiêu là đã nghiệm thu. Nguồn V10 PNG/WAV nguyên bản procedural được tạo bằng tools/generate_v10_art.py và tools/generate_v10_ambient.py.
