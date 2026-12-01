# BOX PUSHER ADVENTURE v0.14.0 — Phase 5 RPG & Interface

**Development Preview — source tích hợp; chưa nghiệm thu Unity.**

Base chính xác: `BoxPusherAdventure_v0.13.3_CampaignFoundations_Unity.zip`. Phạm vi: chương 21–22 hồ sơ bàn giao. Không thay Level01–10, ID scene, hình học, Box, các nguồn công cụ miễn phí, 72 chuỗi VFX hay sprite nhân vật. Giai đoạn 4 trước đó còn thiếu đại tu ải 04–10; không coi đã hoàn thành.

## Những thay đổi thực tế

| Hạng mục | Hành vi mới | Nguồn chính |
|---|---|---|
| Kho / hai slot | G thả vũ khí khỏi slot, không xóa bit sở hữu. Vũ khí ở sàn không mua/rèn/trang bị từ kho; click nhặt khi còn chỗ. Qua ải, vật đã sở hữu còn trong kho, không nhân bản. Giá đồ miễn phí thu hồi bản rơi cùng loại. | InventoryV07, Arsenal, V08 |
| Mua / rèn | Modal xác nhận hiện ảnh, giá, vàng còn lại, hiệu ứng trước khi giao dịch. Cả 5 loại: mua vũ khí, rèn, tài năng, thông thạo, cấp nguyên tố. Kiểm lại tiền, rank, quyền sở hữu; nút hủy không trừ vàng. | Phase5, Arsenal, Phase2, CombatV06, DungeonRun |
| Rank | Giữ 5 bậc nội bộ 0–4 và tên cũ; Sử thi (3) có lợi thế riêng, Huyền thoại (4) giảm 0,45s hồi tuyệt kỹ. | Phase5, Arsenal, Ascension, V12 |
| HUD | 6 icon tuyệt kỹ riêng (tổ hợp sprite/VFX thật), mana và cooldown cùng hàm combat; slot dự phòng hiện thời gian hồi hoặc rank; hồ sơ I hiện 3 cấp nguyên tố và số món trong kho. | Phase5, V12, DungeonRun, InventoryV07 |
| Cài đặt | Menu và pause dùng cùng panel; âm lượng tổng, Music, SFX, Ambient, UI; giảm rung, flash, hạt phụ; windowed/fullscreen, 720p/1080p, remap/reset phím. | Phase5, V09, DungeonRun |
| Audio | Nguồn UI riêng, nhóm UI nếu có mixer; giữ 8 voice SFX, crossfade; WAV bước chân đá ngắn khi đi trên mặt đất. | DemoAudio, Player |
| Save | Giữ namespace BPA.Dungeon.v012.; backup 29 khóa int + 40 khóa float trước commit thắng ải hoặc reset có chủ đích. Khôi phục từ menu với xác nhận; giữ kiểu và tình trạng tồn tại của khóa. | Phase5, DungeonRun |
| Kiểm thử | 8 bộ kiểm tra kế thừa + 1 bộ mới; menu Unity QA riêng với prefix tạm, không ghi đè save thật. | tools/check_phase5_rpg.py, Editor/Phase5RpgCheck.cs |

## Lợi thế bậc cao

- Kiếm: kiếm khí thêm 0,6 unit ở rank 3–4 (không thay đòn thường nếu không sinh kiếm khí).
- Trượng: tuyệt kỹ giảm 6 MP ở rank 3–4 (36 xuống 30).
- Cung: tên tụ lực đi xa thêm 0,8 unit ở rank 3–4; rank 4 tên thường xuyên mục tiêu, vẫn kiểm tường.
- Thương: thêm 0,25 unit tầm đâm ở rank 3–4, vẫn clip theo tường.
- Liềm: hồi đòn thường ×0,85 ở rank 3–4.
- Rìu: tuyệt kỹ giảm 5 MP ở rank 3–4 (40 xuống 35).
- Tất cả: rank 4 giảm 0,45 giây thời gian hồi tuyệt kỹ, kể cả khi đã mua thông thạo Tập trung. Cooldown riêng mỗi vũ khí giữ nguyên khi swap; chi phí và HUD dùng chung hàm tính.

Đây là thông số cân bằng thử nghiệm. Không tăng giá công cụ bắt buộc; giữ 3 nhánh Lửa/Băng/Sét × 4 cấp và các phép miễn phí. 6 phép mở rộng, ấn/giáp/nhẫn/bùa mới và cơ chế hiếm mới chưa đưa vào vì yêu cầu QA combat trước. Bậc rank cũ được giữ thay vì đổi tên và phá dữ liệu.

