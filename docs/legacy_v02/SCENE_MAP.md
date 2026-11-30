# Bản đồ scene

Tất cả bảy scene trong `Assets/Scenes/` được bật trong `ProjectSettings/EditorBuildSettings.asset`, theo thứ tự menu rồi sáu màn. Mỗi YAML scene hiện chứa root `Box Pusher Adventure` với `DemoScene`, `baked: 0`; actor gameplay được tạo lúc runtime.

| Scene | Index | Nội dung khi chạy | Chuyển tiếp |
|---|---:|---|---|
| `MainMenu` | -1 | Menu, camera, backdrop, GameManager | Start/slot → Level01–06 |
| `Level01` | 0 | Intake Gate | thắng → Level02 |
| `Level02` | 1 | Quarry Ledge | thắng → Level03 |
| `Level03` | 2 | Split Circuit | thắng → Level04 |
| `Level04` | 3 | Warehouse Return | thắng → Level05 |
| `Level05` | 4 | Load Rating | thắng → Level06 |
| `Level06` | 5 | Freight Lift | thắng → menu |

Scene name/index được sinh trong `LevelCatalog.SceneName`; không đổi tên scene độc lập với điều hướng và Build Settings.



## v0.2
Level07–10 added to Assets/Scenes and EditorBuildSettings, with runtime DemoScene level indices 6–9. MainMenu unchanged as entry.
