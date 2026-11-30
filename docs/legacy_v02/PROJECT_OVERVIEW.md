# Tổng quan dự án

## Trạng thái được khảo sát

- Tên sản phẩm trong Player Settings/UI: **Box Pusher Adventure**; repository: `Nhom1_PTUDGame`.
- Unity **6000.6.2f1** (`ProjectSettings/ProjectVersion.txt`), C#, URP 2D 17.6.0.
- Dự án giải đố platformer 2D đơn người chơi, chủ đề mỏ và nhà máy vận tải.
- Build Settings liệt kê `MainMenu` rồi `Level01`–`Level06` (`ProjectSettings/EditorBuildSettings.asset`).
- Mục tiêu build Editor: Windows x64 có menu trong `Assets/Editor/DemoBuilder.cs`; cấu hình nền tảng hiện hành chưa được xác minh.
- Độ phân giải mặc định 1280×720. Project Settings chứa cấu hình Android/iOS mặc định, chưa chứng minh đó là nền tảng phát hành.
- Package trực tiếp: URP 17.6.0 và module Audio, IMGUI, Physics2D; xem `Packages/manifest.json` và `packages-lock.json`.

## Luồng runtime

Mỗi scene trong `Assets/Scenes/` chứa một `DemoScene` với `levelIndex` và `baked: 0`. `DemoScene.Awake()` gọi `SceneFactory` để tạo nội dung runtime. `LevelCatalog` định nghĩa sáu phòng. Menu và HUD được vẽ bằng IMGUI trong `GameManager.OnGUI`; không thấy Canvas/EventSystem trong source scene hiện tại.

Điều khiển: A/D hoặc ←/→ di chuyển, Space/W/↑ nhảy, giữ E nắm/thả thùng, R chơi lại, Esc về menu, Enter bắt đầu hoặc qua màn. Thua bằng rơi dưới y=-5 và tự chơi lại.

## Bằng chứng và giới hạn

Khảo sát source C#, YAML scene, package manifest/lock, một số ProjectSettings, tài nguyên và Git tại thời điểm onboarding. Không mở Unity Editor, không chạy Play Mode/smoke test, không build; vì vậy khả năng biên dịch, chất lượng hình/âm thanh thực tế và cân bằng từng màn chưa được xác nhận. Không có README hoặc tài liệu dự án trước đó trong repository.

