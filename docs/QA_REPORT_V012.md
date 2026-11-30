# QA v0.12 Alpha 1 — chưa nghiệm thu runtime

**Đã sửa source thật từ ZIP v0.11.** Không có Unity Editor, dotnet/csc/mcs; chỉ kiểm tra tĩnh. Không có EXE hay ảnh runtime.

| Hạng mục | Kết quả tích hợp | Chưa nghiệm thu / chưa hoàn thành |
|---|---|---|
| Pickup | Resolver, LOS, marker, click, không auto key/HP/MP; vàng giữ auto; 2 slot đầy yêu cầu thả trước | Unity test marker, click UI, reset, key cage |
| Cooldown | 6+3 ID, dữ liệu thật, radial HUD, Dash | Unity UI ở 720/1080, pause, đổi slot; chưa thêm âm báo ready |
| Rig | Reach per weapon, tay phụ cung, muzzle | Chưa là rig IK đầy đủ; không vẽ lại body/hilt, chưa test 8 hướng, chưa có string animation riêng |
| VFX | 144 frame procedural khác hình thái, pooled, 3 chế độ mỗi vũ khí | Chưa thay toàn bộ spell/impact/startup/âm thanh, không phải art ImageGen |
| Level | 20 ladder, 16 hầm, key lên tầng cao, relay bắt buộc ải 2–10 | Giữ cell v11, chưa dựng 10 hầm ngục thủ công như concept, không chứng minh đường giải runtime |
| Hero/enemy/boss/box/art/menu/audio | Giữ v11 và reskin tên/HUD | Chưa đại tu sprite sheet hero, quái, boss, 9 box, biome, menu/audio, không đạt toàn bộ art bible |
| Hiệu năng | Giữ pool, cache, DX11/URP | Không đo FPS, GC, CPU/GPU |

## Quyết định
Giữ campaign và thứ tự mở skill của v11, không thêm Box Băng/Sét bắt buộc sớm vào ải 3 để tránh khóa tiến trình. Save v012 riêng, không migrate. Art v12 là procedural tự tạo, không phải ảnh concept cắt ra. Giữ ải 1 nguyên puzzle để giảm rủi ro.

## Test bắt buộc trên Windows
Mở đúng Unity version, kiểm Console, Validate Campaign Assets, Run All-Chamber Spawn Audit. Test ải 2 công tắc kho, ải 3 hầm bắt buộc và chìa tầng cao, 10 ải không mua/không rương; test T/R, pause, thiếu MP, đổi slot, 8 hướng vũ khí, thang W/S, rơi vực, các boss. Nếu lỗi compile gửi log V012_DX11.log. Không gọi bản này release hoàn chỉnh.
