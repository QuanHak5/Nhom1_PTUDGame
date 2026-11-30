# Kiến trúc

## Runtime

`DemoScene` là điểm khởi tạo scene (execution order -100). Nó gọi `SceneFactory`, dùng `LevelCatalog` làm cấu hình dữ liệu thuần C#. Trong runtime thường, factory trực tiếp tạo GameObject/component và dựng hình qua `DemoArt`; callback prefab chỉ dùng khi `DemoBuilder` tạo asset trong Editor.

`GameManager` điều phối input cấp scene, tải scene theo tên, retry/advance, trạng thái hoàn thành và UI IMGUI. `Player` đọc Input Manager cũ và điều khiển `Rigidbody2D`; `Box` cung cấp nắm/đẩy-kéo. `PressureSwitch` dò thùng trong `FixedUpdate`; `Door` tổng hợp trạng thái công tắc và giữ cửa mở nếu vật thể động còn trong khung; `MovingPlatform` theo công tắc. `ExitZone` gọi hoàn thành khi player vào trigger và cửa đã mở. `FollowCamera` theo player trong `LateUpdate`. `DemoAudio` và `DemoArt` tải qua `Resources`.

## Luồng dữ liệu

`LevelCatalog.Levels[index]` → `DemoScene` → `SceneFactory.CreateLevel` → actor/component → tương tác vật lý 2D → `ExitZone` → `GameManager` → `SceneManager.LoadScene`.

## Ranh giới

Không thấy assembly definition; mã game dùng namespace `BoxPusher`, script Editor dùng `BoxPusher.Editor`. `SmokeDriver` bị bọc `UNITY_EDITOR`. Không thấy dependency injection, event bus, ScriptableObject gameplay hay save layer. Các cấu hình màn chơi nằm trong mảng tĩnh nên bổ sung level cần cập nhật catalog và build scene list theo quy ước.



## v0.2
Runtime factory retained. SceneFactory builds new pits, shard triggers, energy variants; GameManager saves PlayerPrefs scores and unlocks. Gate duration and references serialized for generated scenes.
