# Tài nguyên v0.3
- `Assets/Resources/Art/D*.png`: art pixel tự tạo cho bản v0.3, 10 background, terrain/edge, pillar, decor/hazard, 19 hero frames, 20 monster frames, five rune crates/seals/icons, chest, gate, portal, torch and orb. Reproducible with `tools/generate_dungeon_assets.py` (Pillow/Numpy).
- `Assets/Resources/Audio/DungeonMusic*.wav`: 5 original synthesized ambient loops. New SFX Sword, Hit, Hurt, Coin, Chest, Rune, Spell, Dash, Warn, Defeat. Old effects retained. No extraction from commercial games.
- Inspiration only: Soul Knight by ChillyRoom (combat, loot, skill progression, not source assets); user-supplied reference art for themes, not imported. No Shutterstock watermark files copied into project.
- Optional future asset sources, not included: https://kenney.nl/assets/tiny-dungeon (CC0; top-down, adapt carefully), https://opengameart.org/content/tiny-dungeon (CC0), https://play.google.com/store/apps/details?id=com.ChillyRoom.DungeonShooter (reference only).
- If importing any external art/audio, record creator, URL, license, redistribution permission and path. Never assume a freely downloadable file is free to redistribute.

## v0.4
Tự tạo khung DHeroRun0–7, DHeroAttack0–3, DHeroCast0–3, DHeroFall/Land/Dash; DSlash, DSpellFlame/Frost/Storm. Giữ GUID asset cũ; asset mới có metadata riêng. Font lấy từ hệ điều hành (Arial/Segoe UI/Tahoma), không đóng gói font.
