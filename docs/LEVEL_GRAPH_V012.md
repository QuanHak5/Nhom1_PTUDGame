# Đồ thị điều kiện v12 Alpha 1
Đây là đồ thị bổ sung trên đồ thị v11, không phải 10 layout mới hoàn toàn. Các phòng có bệ một chiều; thang W/S vào tuyến trên.

| Ải | Phòng 1, điều kiện mới cho ấn đầu | Phòng 2 |
|---|---|---|
| 1 | Không thêm (giữ tutorial v11) | Giữ nguyên |
| 2 | Công tắc kho trên | Key từ quái tại kho trên; key từ ấn giữ nguồn cũ |
| 3 | Công tắc hầm dưới + công tắc cao cũ tại cell | Key từ quái tại kho trên; key từ ấn giữ nguồn cũ |
| 4 | Công tắc hầm dưới + công tắc cao cũ tại cell | Key từ quái tại kho trên; key từ ấn giữ nguồn cũ |
| 5 | Công tắc hầm dưới + công tắc cao mới tại kho | Key từ quái tại kho trên; key từ ấn giữ nguồn cũ |
| 6 | Công tắc hầm dưới + công tắc cao mới tại kho | Key từ quái tại kho trên; key từ ấn giữ nguồn cũ |
| 7 | Công tắc hầm dưới + công tắc cao mới tại kho | Key từ quái tại kho trên; key từ ấn giữ nguồn cũ |
| 8 | Công tắc hầm dưới + công tắc cao cũ tại cell | Key từ quái tại kho trên; key từ ấn giữ nguồn cũ |
| 9 | Công tắc hầm dưới + công tắc cao mới tại kho | Key từ quái tại kho trên; key từ ấn giữ nguồn cũ |
| 10 | Công tắc hầm dưới + công tắc cao cũ tại cell | Key từ quái tại kho trên; key từ ấn giữ nguồn cũ |

Luồng: thang/bệ → đứng tại relay → ấn đầu đủ điều kiện (vẫn cần hộp đúng, nguồn năng lượng và các khóa gốc). Hầm: S xuống, đứng ở relay phải, nhảy bậc trái lên. Key quái: hạ carrier → key nổi tại kho trên → click nhặt → mở cage đúng ID. Key từ seal vẫn xuất hiện cạnh seal, không auto cấp. Không có phụ thuộc vào rương/shop.
Chưa mô phỏng vật lý hay chứng minh toàn bộ tuyến đi; cần playtest từng ải.

## Alpha 2
Giữ dependency Alpha 1, mở rộng hầm theo từng phòng 4.7–6.0m, thêm ladder/bậc, không thêm điều kiện ấn. Không thay đổi danh sách Box/skill.
