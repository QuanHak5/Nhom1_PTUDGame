# RC6 – Reference Edition

Current version: RC6, see docs/RC6_QA.md; run KIEM_TRA_RC6.bat. Previous text below is historical.

# Box Pusher Adventure v1.0 RC5 – Elemental Regalia (candidate)
Unity 6000.6.2f1. Giải nén thư mục mới, đọc docs/RC5_QA.md. Chạy KIEM_TRA_RC5.bat để import/validate. BUILD_WINDOWS_RC5.bat chỉ build sau kiểm tra trên máy có Unity và Windows Build Support. Giữ nguyên gameplay, save và kỷ lục RC4. Không chạy lại generator lịch sử. Chưa nghiệm thu Unity.

# Box Pusher Adventure – Elemental Chronicles v1.0 RC3 (source candidate)
RC3: Asset cleanup, visual and audio polish. Unity 6000.6.2f1. Read `docs/RC3_QA.md` and `docs/RC3_ART_BIBLE.md`. New current test: `python tools/check_rc3.py`; RC2 gameplay model test `python tools/check_rc2.py`. Historical scripts and manifests below are preserved, not current acceptance gates. Some deliberately fail on archived files / changed hashes. Use original RC2 zip for full rollback. Open in new directory; preserve the old save. Run `KIEM_TRA_RC3.bat` after closing any editor on this project or use Tools > Box Pusher > RC3 > Validate Active Assets. No Unity compilation/Play Mode/Windows build performed here. Layout and RC2 controls/walkthrough unchanged.

# Box Pusher Adventure – Elemental Chronicles v1.0 RC2
Bản sửa theo playtest RC1. Unity 6000.6.2f1. Đọc `docs/RC2_QA.md`, `docs/RC2_STATIC_QA.txt` và `HUONG_DAN_VUOT_10_AI.md`. Phím WASD giữ nguyên; Q cần đúng nguyên tố, tại trạm miễn phí chọn Z rồi Q. Dây leo W/S, cần gạt kích hoạt khi đứng cạnh trên mặt sàn. HUD hồi chiêu thu gọn trên cùng. Save giữ nguyên namespace, kỷ lục RC2 tách riêng. Chưa compile/Play Mode/build trên môi trường này. Phần dưới là lịch sử RC1 và cũ hơn.

# Box Pusher Adventure – Elemental Chronicles v1.0 RC1
Release Candidate source, **chưa nghiệm thu Unity**. Unity 6000.6.2f1. Đọc `docs/R1_QA.md`, `docs/R1_CONTROLS.md`, `docs/R1_STATIC_QA.txt`. Preset WASD gọn: C shop, V hồ sơ, X reset Box, Z trung tính; W leo, Space nhảy; chuột trái/phải/giữa chiến đấu và chuyển nguyên tố. Menu Trang phục & Di vật. Giữ namespace save và tên công ty/sản phẩm của v0.20; giữ layout 10 ải. Hướng dẫn hiện hành `HUONG_DAN_VUOT_10_AI.md`. Build Windows: chọn Windows x64 trong File > Build Profiles, Tools > Box Pusher > Build Windows x64. Chỉ thực hiện khi không có lỗi compile và đã playtest. Những nội dung phía dưới là lịch sử, không phải trạng thái của RC1.

# Box Pusher Adventure v0.20.0 – World & Gameplay Revolution

Development Preview, Unity 6000.6.2f1. Đọc `docs/V020_QA.md` và `docs/V020_STATIC_QA.txt`. Ải 1–3 giữ layout v0.16; ải 4–10 dùng 14 phòng authored mới. Cài đặt menu chọn 4 độ khó; các thử thách thời gian/chính xác dùng Tiêu chuẩn. Hướng dẫn mới: `HUONG_DAN_VUOT_10_AI.md`. Giữ save namespace, tách kỷ lục v0.20. Nội dung dưới đây là lịch sử các bản cũ, không dùng để suy ra trạng thái hiện tại.

