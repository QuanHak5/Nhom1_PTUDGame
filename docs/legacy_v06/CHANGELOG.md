# Nhật ký thay đổi

## 2026-11-24 — Onboarding dự án

- Thêm `AGENTS.md` và bộ tài liệu kiến trúc, gameplay, scene, script, phụ thuộc, quy tắc phát triển, roadmap, theo dõi công việc, quyết định kỹ thuật, kiểm thử và bàn giao.
- Chỉ khảo sát và tạo tài liệu; không sửa gameplay/source chức năng, scene, prefab, package hoặc ProjectSettings.
- Ghi nhận Git worktree ban đầu có ba thay đổi ProjectSettings cần được giữ nguyên.
- Chưa chạy Unity smoke test hoặc build.



## v0.2 — The Lost Core
- Original six room layouts retained; added levels 07–10 and build list entries.
- Added energy crate/socket, pits, timed gate, collectible shards, restart on falling/crate loss.
- Added timer, grab movement count, stars, score, best time, local unlocks, volume and pause.
- Replaced robot/selected art, added sprite-based animation, generated music/SFX.
- Original smoke test restricted to original six rooms; runtime checks pending.

## v0.3 — Elemental Dungeons
- Active campaign replaced by DungeonFactory (original scene GUIDs preserved). 10 dungeon themes, 20 chambers, elemental seals, tiered ability gates, ledges, pits, traps, ice bridge, storm ferry, checkpoints and optional high treasure.
- Player/Box expanded with dash, double jump, elemental physics, sprite poses. Five foes, combat, spells, shop, gold, HP, rewards, persistence, personal best, UI. Original new art and audio. Added editor asset validation and structural spawn audit.
- Legacy tools hidden from menu to prevent using wrong campaign. No Unity runtime verification, no EXE build in authoring environment.

## v0.4 — 2026-11-24
Việt hóa, J dùng chung, hồi máu/knockback/i-frame, rơi vực trừ 1 máu, combo 3, thời điểm hit/skill, animation 30 sprite nhân vật và 4 VFX, ấn neo hộp, 4 relay, vách thứ tự, map cell đa dạng, điểm/sao mới và save riêng. Kiểm tra tĩnh, chưa Unity runtime.

## v0.5 – Cổ ngữ chiến binh
- Sáu vũ khí, J/K riêng, đệm đánh thường, phép Q độc lập, 6 nâng cấp cao, 3 trang shop và save riêng.
- Quái rơi vàng, quái cuối rơi chìa, rương ẩn trước khi dọn phòng. Boss 3 pattern và tăng nhịp dưới nửa máu.
- Lồng sắt, gương phản xạ, khóa kép, C nâng/đặt hộp, ấn cao, thêm bệ và decor; bảo toàn core box.
- Sprite/hiệu ứng và SFX mới, tài liệu và audit mở rộng. Kiểm tra tĩnh đạt; chưa chạy Unity hoặc build.

## v0.6 – Chiến đấu nguyên tố
- Input double tap 0,30s cho lướt; nhảy đôi ↑, U giữ hộp, Y nâng/đặt, J tương tác/đánh, L phép, P shop. Giữ các phím legacy chỉ cho game legacy.
- Mana, hồi mana, nạp hộp miễn phí; K/L có chi phí, chống chiêu sai khi đổi vũ khí; rìu K trên mặt đất, giáo đâm hẹp. Hiệu ứng projectile theo loại, vòng vận chiêu, flash/nổ khi trúng, SFX impact.
- Shop icon/coin/giá/mana, HUD mana; update hướng dẫn, test plan, audit, save v06 riêng. Giữ 10 map v05; không tuyên bố sửa map hoặc playtest khi chưa chạy Unity.
