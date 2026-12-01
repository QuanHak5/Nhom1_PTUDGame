# RC5 – Elemental Regalia
- Four new full head-to-toe designs, authored material ramps, layered decorative effects, source-frame preview.
- Replaced art in place; retired unused former head overlays; preserves RC4 gameplay and records.
- Windows batch audit/build commands. Candidate only, Unity runtime/build NOT RUN.

# CHANGELOG — cập nhật v0.8

Tài liệu hiện hành: `../README.md`, `../HUONG_DAN_VUOT_10_AI.md`, `QA_REPORT_V08.md`, `CONTROLS_V08.md`, `PUZZLE_DEPENDENCY_GRAPH.md`. Bản trước lưu ở `legacy_v07/CHANGELOG.md`.

Thay đổi: khóa theo ID và điểm rơi an toàn; chuột + bàn phím, receiver vũ khí, 63 hộp thường, 5 hộp boss riêng; AI vùng, 7 nhóm quái; 5 boss biến thể; tài nguyên đồ họa/WAV procedural; menu HUD và save v08.

# QA v0.8 — BẢN THỬ NGHIỆM

## Đã thực hiện
- Kiểm tra tĩnh: sprite/import metadata, clip WAV, GUID duy nhất, 11 scene và build settings, cân bằng dấu phân cách C# (không phải biên dịch).
- Kiểm tra cấu trúc source: khóa theo ID, nguồn chìa và phục hồi, thao tác chuột, receiver theo vũ khí, AI vùng, boss, save v08, hai ô, nạp hộp miễn mana.
- Bảng 3/4/5/5/6/6/7/8/9/10 hộp thường; tổng 63 + 5 hộp boss. Kiểm tra số học giá kỹ năng, bounds và độ cao nhảy lý thuyết. Không phải bằng chứng rằng các map giải được trong Unity.

## Cần nghiệm thu trong Unity
- Import và compile không lỗi, Scene MainMenu chạy, 1280×720 và 1920×1080.
- Thử ải 2, 8, 9, 10: hạ quái giữ chìa (kể cả bay), chìa gần rương, nhặt đúng từng ID, mở vàng; gương lam riêng; khóa kép; reset, hồi sinh phòng 2; không nhân bản chìa.
- A/D, Space, Shift, E/F, hướng chuột, bắn góc chéo, HUD không gây đòn đánh; đổi hai vũ khí, thả và nhặt.
- Từng loại vũ khí thường/tuyệt chiêu: MP, cooldown, ảnh cầm, hitbox, âm thanh, đạn không xuyên tường; bia không nhận sai vũ khí, giá miễn phí luôn khả dụng.
- Quái patrol, phát hiện, bay bắn, đòn cảnh báo, vàng/rương. Hộp boss I-II và I-II-I ở cuối.
- Chín loại hộp, nhấc/đặt, phản ứng, công tắc cao, gương, nền, vực, bè và cầu, khóa thứ tự, 63 ấn; chạy theo hướng dẫn từng ải, thử reset khi kẹt.
- Save/challenge, menu, âm lượng, camera shake; đo Profiler CPU/GPU/GC, FPS; build Windows khi toàn bộ đạt.

## Giới hạn còn lại
Không có Unity Editor/biên dịch C# trong môi trường tạo bản này, chưa chạy spawn audit thực tế, chưa xác minh va chạm/đường giải, chưa có EXE hay số liệu FPS. Tài nguyên đồ họa/âm thanh procedural tạo mới; preview là ảnh ghép tài nguyên, không phải screenshot runtime. AI/địa hình/boss vẫn dùng hệ thống factory và các biến thể hiện hành, chưa đạt mức game thương mại. Không có AudioMixer asset hoặc key rebinding tùy ý; cài đặt volume bằng AudioSource/PlayerPrefs, preset chuột và phím cũ. Không có hệ vật lý phản ứng tùy ý toàn thế giới, boss và cơ chế phản ứng được cấu hình theo từng ô. Chưa làm riêng tất cả hoạt ảnh nâng cao/cảnh chết/thắng, chưa nghiệm thu hiệu ứng accessibility. Không tuyên bố hoàn thành mọi hạng mục trong Master Development Order.


## v0.9 current update
See QA_REPORT_V09.md, STATIC_VALIDATION_V09.txt and root instructions. v0.9 overrides v0.8 design where changed: end-of-map arenas (5/7/8/9/10), directional charge, grip sprites, layered backgrounds, optional reward branches, ambient, key rebind and VFX pool. Runtime/Profiler/Mixer setup not yet verified.


# v0.9.1 — Hotfix CS0136

Lỗi người chơi báo: Assets/Scripts/DungeonElementBarrier.cs(23,265), CS0136.
Nguyên nhân: biến cục bộ `p` trong nhánh Wind/foreach xung đột với biến `p` trong phạm vi bao ngoài của FixedUpdate.
Sửa: đổi biến trong foreach thành `otherPosition` và cả ba tham chiếu. Giữ nguyên điều kiện và vật lý, không đổi GUID, asset, scene hay save v09.
Kiểm tra: đối chiếu source và ZIP; chưa biên dịch bằng Unity. Mở lại bằng Unity 6000.6.2f1, xác nhận Console không còn CS0136; kiểm thử hộp Gió nâng hộp nhẹ và các phản ứng nguyên tố. 10 cảnh báo CS0618 không thuộc hotfix này.

## v0.10 — Vương quốc thất lạc
- P0: cấu hình DX11 + launcher, bỏ rương và mua skill khỏi tiến trình, mở skill miễn phí, hồi sức checkpoint. Lưu prefix riêng.
- 67 hộp thường, phụ thuộc ấn trước mở hộp/nạp năng lượng/sinh chìa, bệ thưởng hai tầng, tinh thể tự nhặt, một số hộp ở kệ cao. Không còn vách ngăn từng cell bắt buộc; giữ gate chính và boss cuối.
- Gợi ý mờ ải 1–3, ải 4+ tự khám phá; HUD thanh tiến độ. 83 PNG mới (10 bộ nền, mid, tile, edge, column; hero texture/VFX/icons), 10 ambient loop, đòn boss theo nguyên tố, debounce đổi nhạc.
- Kiểm tra tĩnh và bổ sung hồi quy Unity audit; chưa chạy Unity. Xem QA_REPORT_V010.md.

## v0.11 – Thức tỉnh nguyên tố (Alpha)
- Hero ImageGen atlas, frame sprite tích hợp và charge pose; icon/held/grip, Box, chest và foe/boss art cập nhật.
- 20 layout tầng cao khai báo riêng, 15 hầm nông, 16 ban công seal, cell rộng hơn. Giữ 67 + 5 Box và các phụ thuộc v0.10.
- Nền, gạch, vòm, cờ, khung UI, VFX halo, ba SFX, camera/parallax; save v011 và launcher DX11.
- Static checks PASS. Unity runtime/compile/build/FPS chưa chạy. Xem QA_REPORT_V011.md.
