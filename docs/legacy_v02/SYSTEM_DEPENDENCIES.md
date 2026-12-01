# Phụ thuộc giữa các hệ thống

| Hệ thống | Phụ thuộc / tác động |
|---|---|
| Khởi tạo màn | Scene `DemoScene` → `SceneFactory` → `LevelCatalog`, actor và component. |
| Nhân vật / thùng | `Player` yêu cầu `Rigidbody2D`, `BoxCollider2D`; tìm `Box` qua collider. `Box` phụ thuộc Rigidbody và handler `Player`. |
| Công tắc / cửa | `SceneFactory` truyền `PressureSwitch[]` vào `Door`; cửa đọc `IsPressed`. `PressureSwitch` đọc mass `Box` và dùng collider overlap. |
| Thang | `SceneFactory` truyền công tắc vào `MovingPlatform`; platform cần Rigidbody2D kinematic + BoxCollider2D. |
| Thắng | `ExitZone` giữ tham chiếu `GameManager`/cửa; trigger cần player có collider/rigidbody. |
| Điều hướng | `GameManager` dùng tên scene `MainMenu`, `Level01`–`Level06`; phải có trong Build Settings. |
| Hình ảnh | `DemoArt` → `Resources/Art/*` và `SpriteUnlit.mat`; thiếu sprite sẽ fallback texture trắng. |
| Âm thanh | `DemoAudio` → `Resources/Audio/*`, AudioSource trên actor GameManager. |
| Physics | Các truy vấn dùng `Physics2D` không lọc layer riêng; TagManager hiện không có tag tùy chỉnh. |

Thay đổi tên scene, `LevelCatalog` index, collider bounds, mass thresholds, prefab actor hoặc resource path có thể ảnh hưởng nhiều màn. Scene factory là runtime source of truth; scene YAML hiện không giữ từng actor tĩnh.

