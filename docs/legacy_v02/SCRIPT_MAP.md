# Bản đồ script

| Tệp | Thành phần / trách nhiệm |
|---|---|
| `Assets/Scripts/DemoScene.cs` | `DemoScene`: khởi tạo scene từ `levelIndex`; `baked` quyết định dựng runtime. |
| `Assets/Scripts/SceneFactory.cs` | `SceneFactory`: dựng menu, level, actor, vật lý và hình ảnh; `CreateActor` cấu tạo prefab. |
| `Assets/Scripts/LevelCatalog.cs` | `LevelDefinition`, `LevelCatalog`: dữ liệu sáu màn, khối lượng, spawn/exit, chướng ngại. |
| `Assets/Scripts/GameManager.cs` | Điều hướng scene, retry/advance, thắng/thua, menu/HUD IMGUI. |
| `Assets/Scripts/Player.cs` | Input bàn phím, di chuyển/nhảy, ground check, nắm thùng. |
| `Assets/Scripts/Box.cs` | Khối lượng, kiểm tra có thể nắm, điều khiển thùng khi kéo. |
| `Assets/Scripts/PressureSwitch.cs` | Dò thùng hợp lệ, ngưỡng khối lượng, công tắc chốt. |
| `Assets/Scripts/Door.cs` | Tổng hợp công tắc, khóa collider và hoạt ảnh cửa. |
| `Assets/Scripts/MovingPlatform.cs` | Thang kinematic, hành trình, thời gian dừng. |
| `Assets/Scripts/ExitZone.cs` | Kích hoạt thắng khi player vào vùng thoát hợp lệ. |
| `Assets/Scripts/FollowCamera.cs` | Camera orthographic bám theo player và giới hạn chiều ngang. |
| `Assets/Scripts/DemoAudio.cs` | Nhạc nền/one-shot từ `Resources/Audio`. |
| `Assets/Scripts/DemoArt.cs` | Sprite/material từ `Resources/Art`, fallback texture trắng. |
| `Assets/Scripts/SmokeDriver.cs` | Kịch bản smoke test tự động trong Editor cho sáu màn. |
| `Assets/Editor/DemoBuilder.cs` | Menu generate scene/prefab và build Windows x64. |
| `Assets/Editor/DemoSmokeTest.cs` | Khởi chạy smoke test từ menu Editor; timeout 180s. |



## v0.2
EnergyShard: collectible trigger, forwards to GameManager. AmbientBackdrop: rear wall parallax. GameManager now owns progression/score and pause; Door timer and PressureSwitch energy acceptance; Player grab move tracking and sprite animation.
