# Box Pusher Adventure v0.12 - Final pass notes

## Main changes applied in this pass

### 1) Elemental combat polish
- Added elemental infusion helpers for weapons in `Assets/Scripts/DungeonRun.V12.cs`.
- Melee hit tint and impact motif now follow the currently selected element.
- Bow shots can now be visibly wrapped with elemental aura.
- Staff shots now switch to elemental projectile presentation; flame staff fires fireball-like shots.
- Frost infusion now propagates freeze/stun-style hit flag through melee, spear thrust and axe slam.
- Added extra elemental swing/impact VFX for melee and projectile launches.

### 2) Weapon rig / holding polish
- Adjusted grip reach and muzzle reach per weapon in `Assets/Scripts/Player.cs`.
- Enabled secondary hand support for Bow, Staff and Spear.
- Improved off-hand spacing to better sell two-handed weapon holding.

### 3) Multi-layer dungeon improvements
- Enabled underground chambers in the early stages too.
- Increased tunnel width.
- Added extra ladder exits and a mid tunnel platform.
- Added a mid connector platform to upper routes to strengthen multi-tier navigation.

### 4) Runtime pixel-art regeneration
Regenerated runtime art from included tools:
- `tools/generate_v10_art.py`
- `tools/generate_v08_enemies.py`
- `tools/art_overhaul_v012.py`
- `tools/v012_art_motion.py`

This refreshes:
- hero-supporting art,
- enemy and boss sheets,
- environmental modular art,
- v12 effect sequences.

## Important note
This package was edited statically in source form and assets were regenerated locally, but full Unity playtest / visual QA still needs to be done inside Unity Editor.
