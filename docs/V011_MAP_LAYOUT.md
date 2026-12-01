# Bản đồ v0.11 — tuyến khám phá khai báo tay
Các bố cục vật lý vẫn được dựng khi scene chạy bằng `DungeonFactory.cs`. `UpperV11` lưu 20 mảng (x bắt đầu, chiều rộng, y tâm bệ); `TunnelV11` lưu 20 vị trí hầm. `BuildSealBalcony` tạo hai bậc ẩn và tinh thể sau ấn đầu. Mỗi room có đường chính trên nền phẳng và không cần thu thập vật phẩm tùy chọn. Cell tăng từ 9/11/12 lên 10/12/14 đơn vị. Không thay đổi số ấn, khóa, mạch gương, bia cung và boss.

| Ải | Định hướng / tuyến cao | Hầm phòng | Nhánh mở bởi Box | Số Box thường |
|---|---|---|---|---:|
| 01 Cổng lãng quên | 3 bệ mỗi phòng, nhập môn | Không | Nhánh thưởng cũ | 3 |
| 02 Tàn tích rêu phong | 4 bệ, tuyến leo thấp, lướt miễn phí | Không | Nhánh thưởng cũ | 4 |
| 03 Hang pha lê | 4 bệ, đỉnh 3.4/3.3m | P1 | Ban công và tinh thể | 5 |
| 04 Ngục lửa | 4 bệ, cao tới 3.6m, né bẫy | P1 + P2 | Ban công và tinh thể | 5 |
| 05 Vực băng giá | 4 bệ, cầu băng chính giữ nguyên | P1 + P2 | Ban công và tinh thể | 6 |
| 06 Điện sấm sét | 4 bệ, bè sét chính giữ nguyên | P1 + P2 | Ban công và tinh thể | 6 |
| 07 Đền chìm | 5 bệ, nhảy đôi miễn phí | P1 + P2 | Ban công và tinh thể | 8 |
| 08 Hầm mộ đỏ | 5 bệ, ấn sinh chìa khóa | P1 + P2 | Ban công và tinh thể | 9 |
| 09 Vực ma thuật | 5 bệ, đỉnh ~4.1m | P1 + P2 | Ban công và tinh thể | 10 |
| 10 Chúa Tể Hư Vô | 5 bệ, đỉnh ~4.2m, boss cuối | P1 + P2 | Ban công và tinh thể | 11 |

### An toàn logic
- Mỗi hầm dài 3.4m, đáy cao -1.45m, mặt đường một chiều y=0, bậc thoát trung gian cao -0.66m. Vị trí hầm nằm trong vùng chiến đấu, không dưới các ấn chính.
- Chiều cao nhảy lý thuyết 1.23m theo JumpSpeed=8.5, gravity=3×9.81. Bước thoát hầm nhỏ hơn giới hạn đó. Kiểm tra tĩnh không thay thế thử va chạm thật.
- Tầng cao nằm trong vùng chiến đấu, không vượt cửa 7.6m. Bệ một chiều không yêu cầu Dash/DoubleJump để đi đường chính. Thử thực tế việc tránh kẹt và ngắm qua bệ.
- Không có rương hoặc mua kỹ năng là predicate để mở cửa. Đồ thị phụ thuộc giữ nguyên 7 unlock, 5 charge, 3 key source hướng từ ấn trước sang ấn sau.

### Phạm vi
Đây là mở rộng hình học theo cấu hình thủ công, chưa phải thiết kế 10 scene Metroidvania hoàn toàn mới. Hầm nông là kho tùy chọn, không có hệ thống bản đồ nhiều phòng kết nối phi tuyến hoặc phòng bí mật độc lập bằng Scene. Cần playtest để điều chỉnh chiều rộng, độ khó, nhịp chiến đấu.
