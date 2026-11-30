# Nâng cấp RC6 của Hà cho Level 01–02

## Level 01 · Cổng lãng quên

Đường chính giữ nguyên. Dọn phòng 1, leo dây ở x=7,5, gạt cần x=10,1 trên kho và đặt B01 lên ấn x=6,7. Cầu gỗ xuất hiện khi ấn sáng. Cửa yêu cầu cả ấn và quái trong phòng. Qua cầu, đặt B02 và B03 lần lượt lên hai ấn, rồi tới cổng cuối x=32.

- Khi tới gần hộp, ấn, chân dây hoặc cần gạt, HUD hiển thị thao tác theo phím đang được gán. Dấu xanh bạc hà chỉ đường chính về phía cầu và cửa cuối. Dấu vàng chỉ nhánh cao.
- Ấn sáng có âm Rune và hiệu ứng tại chỗ. Cầu có âm V11Awaken khi hiện cùng thông báo riêng. Cửa giữ âm Door và thêm hiệu ứng ngay khi mở.
- Từ mép trái kho cần gạt, nhảy **sang trái** lên bậc hẹp khoảng x=6,1 rồi nhảy tiếp sang kho bị quên ở cao độ y=2,84. Cả hai bước dùng nhảy thường.
- Gạt cần phụ ở x=4,73. Đứng bên phải hộp Gỗ phụ, giữ phím đẩy/kéo để đẩy hộp sang trái tới ấn x=2,22. Thả phím và đợi ấn sáng. Bệ bí mật hiện phía trên kho. Nhảy lên bệ và mở rương khoảng **(2,60; 4,25)** để lấy **22 vàng và hồi 20 mana**. Rương cần dọn quái phòng 1 như các rương phụ khác.
- Hộp và ấn phụ dùng riêng cho kho. Ấn phụ không tăng số ấn chính, không cấp điện cho cầu chính và không mở cửa phòng.

## Level 02 · Tàn tích rêu phong

- **Tuyến thường.** Xuống hầm gạt cần chính, đưa B01 và B02 vào ấn, nhảy rồi Dash qua cầu đổ. Dash có sẵn ở màn này. Dọn phòng 2, leo kho, lấy chìa và mở lồng B03. Đưa B03 và B04 vào ấn rồi đi tới cổng x=42. Sàn chính và hành trình của các hộp bắt buộc giữ nguyên.
- **Hầm rêu.** Sau khi dọn quái phòng 1, gạt cần chính giữa hầm ở x=10,5 rồi cần phụ có dấu vàng ở x=11,78. Cần phụ cần điện từ cần chính. Quay lại phía trái hầm để mở rương gần **(9,27; −0,83)**, nhận **18 vàng và hồi 20 mana**. Cần phụ không có vai trò trong ấn chính. Vùng tuần tra của slime hầm được thu về phía giữa để chừa lối thoát bên phải.
- **Tuyến khó.** Từ kho chìa, đi qua phần nối bệ bên phải. Đẩy hộp Gỗ phụ tới dấu vàng khoảng x=35,86 và thả phím. Nhảy lên hộp. Nhảy thẳng lên lần nữa và Dash sang phải khi chân cao hơn ban công. Đáp trên ban công y=3,56, mở rương khoảng **(39,08; 4,08)** để lấy **30 vàng và hồi 20 mana**. Có thể xuống lại sàn chính qua mép ban công hoặc phím xuống bệ. Màn dùng Dash miễn phí và nhảy thường, không cần Nhảy đôi.
- Dấu vàng ở chân dây và vùng sáng trên kho chỉ lên vị trí chìa. Chìa thật vẫn xuất hiện từ quái mang chìa theo logic hiện có. Dấu dẫn đường và rương cao không thay thế việc nhặt chìa hoặc mở lồng.

## Phạm vi và tương thích

| Tệp | Nội dung |
| --- | --- |
| `Assets/Scripts/DungeonFactory.Campaign.cs`, `DungeonFactory.EarlyUpgrades.cs` | Bố cục, chỉ dẫn, cơ quan phụ và phần thưởng của Level 01–02. |
| `DungeonEarlyGuidance.cs`, `DungeonEarlyFeedback.cs`, `DungeonRun.cs` | Chỉ dẫn ngữ cảnh và phản hồi dùng HUD và hệ VFX hiện có. |
| `DungeonFactory.Crystal.cs`, `DungeonSeal.cs`, `DungeonRelay.cs`, `DungeonBonusChest.cs`, `DungeonSealReward.cs` | Tái sử dụng hộp, ấn, cần, rương và cầu. Nhánh tùy chọn được chọn rõ tại nơi dựng Level 01–02. |
| `DungeonAuditRunner.cs` | Cập nhật kỳ vọng hộp và cần gạt của hai màn trong audit. |
| Ba tệp `.cs.meta` đi kèm script mới | GUID dành cho ba script mới. |

