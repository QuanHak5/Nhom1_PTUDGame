# Bộ nhớ dự án

- Game hiện tại là Box Pusher Adventure, giải đố platformer 2D; Unity 6000.6.2f1, URP 17.6.0.
- Sáu màn, menu, điều khiển bàn phím, kéo đẩy thùng, công tắc áp lực, cửa, thang, retry/advance và âm thanh được thể hiện trong source. Chưa xác nhận bằng Play Mode.
- Scene YAML chỉ chứa `DemoScene`; gameplay được dựng bởi `SceneFactory` từ `LevelCatalog`.
- Không suy ra có save, inventory, nhiệm vụ, combat, AI, prefab asset hoặc Animator; chưa thấy bằng chứng trong inventory hiện tại.
- Không thay đổi source gameplay, scene, package hay ProjectSettings trong lần onboarding này.
- Git ban đầu: nhánh `main` theo `origin/main`, HEAD `457fe15` (`Initial Unity project with 6 playable levels`). Thay đổi có sẵn cần bảo toàn: `ProjectSettings/ProjectAuditorSettings.asset`, `ProjectSettings/QualitySettings.asset`, file untracked `ProjectSettings/URPProjectSettings.asset`.
- Smoke test Editor có sẵn trong `Assets/Editor/DemoSmokeTest.cs` và `Assets/Scripts/SmokeDriver.cs`; chưa chạy, kết quả chưa biết.
- Ngày ghi nhận: 2026-11-24 (Asia/Saigon).



## Upgrade v0.2
Keep original Unity 6000.6.2f1, existing URP and GUIDs. LevelCatalog + SceneFactory remain source of truth; generated scenes must be rebuilt after edits. Energy crate mass 3.5, socket threshold marker 3.0 uses exact energy mass. Timed gate re-arms when plate is released and pressed. Save keys prefix BPA.LostCore. Count one move per grab with >0.12 unit horizontal movement; passive pushes are not counted. No runtime verification yet. See UPGRADE_TEST_PLAN.md.
