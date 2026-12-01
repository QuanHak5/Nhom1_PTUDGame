# Level Preview Editor · Box Pusher Adventure RC6

Unity **6000.6.2f1**. Công cụ hiển thị bố cục và đồ họa của **Level01–Level10** trong **Scene View** ở Edit Mode, đồng thời cho chỉnh một số vị trí đã được xác định.

## Mở và tìm đối tượng

1. Mở Unity và đứng ở Scene chính của project. Có thể dùng một scene Level đang mở hoặc Main Menu.
2. Chọn **Tools → Box Pusher Dungeon → Preview Level**. Nếu scene hiện hành là một Level RC6, cửa sổ chọn sẵn Level đó.
3. Dùng danh sách **Màn** để chuyển sang Level01–Level10. **Toàn màn** lấy lại khung của bản đồ. Có thể dock cửa sổ Preview cạnh Scene View.
4. Chọn **Schematic Preview** để xem sơ đồ hoặc **Visual Preview** để xem Sprite và nền. Cả hai chế độ dùng chung danh sách đối tượng và công cụ vị trí.
5. **Lọc danh sách** tìm theo tên của đối tượng. Bấm một dòng để đưa đối tượng vào giữa Scene View, làm nổi viền và hiện X, Y. Có thể sao chép tọa độ để đối chiếu mã. Tọa độ hiển thị là gốc của đối tượng trong bố cục, có thể khác với cao độ mặt trên của collider.
6. **Ẩn** hoặc đóng cửa sổ để bỏ lớp vẽ. Khi Play, Preview tự ẩn. Sau khi Stop, nhấn **Tạo lại Preview** để xem tiếp. Thoát Prefab Mode trước khi tạo Preview.

## Chế độ hiển thị

### Schematic Preview

- **Lớp hiển thị** lọc địa hình, Player, hộp, ấn và cần, cửa, gương, thang và bè, quái, boss, đường đi hoặc phần thưởng. Viền đánh dấu collider hoặc phạm vi của đối tượng.
- Nét chấm biểu thị đối tượng có Sprite hoặc collider đang tắt khi khởi tạo, ví dụ một số cầu, rương hoặc đường tắt có điều kiện.

### Visual Preview

- Scene View hiển thị nền xa, lớp đá, ánh sáng, bóng tiền cảnh và sương theo biome của màn. Địa hình, Sprite, vật liệu, kích thước, hướng lật, Sorting Layer và Order in Layer được lấy từ bố cục mà factory tạo.
- Pan bằng chuột giữa và cuộn để zoom trong Scene View. Nền dùng công thức parallax của camera runtime với vị trí, độ zoom và tỷ lệ khung của **Scene View 2D**. Để xem một đoạn ở tỷ lệ gần lúc chơi, phóng gần khu vực đó. **Toàn màn** thu nhỏ để xem bố cục tổng thể.
- Bật **Hiện viền sơ đồ** để đối chiếu Sprite với collider và đối tượng có điều kiện. **Lớp sơ đồ và danh sách** lọc viền và danh sách. Hình nền và Sprite vẫn thể hiện trạng thái khởi tạo của màn.
- Sprite hiển thị ở vị trí đã lưu. Tọa độ nháp xuất hiện dưới dạng viền vàng hoặc đỏ trong cả hai chế độ. **Apply** cập nhật Sprite theo vị trí mới.
- Đây là ảnh chụp trạng thái khởi tạo. Player dùng Sprite idle của trang phục hiện tại. Ánh sáng lấy mẫu tại thời điểm 0. Chuyển động camera theo Player, animation, hạt, chiến đấu, UI và đối tượng xuất hiện sau khi kích hoạt được xem trong Play Mode.

## Chỉnh vị trí

1. Chọn đối tượng từ danh sách Preview. Mục được phép chỉnh có mũi tên vàng theo trục **X** trong Scene View và ba giá trị **Gốc**, **Đã lưu**, **X nháp**. Kéo mũi tên hoặc nhập số vào ô **X nháp**. Cao độ Y chạy theo bố cục gốc.
2. Viền trắng là vị trí đã lưu. Viền vàng là vị trí nháp hợp lệ. Editor cảnh báo và khóa **Apply** khi X vượt vùng cho phép, chạm collider đang bật hoặc thiếu mặt đỡ.
3. **Apply** ghi vị trí X của đối tượng vào asset của màn. **Revert** hủy nháp của đối tượng đang chọn. **Về mặc định** xóa mục đã lưu để dùng lại tọa độ C#.
4. Có thể dùng **Edit → Undo/Redo** cho thao tác nháp, Apply và Về mặc định. Nháp giữ trong cửa sổ khi đổi màn và không được đưa vào Play. Đóng cửa sổ hoặc biên dịch lại bỏ nháp trong bộ nhớ.

