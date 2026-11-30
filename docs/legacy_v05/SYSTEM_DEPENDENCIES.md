# Phụ thuộc v0.5
- DungeonFactory -> DungeonRoom, DungeonDesign, DungeonSeal, DungeonRuneBox, DungeonCage, DungeonMirror, DungeonEnemy, DungeonBonusChest, DungeonRelay.
- DungeonRun + DungeonRun.Arsenal -> Player, DungeonWeapons, DungeonHeroBolt, DungeonLoot, Run state, GUI, PlayerPrefs.
- DungeonRoom -> Enemy count, Loot, seals, gate, chest, required Talent; DungeonEnemy.Hit gọi OnKill đúng một lần.
- DungeonRuneBox -> physics, Player, learned Might, puzzle lock counter, sealed state; DungeonSeal -> CanMove, Charged, RelayPending, LockedByPuzzle, order/dwell. Không đặt trực tiếp Caged.
- DungeonMirror phản xạ riêng theo hình học bố trí; lồng/gương cùng hộp dùng hai khóa. Đổi bố trí phải kiểm tra vector tia và khoảng cách F.
