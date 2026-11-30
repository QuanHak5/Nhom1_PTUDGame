# Main scripts v0.3
| Script | Role |
|---|---|
| DungeonDesign.cs | Chapter/rune/talent/enemy data |
| DungeonFactory.cs | Layout, room objects, camera, art |
| DungeonRun.cs | Gameplay state, combat, gold/shop, input, save, checkpoint/UI |
| DungeonRoom.cs | Chamber requirements, chest and gate |
| DungeonSeal.cs | Correct rune overlap, ordered latch |
| DungeonRuneBox.cs | Rune body attributes, charge, recovery |
| DungeonEnemy.cs | Patrol/chase/attack, HP/reward |
| DungeonProjectile.cs | Projectile motion, solid hit, hero damage |
| DungeonTrap.cs | Timed spikes |
| DungeonCrossing.cs / DungeonFerry.cs | Frost bridge / Storm ferry |
| DungeonBonusChest.cs | Optional treasure |
| DungeonFx.cs / DungeonTorch.cs / DungeonBackdrop.cs | Particles, torch frames, background |
| Player.cs / Box.cs | Original physics with extension hooks |
| DemoArt.cs / DemoAudio.cs / FollowCamera.cs | Reused services |
| DungeonEditorTools.cs / DungeonAuditRunner.cs | Editor validation and spawn audit |
