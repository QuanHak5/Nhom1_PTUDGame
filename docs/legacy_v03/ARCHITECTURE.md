# Kiến trúc v0.3
- DemoScene -> DungeonFactory -> DungeonRun + DungeonRoom[] + Player/Box.
- DungeonDesign: dữ liệu và luật tiến trình; DungeonFactory: geometry và composition.
- DungeonRuneBox: loại, charge, khối lượng, damping, khôi phục. DungeonSeal: kiểm tra overlap, loại, charge, thứ tự. DungeonRoom: tổng điều kiện, chest, gate.
- Player: input, ground/coyote, jump, dash, double-jump, hold/release. Box: lực điều khiển hộp. DungeonFerry: kinematic platform; Player cộng carry speed khi đứng trên bè.
- DungeonEnemy, DungeonProjectile, DungeonTrap: combat/hazard. DungeonRun: HP, attacks, spells, shop, checkpoint, progression & IMGUI. DemoAudio & DemoArt: Resources caches. FollowCamera + DungeonBackdrop: camera/backdrop.
- Tools: DungeonEditorTools, DungeonAuditRunner. Original SceneFactory, LevelCatalog, GameManager, PressureSwitch, Door, SmokeDriver are legacy; original source remains, but active scene entry does not call these old level/menu constructors (except reusable SceneFactory.CreateActor).
- All campaign object links created in runtime setup; no baked scene modifications. Keep Unity metadata stable. New C# classes have distinct .meta GUIDs.
