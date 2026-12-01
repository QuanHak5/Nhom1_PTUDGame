# Box Pusher Adventure v1.0 RC4 – Gameplay & Armor (candidate)
Unity 6000.6.2f1. Mở thư mục mới. Đọc docs/RC4_QA.md và HUONG_DAN_VUOT_10_AI.md. Chạy `python tools/check_rc4.py` (cần Pillow) và `KIEM_TRA_RC3.bat` để kiểm tra import Unity; sau đó Tools > Box Pusher Dungeon > Run All-Chamber Spawn Audit và chơi thật. Tài nguyên RC3 được thay tại chỗ, GUID giữ nguyên. Không chạy lại generator lịch sử. RC3/RC2 checks là baseline cũ; không coi checksum/chuỗi code cũ là nghiệm thu RC4. Giữ save namespace, tách record RC4. Chưa Unity compile/playtest/build.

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

# v0.14.0 RPG & Interface
Preserve v0.13.3 map and combat baseline, v012 save namespace. Read docs/PHASE5_RPG_QA.md. Run tools/check_phase5_rpg.py plus inherited gates. Unity runtime not verified; Phase 4 map overhaul and Phase 5 optional magic remain pending.

# v0.13.3 Campaign Foundations
Continue Phase 4 increment A; keep save namespace, 67 ordinary boxes and Level03. Read docs/PHASE4_CAMPAIGN_QA.md. Run tools/check_phase4_campaign.py and inherited checks. No Unity runtime verified.

# v0.13.2 Crystal Dungeon
Read docs/PHASE3_CRYSTAL_QA.md. Level03 uses DungeonFactory.Crystal.cs; preserve prior save namespace and nine other levels. Run check_phase3_crystal.py and inherited checks; do not claim Unity validation.

# v0.13.1 Phase 2 Combat
Preserve v0.13.0 base and save namespace. Read docs/PHASE2_ACCEPTANCE_QA.md. New asset generators tools/phase2_character_art.py and tools/phase2_spell_art.py. Run check_phase2_acceptance.py in addition to prior gates.

# v0.13.0 Combat Fidelity — derivative of v0.12.3
Read README.md and docs/COMBAT_FIDELITY_QA.md. Preserve GUIDs, URP, DX11, v012 saves and free puzzle supplies. New art generator: tools/combat_fidelity_art.py. Avoid rerunning legacy generators. Static gates: validate_project.py, check_v10_contract.py, check_v12_contract.py, check_ascension_contract.py, check_combat_fidelity.py. Unity Editor playtest required before acceptance.

# v0.15.0 Art, Sound & Challenge
Read docs/V015_ART_AUDIO_QA.md. Run tools/check_v015_upgrade.py, preserve save namespace and geometry. Development Preview; Unity compile/playtest required.