# Box Pusher Adventure v0.16.0 — Visual & Combat Revolution

Development Preview. Mở bằng Unity 6000.6.2f1. Đọc `docs/V016_QA.md`, `docs/V016_STATIC_QA.txt` và manifest. Nâng cấp hình ảnh và chuyển động runtime; chưa nghiệm thu Unity. Giữ layout, tiến trình và save của v0.15.0.

# Box Pusher Adventure v0.14.0 — RPG & Interface (Development Preview)

Phase 5: ownership retained across G drops, five purchase confirmation types, rank perks, HUD special icons, five audio volumes, shared settings, one-generation save backup. Read `docs/PHASE5_RPG_QA.md` and `docs/PHASE5_STATIC_TESTS.txt`; Unity menu `Box Pusher > QA > Phase 5 - RPG and Save`. No Unity runtime verification. Phase 4 remains incomplete.

## Previous version v0.13.3 — Campaign Foundations

**Phase 4, increment A:** compact authored Level01 and Level02, a latched wooden bridge, lower moss tunnel, high key gallery, and five new guardian attack patterns with dedicated telegraphs. Read `docs/PHASE4_CAMPAIGN_QA.md`. Levels 04–10 keep their existing layouts; full campaign overhaul is pending. Level03 retains its Phase 3 authored slice.

**Phase 3:** Level03 has a new authored three-tier layout, five Box, two free local charge stations, keyed/mirror lock, frost bridge, storm lift and shortcut. Read `docs/PHASE3_CRYSTAL_QA.md` for known limitations and acceptance steps. Open `Assets/Scenes/Level03.unity` to test the slice directly. Unity runtime not verified. The remaining README describes inherited v0.13.1 features.

Continue from v0.13.0. New layered hero, cape, anchors, material variants, rank tree and spell effects. See `docs/PHASE2_ACCEPTANCE_QA.md`, `docs/PHASE2_STATIC_TESTS.txt`, `docs/PHASE2_CHARACTER_PREVIEW.png`, `docs/PHASE2_SPELL_PREVIEW.png`. Editor menu: `Box Pusher > QA > Phase 2 - Assets Anchors Geometry`. All previous static gates retained; Unity import/compile and gameplay have not been verified.


Derivative of the exact uploaded v0.12.3 Ascension source; not a reconstruction of the earlier missing historical v0.13.2. Open the project root in Unity 6000.6.2f1, Windows DX11 (`MO_GAME_DX11.bat`), scene `Assets/Scenes/MainMenu.unity`. Save namespace BPA.Dungeon.v012. retained. Existing 10 maps, 67 Boxes, scene IDs and puzzle supply paths preserved.

- `docs/COMBAT_FIDELITY_QA.md`: new work, limitations, acceptance checklist.
- `docs/COMBAT_FIDELITY_STATIC.txt`: executed static tests.
- `docs/COMBAT_FIDELITY_SPRITES.png`: contact sheet of actual newly integrated PNG files, not a gameplay screenshot.
- `docs/COMBAT_FIDELITY_ASSETS.csv`: 728 new PNG files, hashes and sizes.
- `docs/COMBAT_FIDELITY_CHANGED_FILES.txt`: delta versus uploaded ZIP.
- `tools/combat_fidelity_art.py`: reproducible source generator.
- Editor menu `Box Pusher > QA > Combat Fidelity - Assets and Pool`: run after import (not executed here).

New key 0 = neutral (rebindable). 1/2/3 select learned elements. Existing inputs remain unchanged. See historical guides for the existing campaign. No Unity installation in build environment; compile, runtime and Windows build are unverified. Back up local saves before testing.

## v0.15.0 – Art, Sound & Challenge
Bộ cảnh 10 biome, menu mới, 26 bản nhạc gốc và độ khó tăng dần. Xem `docs/V015_ART_AUDIO_QA.md`. Giữ 67 Box, 11 scene, save cũ. Unity runtime chưa nghiệm thu.
