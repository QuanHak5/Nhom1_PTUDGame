# QA v0.9 — source test build

## Verified in container
- PNG/WAV readability and metadata; GUID uniqueness, 11 scene paths/indices, delimiter balance; source-contract checks and count of 63 regular seals / 5 boss arenas. See STATIC_VALIDATION_V09.txt.
- No Unity Editor or compiler available: NOT COMPILED, NOT PLAYTESTED, NOT PROFILED. No FPS claim. No Windows build.

## Important changes / checks on Windows
1. Open Unity 6000.6.2f1, open MainMenu, Console no red. Tools > Box Pusher Dungeon > Validate Campaign Assets, Run All-Chamber Spawn Audit. This is only spawn audit, not playthrough.
2. Create V09 Audio Mixer from Tools; reflection uses Unity editor internal API and may fail. If it fails, create Assets/Resources/Audio/DungeonMixer.mixer with groups Music, SFX, Ambient, UI under Master manually. Runtime uses AudioSource fallback. Test volume and switching; mixer is not prebuilt.
3. Mouse aim all six weapons: 8 directions plus diagonal intermediate. Hand pivot must not detach. Tap vs hold 0.85 s: release causes heavy strike; UI clicks don't attack; hit tests with walls. Q element spells, right click mana. Test attacks after weapon switch, death, pause.
4. Test each one-way platform upward, downward S, moving box/placing. Test anchored box creates reward bridge; bonus chest optional. Ensure main puzzle remains passable and no mandatory treasure requires Dash before learning. Test each regular seal and receiver, correct crate, cages, keys and reset.
5. Boss in final section of second room 5,7,8,9,10. Rương and key carriers are normal enemies only. Open chest and all normal seals first, then arena. Defeat phases and exit. Verify boss never blocks required key. Repeat after checkpoint.
6. Remap 20 keyboard actions, duplicate rejected, defaults restored, reload persisted. Mouse buttons fixed, legacy aliases supported; some text labels still default bindings. 
7. Profiler Window > Analysis > Profiler. Record CPU Timeline, GPU (if supported), GC Alloc, Physics2D, Audio and rendering in 1, 5, 10, hold charge and boss. Save capture with PC specs, resolution and FPS. 160 VFX pool cap, 8 voice reuse; not all projectiles pooled. No measured data yet.

## Limitations
The art uses enhanced procedural pixel sprites, not hand-drawn or ImageGen art. Two main chambers remain linear with optional high reward branches; not a full open world or manually drawn separate room graph. Bosses retain common AI with differentiated pattern tuning; broad elemental simulation not universal. Mixer generation must be tested on target Editor. Keyboard rebinding implemented; mouse rebinding not implemented. No professional quality score until real playtest.


# v0.9.1 — Hotfix CS0136

Lỗi người chơi báo: Assets/Scripts/DungeonElementBarrier.cs(23,265), CS0136.
Nguyên nhân: biến cục bộ `p` trong nhánh Wind/foreach xung đột với biến `p` trong phạm vi bao ngoài của FixedUpdate.
Sửa: đổi biến trong foreach thành `otherPosition` và cả ba tham chiếu. Giữ nguyên điều kiện và vật lý, không đổi GUID, asset, scene hay save v09.
Kiểm tra: đối chiếu source và ZIP; chưa biên dịch bằng Unity. Mở lại bằng Unity 6000.6.2f1, xác nhận Console không còn CS0136; kiểm thử hộp Gió nâng hộp nhẹ và các phản ứng nguyên tố. 10 cảnh báo CS0618 không thuộc hotfix này.
