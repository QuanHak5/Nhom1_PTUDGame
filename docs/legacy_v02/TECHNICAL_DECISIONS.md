# Quyết định kỹ thuật đã quan sát

## Cấu hình màn dùng catalog C#

- **Hiện trạng:** `LevelCatalog` giữ toàn bộ cấu hình màn; `SceneFactory` dựng object runtime.
- **Bằng chứng:** `Assets/Scripts/LevelCatalog.cs`, `SceneFactory.cs`, `DemoScene.cs`.
- **Tác động:** ít dữ liệu scene tĩnh và các màn cùng cấu trúc; chỉnh sửa layout yêu cầu sửa code. Đây là ghi nhận hiện trạng, chưa phải đề xuất migration.

## Input Manager cũ và IMGUI

- **Hiện trạng:** `Input.GetKey*` trong Player/GameManager; UI dùng `OnGUI`.
- **Tác động:** input/UI gọn cho prototype hiện tại; khả năng mở rộng UI/input chưa được đánh giá. Không tự chuyển hệ thống.

## Tải asset qua Resources

- **Hiện trạng:** sprite, material, physics material, audio được tải qua `Resources.Load`.
- **Tác động:** đường dẫn tên asset là phụ thuộc runtime; không đổi/move nếu chưa sửa caller và kiểm tra build.

