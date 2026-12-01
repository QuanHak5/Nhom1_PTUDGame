# ASSET_REGISTRY — cập nhật v0.8

Tài liệu hiện hành: `../README.md`, `../HUONG_DAN_VUOT_10_AI.md`, `QA_REPORT_V08.md`, `CONTROLS_V08.md`, `PUZZLE_DEPENDENCY_GRAPH.md`. Bản trước lưu ở `legacy_v07/ASSET_REGISTRY.md`.

Xem các tài liệu hiện hành và mã nguồn Assets/Scripts. Nguồn asset bổ sung: tools/generate_v08_art_audio.py và tools/generate_v08_enemies.py (tạo mới, không sử dụng ảnh watermark). Giữ kiến trúc runtime factory, Built-in và GUID cũ. Các thông tin phiên bản cũ không còn là tiêu chí nghiệm thu.


## v0.9 current update
See QA_REPORT_V09.md, STATIC_VALIDATION_V09.txt and root instructions. v0.9 overrides v0.8 design where changed: end-of-map arenas (5/7/8/9/10), directional charge, grip sprites, layered backgrounds, optional reward branches, ambient, key rebind and VFX pool. Runtime/Profiler/Mixer setup not yet verified.


## Cập nhật v0.10
Đọc QA_REPORT_V010.md, LEVEL_SOLUTION_V010.md, STATIC_VALIDATION_V010.txt và README.md ở thư mục gốc. Quy tắc v0.10 thay thế yêu cầu mua kỹ năng và mở rương trong tài liệu cũ. Không có dữ liệu runtime mới; không coi các mục tiêu là đã nghiệm thu. Nguồn V10 PNG/WAV nguyên bản procedural được tạo bằng tools/generate_v10_art.py và tools/generate_v10_ambient.py.