| Màn | Các đối tượng hỗ trợ | Vùng X |
| --- | --- | --- |
| 01–10 | Điểm xuất hiện đầu màn của Player | 1,15–1,90 |
| 01 | Hộp Gỗ phụ tại kho bị quên · `L01-OPT` | 3,48–3,90 |
| 01 | Rương kho bị quên · `L01-SECRET-CHEST` | 2,16–2,95 |
| 02 | Hộp Gỗ phụ trên bệ đà · `L02-OPT` | 35,27–35,63 |
| 02 | Rương ban công · `L02-HIGH-CHEST` | 38,75–39,16 |
| 02 | Rương hầm · `L02-CELLAR-CHEST` | 9,05–9,51 |

Địa hình, hộp bắt buộc và hộp boss, chìa khóa, ấn, cửa, gương, lồng, thang, quái và boss vẫn chỉ xem. Các điểm hồi sinh sau khi rơi hoặc tại checkpoint do gameplay quản lý. **Retry** nạp điểm xuất hiện đã lưu. **Reset hộp** dùng tọa độ mới cho hộp phụ chưa neo. Rương vẫn giữ điều kiện mở và phần thưởng gốc.

## Bố cục nằm ở đâu

`DemoScene.Awake()` đọc `levelIndex` rồi gọi `DungeonFactory.Build()` đối với các scene gốc RC6. Vì vậy một scene vừa mở ở Edit Mode chỉ có gốc **Box Pusher Adventure**. Các nhánh bố cục đang dùng là:

| Màn | Nguồn bố cục |
| --- | --- |
| Level01–02 | `Assets/Scripts/DungeonFactory.Campaign.cs` và `DungeonFactory.EarlyUpgrades.cs` cho các nhánh phụ |
| Level03 | `Assets/Scripts/DungeonFactory.Crystal.cs` |
| Level04–10 | `Assets/Scripts/DungeonFactory.World20.cs`, gồm các bảng `Plan20` và `Slot20` |
| Quy ước chung | `DungeonDesign.cs` định nghĩa tên, thứ tự ấn, loại hộp, loại boss và cấu hình dùng chung. `DungeonRun.cs` quản lý phiên chơi. |

Preview chạy cùng factory RC6 trong một scene tạm, với gốc sinh đối tượng được vô hiệu hóa. Sơ đồ giữ lại tọa độ, kích thước và nhóm rồi vẽ bằng Handles. Visual Preview sao chép Transform và SpriteRenderer sang một Preview Scene riêng của Unity, dùng lại Sprite và vật liệu đã được `DemoArt` nạp từ `Assets/Resources/Art`. Scene tạm chứa đối tượng gốc được đóng ngay sau khi trích xuất. Công cụ sinh scene của demo cũ có đường gọi qua `SceneFactory` riêng, vì vậy nhóm dùng **Preview Level** cho các map RC6.

Preview Scene đồ họa chỉ được camera Scene View của stage chính vẽ. Cửa sổ tái sử dụng bộ SpriteRenderer khi đổi chế độ trên cùng bố cục. Đổi màn, tạo lại, ẩn, đóng cửa sổ hoặc bắt đầu Play sẽ giải phóng bộ hiển thị tương ứng. Xem đồ họa giữ nguyên Scene, Prefab và asset Level Override.

Mỗi màn có một asset trong `Assets/Resources/LevelOverrides`. Mỗi mục lưu một ID cố định trong màn, X đã chỉnh và thông tin vị trí gốc cùng giới hạn để phát hiện cấu hình cũ. Factory bỏ qua override khi tọa độ gốc hoặc giới hạn tại nguồn đã đổi. Apply dùng cùng cách đọc trong Preview và Play. Vị trí hộp được áp trước khi `DungeonRuneBox.Setup()` ghi điểm phục hồi.

## Quy trình chỉnh màn cho nhóm

