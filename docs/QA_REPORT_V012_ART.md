# QA v0.12 Art Overhaul — Alpha 2

Nguồn duy nhất: ZIP v12 Alpha 1, phát triển từ v11. Không ghi đè bất kỳ ZIP cũ. Bản này chưa được nghiệm thu runtime, không được gọi là Complete Edition.

| Hạng mục | Kết quả thực tế | Còn thiếu / chưa xác minh |
|---|---|---|
| Nhân vật | Giữ 59 frame v11, portrait cắt từ sprite thật | Chưa sản xuất đủ sheet mới, animation tay/áo choàng, push/pull/climb riêng |
| 6 vũ khí | 18 sprite ImageGen, hilt căn giữa canvas, chỉnh muzzle | Chưa rig hierarchy/IK đầy đủ, chưa bow string tách lớp, chưa đo 8 hướng |
| 9 Box | 9 sprite riêng vật liệu, giữ logic cũ | Chưa vẽ riêng frame charged/locked/active, tương tác nguyên tố mới chưa đầy đủ |
| Rương | Thay rương legend; giữ common/rare/open | Chưa làm animation 3 loại rương |
| Combat | Tăng glow 144 frame, 24 frame spell mới, pool; cooldown ready SFX | Chưa hit-stop/chỉnh toàn bộ impact, chưa playtest cân bằng, VFX mới cần kiểm tra vùng sát thương |
| 10 biome | 80 sprite môi trường mới/vẽ lại, runtime dùng V10BG/Mid/Tile/Edge/Column, V12Arch/Brace/Prop | Procedural art chưa đạt concept cao cấp; chưa có tileset ghép thủ công từng phòng |
| Level | 16 hầm rộng 4.7–6.0, lối leo bổ sung, giữ 20 tuyến khác nhau và ấn bắt buộc từ Alpha1 | Vẫn giữ cấu trúc 2 phòng/cell theo chiều ngang, chưa xây lại 10 layout độc lập, chưa đo vật lý |
| Quái/boss | Giữ roster và boss nhiều pha cũ | Chưa đại tu mỹ thuật/AI; không thay sprite bằng hình poster |
| Menu/HUD/shop | Portrait mới, nút viền, cooldown ready audio | Chưa thay hoàn toàn menu/UI, accessibility, audio mixer |
| QA | 3 script tĩnh pass, 837 PNG và 70 WAV mở được, 995 GUID duy nhất, 11 scene | Không có Unity Editor/C# compile, playtest, Profiler, EXE, không có ảnh runtime |

## Các quyết định và giới hạn
- Ảnh nguồn ImageGen cho 16 mục đồ được tách alpha; giữ GUID các file ghi đè. Hai ảnh concept tổng hợp xuất ra trong quá trình tạo hình không được dùng làm asset hay bằng chứng hoàn thành. Không dùng nội dung số liệu/nhãn Complete Edition trong các ảnh đó.
- Môi trường procedural, giữ bố cục/puzzle cũ để giảm softlock; không thay đổi mở skill miễn phí, không bắt mua/mở rương.
- Hầm mở rộng trong vùng combat; sàn vật lý và độ sâu cũ giữ nguyên. Thang thêm và camera cần playtest. Đồ thị cũ được giữ; đồ thị mới không chứng minh đường giải runtime.
- Giữ save v012 để người dùng có thể tiếp tục Alpha 1; cần sao lưu save trước khi thử.
- PNG mới chỉ kiểm tra decode/alpha/tên; không chứng minh chất lượng mỹ thuật runtime. Các frame vũ khí và phép cần kiểm tra glow/scale trên GPU thật.

## Nghiệm thu cần làm trên Windows
1. Unity Console: import, compile; chạy Validate Campaign Assets, Run All-Chamber Spawn Audit. Kiểm tra error đầu tiên và gửi log.
2. Ải 3: kiểm tra hầm rộng, S xuống, W/S leo, relay mở ấn, key tầng cao, T reset, không mua/rương. Kiểm thử tất cả ải.
3. Xoay 8 hướng với mỗi vũ khí, run/jump/charge/cast, kiểm tra grip, tip, projectile, cung/tay phụ. Kiểm tra pickup và cooldown khi đổi slot/pause.
4. Chụp gameplay 720p/1080p, đo FPS/Profiler; xem artifact PNG, brightness, hiệu ứng, boss và đường đi.
