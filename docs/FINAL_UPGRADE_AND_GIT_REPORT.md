# Bàn giao Level 01–02 và Visual Preview

Box Pusher Adventure RC6 · Unity 6000.6.2f1 · nhánh `feature/ha-level-01-02`

## Nội dung bàn giao

- **Level01** có chỉ dẫn theo ngữ cảnh, phản hồi cho ấn, cầu và cửa, đường nhảy lên kho và câu đố phụ dùng hộp Gỗ với cần gạt. Rương kho có 22 vàng.
- **Level02** giữ đường chính với cầu đổ, Dash, chìa và lồng. Cần phụ dưới hầm mở đường đến rương 18 vàng. Hộp Gỗ và Dash giúp tới ban công có rương 30 vàng.
- **Level Preview** có Schematic Preview và Visual Preview cho đủ 10 màn. Visual Preview lấy Sprite, vật liệu, tỷ lệ, lớp vẽ và nền từ factory RC6. Scene View 2D dùng cùng công thức parallax với camera trong game.
- **Chỉnh vị trí** dùng trục X của điểm xuất hiện Player và một số hộp, rương phụ đã định danh. Apply ghi vào asset của màn, Revert bỏ nháp, Về mặc định xóa override đã lưu. Unity Undo/Redo phục hồi các thao tác này. Dữ liệu sử dụng trong Play luôn đến từ các thay đổi đã Apply.

## Tệp thay đổi

| Nhóm | Tệp |
| --- | --- |
| Nội dung Level01–02 | `Assets/Scripts/DungeonFactory.Campaign.cs`, `DungeonFactory.EarlyUpgrades.cs`, `DungeonFactory.Crystal.cs`, `DungeonEarlyFeedback.cs`, `DungeonEarlyGuidance.cs` |
| Cơ quan và audit | `Assets/Scripts/DungeonAuditRunner.cs`, `DungeonBonusChest.cs`, `DungeonRelay.cs`, `DungeonRun.cs`, `DungeonSeal.cs`, `DungeonSealReward.cs` |
| Điểm đặt và dữ liệu override | `Assets/Scripts/DungeonFactory.cs`, `DungeonFactory.PositionOverrides.cs`, `DungeonLevelOverrides.cs`, `Assets/Resources/LevelOverrides/Level01.asset` đến `Level10.asset` |
| Công cụ Editor | `Assets/Editor/DungeonLevelPreviewWindow.cs`, `DungeonLevelPreviewData.cs`, `DungeonLevelPreviewAudit.cs`, `DungeonLevelVisualPreview.cs`, `DungeonLevelPositionDrafts.cs`, `DungeonLevelPositionEditing.cs` |
| Hiển thị dùng chung | `Assets/Scripts/DungeonBackdrop.cs`, `DungeonGlow.cs`, `Player.cs` |
| Cảnh báo Unity | `Assets/Scripts/DemoArt.cs`, `Assets/Editor/DungeonMixerSetup.cs` |
| Tài liệu | [Hướng dẫn Preview](LEVEL_PREVIEW_EDITOR.md), [Level01–02](level_upgrades/HA_LEVEL01_02.md), báo cáo này |

Các script và asset mới có `.meta` đi kèm. Các Scene, Prefab và GUID đã có giữ nguyên. Dữ liệu thử vị trí nằm trên bản sao kiểm thử.

## Kết quả kiểm thử

| Ca | Kết quả |
| --- | --- |
| Biên dịch | Unity 6000.6.2f1 Batch Mode biên dịch C# thành công. Sau chỉnh sửa, log biên dịch không còn `UAC0009` và `UAC0005`. |
| Edit Mode | Kiểm tra sơ đồ và render Direct3D11 cho Level01–Level10, mỗi màn có năm lớp nền đúng biome. Bật/tắt chế độ giữ mục chọn và nháp. Đổi màn và đóng cửa sổ dọn Preview Scene. Chỉ xem giữ nguyên dữ liệu Level Override. |
| Chỉnh tọa độ | Apply, Revert, Về mặc định, Unity Undo/Redo và từ chối tọa độ ngoài vùng đã chạy. Sprite Player cập nhật sau Apply, Undo và Redo. Nháp bị loại khi vào Play. |
| Play Mode | Đã nạp Level01–Level10, mỗi màn có đúng một Player và một `DungeonRun`. Đã chạy Reset hộp, Retry và kiểm tra chuyển màn. |
| Đường chính và rương | Level01 và Level02 đạt Victory khi bỏ qua nhánh phụ. Rương Level01 nhận 22 vàng một lần. Rương hầm và ban công Level02 nhận lần lượt 18 và 30 vàng, mỗi rương một lần. |
| Hồi quy | All-Chamber Spawn Audit đi qua đủ 10 màn. Thử nghiệm không sửa dữ liệu lưu của dự án làm việc. |

`UAC0009` phát sinh từ define `DEVELOPMENT_BUILD` trong luồng ghi log asset. Luồng này dùng `Debug.isDebugBuild` và `Application.isEditor`. `UAC0005` phát sinh do duyệt assembly trong menu tạo Audio Mixer. Công cụ chuyển sang API assembly của Unity và bài kiểm thử xác nhận các phương thức tạo mixer, tạo nhóm và gắn nhóm đều được tìm thấy.

## Hạn chế và nghiệm thu còn lại

- Visual Preview hiển thị trạng thái khởi tạo. Animation, camera bám Player, hạt, UI và cơ quan chỉ xuất hiện sau tương tác cần xem trong Play Mode. Có thể bật viền sơ đồ để xem vị trí cơ quan đang ẩn.
- Kiểm thử tự động gọi hệ thống di chuyển và tương tác qua mã. Kéo handle bằng chuột, bố cục cửa sổ dock, nhập bằng bàn phím và một lượt chơi liền mạch vẫn cần nghiệm thu thủ công. Level03–10 đã qua kiểm tra tải và audit, chưa chơi liền mạch đến Victory.
- Log Editor cũ có `Deleting invalid font reference` trong `EditorTextSettings.InitializeDefaultTextSettings` khi Unity khôi phục cache tham chiếu TextCore. Lượt bàn giao không tái hiện thông báo này. Các font của dự án được giữ nguyên.
- Unity có thể ghi `JobTempAlloc` từ tác vụ `TextGenerationInfo` khi đóng Batch Mode có đồ họa. Scene đồ họa tạm đã được kiểm tra là được dọn trước Play. Lượt chẩn đoán hoàn thành với mã thoát `0`.

## Trạng thái Git

- Commit triển khai `c20ea9cedac567c4bbb88070ee44d39a4f5d3d1b` đã được push lên `origin/feature/ha-level-01-02`. GitHub trả đúng hash qua `git ls-remote` và nhánh local theo dõi đúng upstream. [Commit triển khai](https://github.com/QuanHak5/Nhom1_PTUDGame/commit/c20ea9cedac567c4bbb88070ee44d39a4f5d3d1b)
- Cập nhật này ghi lại kết quả bàn giao trên cùng nhánh. Nhánh `main` vẫn ở commit RC6 ban đầu tại thời điểm kiểm tra.
- Chưa lên lịch tắt Windows. Phiên kiểm thử không xác minh được trạng thái lưu của các ứng dụng desktop. Windows cũng ngầm bật `/f` khi dùng `shutdown /s /t 60`, có thể đóng ứng dụng đang có dữ liệu chưa lưu. [Tài liệu Microsoft](https://learn.microsoft.com/en-us/windows-server/administration/windows-commands/shutdown)