## Quy tắc save

Save hiện hành được đọc nguyên trạng, không đổi namespace. Các giao dịch trong ải vẫn commit khi thắng (chế độ thử thách vẫn không lưu vàng/trang bị); restart/menu giữa ải vẫn quay lại tiến độ đã commit. Đồ đã sở hữu và đã commit không bị mất vì G. Backup một thế hệ, cục bộ PlayerPrefs, không phải cloud hoặc lịch sử nhiều bản; không bao gồm cài đặt, dấu hoàn thành thử thách ngày, và trạng thái vị trí của Box/vật phẩm giữa ải. Phục hồi ghi đè tiến độ hiện hành bằng ảnh chụp trước đó. Nên sao lưu tiến độ trên máy trước khi mở bản thử nghiệm.

## Quy trình nghiệm thu trên Windows

1. Giải nén vào thư mục mới, mở Unity 6000.6.2f1 bằng DX11; đợi import. Không xóa bản cũ. Kiểm Console có lỗi C# hay không.
2. Menu `Box Pusher > QA > Phase 5 - RPG and Save`. Kiểm tra 30 rank, 60 tổ hợp cooldown, 6 icon, WAV và roundtrip trên prefix tạm. Đây là test đã viết, chưa chạy ở môi trường hiện tại.
3. Mở MainMenu, vào một ải. P: mua/rèn, hủy modal, thiếu vàng, bậc tối đa, thao tác khi đồ rơi; kiểm tiền, rank, không mua trùng. Với 2 slot đầy, đổi Tab, G, nhặt; G khi chỉ còn một slot phải bị chặn. Qua ải và kiểm kho. Restart/challenge phải tuân thủ quy tắc commit.
4. Thử từng perk ở rank Sử thi/Huyền thoại; đo MP, cooldown, tầm đòn, tường và xuyên quái. Swap khi cooldown đang chạy; kiểm HUD khớp.
5. I: so chỉ số thực tế, 2 slot, 3 cấp nguyên tố. P: 12 cấp, cấp 1 miễn phí theo tiến trình. Mỗi ải phải qua được không mua gì.
6. Cài đặt menu và pause: kiểm 720p/1080p, fullscreen/window, âm lượng 5 nhóm, nút reset phím, giảm shake/flash/hạt. Kiểm vùng báo boss vẫn rõ. Mixer không được đóng gói vì chưa tạo được bằng Unity; nếu cần dùng `Tools > Box Pusher Dungeon > Create V09 Audio Mixer`. AudioSource fallback hoạt động theo thiết kế nhưng chưa nghe thử.
7. Save test: dùng save test riêng, thắng ải, kiểm rank/gold/unlock, đổi scene, thoát vào lại, backup/restore. Xác nhận không đổi record ngoài phạm vi.
8. Chạy QA Phase2, spawn audit và playthrough 10 ải; đo CPU/GPU, FPS, pool. Kiểm thử hình ảnh, âm thanh thực tế và cân bằng. Không đánh dấu PASS chỉ dựa trên test Python.

## Kết quả và giới hạn

- Tĩnh: 9 bộ kiểm tra đã chạy, xem `PHASE5_STATIC_TESTS.txt`. Test mô hình Python bao phủ 480 trạng thái sở hữu hai slot, 60 trường hợp rank/mastery, 69 khóa save. Đây không phải thực thi C#.
- Icon mới là sprite UI thật ghép từ asset hiện có, không phải gameplay screenshot. `PHASE5_SPECIAL_ICONS.png` là contact sheet.
- Chưa kiểm thử Unity Editor, compile, 720p/1080p, Play Mode, audio, save trên Windows, FPS, 10-map playthrough. UI IMGUI kế thừa, chưa đổi sang UGUI/UIToolkit; chưa có thanh chọn vũ khí bằng keyboard focus riêng trong shop. Marker tương tác chung cho các pickup giữ nguyên; rương/gương/lồng vẫn dùng cơ chế gần + ngắm cũ, chưa thống nhất thành một resolver toàn diện.
- Không thay bản đồ và không tuyên bố 100% hoàn thành GĐ5; cần nghiệm thu runtime. GĐ4 chưa hoàn thành, GĐ6 chưa bắt đầu.