Scene, GUID đang có, dữ liệu bố trí Level 03–10, điều khiển và namespace save giữ nguyên. Hint RC6 vẫn đọc các ấn chính. Reset hộp khôi phục hộp phụ chưa neo bằng cùng cơ chế với các hộp khác. Hộp đã neo và cần đã bật được giữ giữa các lần Reset hộp. Retry nạp lại scene, hộp, cơ quan và rương. RC6 không có luồng Undo riêng.

## Kiểm thử

Đã dùng Unity 6000.6.2f1 trên bản sao có vùng lưu thử riêng. Bản dự án trên ổ B không dùng dữ liệu lưu của lượt kiểm thử.

| Ca | Kết quả |
| --- | --- |
| Nhập và biên dịch | Batch Mode trả mã 0. Audit tài nguyên RC6 đạt và xác nhận 11 scene trong build. |
| Đường chính 01 | Trong Play Mode, hộp tới đúng ba ấn bằng lực đẩy/kéo của Player. Cần chính cấp điện cho ấn. Cầu có collider sau khi ấn sáng, hai cửa mở, nhân vật đi qua cầu và đạt Victory khi bỏ qua kho phụ. |
| Nhánh phụ 01 | Nhảy qua hai bệ lên kho. Cần phụ một mình không hiện bệ thưởng. Đưa hộp phụ lên ấn làm bệ xuất hiện mà không tăng tiến độ chính. Nhân vật nhảy tới rương và nhận đúng 22 vàng một lần. |
| Đường chính 02 | Dash miễn phí hoạt động qua cầu đổ. Lồng từ chối trước khi có chìa và mở sau khi nhặt chìa trên kho. Hộp tới đúng bốn ấn và đạt Victory khi bỏ qua hai phần thưởng mới. |
| Nhánh phụ 02 | Cần phụ cần điện từ cần chính. Rương hầm cho 18 vàng và rương ban công cho 30 vàng. Đã đẩy hộp lên dấu, nhảy lên hộp rồi Dash tới ban công bằng trạng thái Dash thật của Player. |
| Reset và Retry | Hộp phụ chưa neo về đúng chỗ, hộp neo giữ nguyên, tải lại scene trả ấn và cửa chính về trạng thái ban đầu. |
| Hình ảnh | Direct3D 11 render được hai nhánh cao. Đã đối chiếu bậc, bệ kho, ban công và chỉnh các mũi tên theo đúng hướng đường đi. |
| Level 03–10 | All-Chamber Spawn Audit đạt cả 10 màn trong Play Mode. Cảnh, ID, bố cục sinh map 03–10 và mã điều khiển trùng với RC6 ban đầu. |

Probe gọi điều khiển vật lý của Player cho các đoạn đẩy, nhảy và Dash. Nó đặt nhân vật ở đầu mỗi bài kiểm tra, gọi thao tác tương tác trực tiếp và hạ quái bằng fixture. Các mục này chưa được xác minh qua bàn phím, chuột và một lượt chơi liền mạch. Unity Editor ghi một ngoại lệ lập chỉ mục của Unity Search khi khởi động, sau đó hoàn thành test với mã thoát 0.

## Kiểm tra thủ công còn lại

- Chơi hai màn từ Main Menu bằng chuột và bàn phím. Kiểm tra nhập đúng phím remap, leo dây, click cần/lồng/rương, nhịp giao tranh, độ rõ của HUD, âm thanh và hiệu ứng với thiết lập giảm VFX.
- Thử rơi khỏi ban công, đẩy hộp phụ ra mép, Reset hộp bằng phím thật và Retry bằng giao diện. Chơi thử nhánh cao cả trước và sau khi mở cửa cuối.
- Các màn 03–10 vẫn cần chơi toàn bộ nếu dùng bản này để nghiệm thu phát hành. Kiểm thử tải và cấu trúc phòng không thay thế vòng chơi đầy đủ.
