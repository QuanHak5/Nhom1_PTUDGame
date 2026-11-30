# Script map v0.4
- DungeonDesign.cs: catalog, Required, RuneName, TargetTime/TargetMoves, Enemies.
- DungeonFactory.cs: Build, BuildRoom; 4 loại bố cục ô câu đố, relay, vách theo ấn.
- DungeonRun.cs: InteractOrAttack, Sword/SwordImpact, Cast/SpellImpact, RecoverFall, Damage, HUD, Buy, Win, lưu.
- Player.cs: SetInput, FixedUpdate, LateUpdate, Knockback, Teleport, FaceForAction.
- DungeonRuneBox.cs: Charge, Anchor, Restore; DungeonSeal.cs: RequireRelay, FixedUpdate.
- DungeonRelay.cs: công tắc cao bật khi nhân vật đứng trên bậc; DungeonPuzzleGate.cs: vách mở khi ấn trước Lit.
- DungeonRoom.cs: TryChest, OnSeal, OnKill, Update mở cửa; DungeonBonusChest.cs: rương phụ.
- DungeonEnemy/Projectile/Fx: AI, đường đạn, hiệu ứng; DungeonEditorTools/DungeonAuditRunner: kiểm tra tài nguyên và spawn.