- Mỗi thành viên Apply trong asset của màn mình phụ trách. Nếu hai người cùng sửa một màn, đối chiếu các ID thay đổi trong chính asset đó trước khi tích hợp.
- Dùng **Mở mã bố cục** hoặc **Mở mã nhánh phụ** cho đối tượng chỉ đọc. Đối chiếu mặt đỡ, đường đi của hộp và các cơ quan phụ thuộc khi chỉnh C#. Tạo lại Preview sau khi Unity biên dịch và kiểm tra những override đã có trên màn đó.
- Dùng **Tools → Box Pusher Dungeon → Validate Level Preview** để kiểm tra marker, các lớp nền, thứ tự vẽ và tính cách ly của scene tạm. Tiếp theo chạy **Run All-Chamber Spawn Audit** hoặc chơi đoạn bị ảnh hưởng bằng Play Mode để kiểm tra câu đố và vật lý.
- Khi bàn giao, gửi tên màn, đối tượng, tọa độ cũ và mới, file nguồn cùng ảnh Scene View nếu cần. Người tích hợp đối chiếu các thay đổi trong Git trước khi gộp theo quy trình của nhóm.

Các giới hạn thao tác là khoảng X được đặt cùng chỗ tạo đối tượng trong factory. Kiểm tra hình học dùng collider và mặt đỡ ở trạng thái ban đầu. Chơi thử vẫn cần thiết để đánh giá di chuyển và liên kết câu đố sau khi đổi bố cục.

## Trạng thái kiểm thử

### Visual Preview

- Unity **6000.6.2f1** Batch Mode với Direct3D11 đã render đủ 10 màn ở hai vị trí camera. Đã xác nhận mỗi màn có năm lớp nền đúng biome và thứ tự, Sprite Player, hộp, ấn, cổng và địa hình. Camera cùng thiết lập lọc của Game View không thấy Sprite Preview.
- Kiểm tra chuyển hai chế độ giữ mục đã chọn và tọa độ nháp. Đổi màn giữ đúng một Preview Scene đồ họa. Sau khi đóng cửa sổ, scene tạm được giải phóng và scene đang mở cùng 10 asset Level Override giữ nguyên.
- Trong Visual Preview, Apply cập nhật vị trí Sprite của Player. Revert hủy tọa độ nháp. Undo/Redo khôi phục vị trí Sprite tương ứng. Khi vào Play với Visual Preview đang bật, scene tạm được dọn và Play Mode nạp đúng một Player, một `DungeonRun` ở mỗi màn. Đã chạy Reset hộp, Retry, chuyển màn và kiểm tra đường chính, nhánh phụ Level01–02 cùng audit tải đủ 10 màn.
- Kiểm thử Batch Mode gọi thao tác vị trí bằng mã. Kéo mũi tên, cuộn và bố trí dock bằng chuột vẫn là bước nghiệm thu trên giao diện Unity.
- Lượt Play Mode có đồ họa ghi cảnh báo `JobTempAlloc` tại lúc Unity thoát. Chẩn đoán trỏ đến `TextGenerationInfo` của Unity. Bộ kiểm thử thoát với mã `0` và xác nhận Preview Scene đã được đóng khi vào Play.

### Chỉnh tọa độ

- Thử riêng Level01 trước khi mở rộng. Unity xác nhận tọa độ nháp chưa ghi, đối tượng chỉ đọc và tọa độ ngoài vùng bị từ chối, Apply cập nhật Preview, Revert bỏ nháp, Về mặc định xóa entry, Undo/Redo cho nháp và asset hoạt động. Đã kiểm tra thêm Undo và Redo bằng cách đọc lại YAML trên đĩa sau sự kiện của Unity.
- Unity **6000.6.2f1** Batch Mode đọc đủ 10 bố cục. Play Mode tải lần lượt cả 10 màn với điểm xuất hiện thử, xác nhận một Player và một `DungeonRun` mỗi lần, cùng vị trí rương và hộp phụ mới. Reset hộp Level01 dùng điểm đã ghi, tải lại Level01 giữ override, và chuyển màn dùng đúng cấu hình của màn đích.
- Đã mở cửa sổ Preview, đặt nháp Player ở X = 1,82 rồi vào Play khi X đã Apply là 1,25. Nhân vật xuất hiện ở X = 1,25.
- Hồi quy Play Mode đạt đường chính và nhánh phụ Level01–02 với dữ liệu thử, cùng audit tải đủ 10 màn. Asset bàn giao đã xóa dữ liệu thử để giữ bố cục ban đầu.
- Kiểm tra thao tác kéo mũi tên và bố cục dock bằng chuột vẫn là bước nghiệm thu trực quan. Unity Search ghi một ngoại lệ lập chỉ mục khi Editor chuyển sang Play, và bộ kiểm thử gameplay kết thúc với mã `0`.
