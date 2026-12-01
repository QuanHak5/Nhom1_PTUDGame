# Bàn giao v0.13.0 — Combat Fidelity / Phase 2, đợt 1

Nguồn: ZIP v0.12.3 Ascension người dùng chọn, không có v0.13.2. Đây là nhánh tiếp nối trực tiếp, tên v0.13.0 để tránh tuyên bố đã phục hồi v0.13.2. Trạng thái Development Preview. Không dùng ảnh poster làm texture. Không xóa cơ chế hoặc thay đổi namespace save. Giữ Unity 6000.6.2f1, DX11, 11 scenes, 10 ải, 67 Box, 5 boss. Bản ZIP gốc không thay đổi.

## Những gì đã tích hợp
- 576 sprite CFX: 6 vũ khí × 4 trạng thái × 3 mức đòn × 8 frame, phân biệt lửa/tinh thể/điện/trung tính; đòn kiếm, thương, liềm, rìu, trượng và cung có silhouette riêng. Tạo bằng raster procedural; không phải sprite do họa sĩ vẽ tay, chưa đạt cam kết giống concept tuyệt đối. Dùng sprite thật trong Resources/Art, không phải ảnh quảng cáo.
- 72 aura: 6 vũ khí × 3 nguyên tố × 4 frame. Biên năng lượng lấy từ silhouette vũ khí sẵn có, tắt ở trung tính và các pose tương tác. Chưa đổi vật liệu riêng từng lưỡi/cán.
- 48 projectile: Arrow/Orb/Wave × 4 × 4 frame; thêm 32 impact × 4 hệ. Dùng lại pool có cap 64 projectile/160 FX; FX cũ không bị xóa.
- Trượng trung tính không tự mang Lửa; phím 0 trung tính có thể đổi trong menu phím. Nạp Box không tự đổi nguyên tố combat. Snapshot giữ nguyên cho projectile đã bắn. Save cũ và cooldown riêng từng slot giữ nguyên.
- Thương: grip có rút/đẩy theo tiến trình, clip tầm trên trục bởi vật cản dùng chung với đòn thrust; VFX đặt theo chiều dài đã clip. Tất cả melee vẫn có kiểm tra LOS từng mục tiêu. Halo/chiều rộng và đồ họa tại mép tường cần playtest (chưa có clipping mask toàn hình).
- Tuyệt kỹ kiếm/thương: 3 sự kiện theo progress .30/.48/.66, không coroutine đánh lặp; reset strikePending khi đổi slot, shop, pause, chết hoặc bị thương. Thương chia tổng sát thương cũ giữa ba đòn thay vì nhân ba; cần cân bằng lại burn/chain. Buffer giữ mức charge đã nhả trong cửa sổ cũ. Không thiết kế lại toàn bộ combo.
- Giữ các art hero 206 frame cũ (127 pixel payload theo kiểm tra cũ), không tuyên bố vẽ lại hero/cape. Giữ toàn bộ map hiện tại; Phase 3 chưa triển khai, vì hồ sơ yêu cầu duyệt Phase 2 trước khi mở rộng.

## Backlog theo cổng nghiệm thu hồ sơ
| ID | Trạng thái |
|---|---|
| C01 P0 | Sửa neutral/element, lịch impact, buffer, asset manifest; static pass; Unity compile & hồi quy còn thiếu |
| C02 P1 | Chưa đạt: hero/cape và pose riêng chưa sản xuất lại, chỉ bổ sung grip thương và aura |
| C03 P0/P1 | Tích hợp thương và 3 hit; collision và animation chưa nghiệm thu |
| C04 P1 | 72 chuỗi 576 PNG đã nối runtime; chất lượng hình ảnh và 72 tổ hợp cần xem trong Unity |
| C05 P1 | 48 projectile, 72 aura, 32 impact; material và trail chuyên sâu chưa hoàn tất |
| C06 P0 | Kiểm tra static + menu test Editor được cung cấp; chưa chạy Unity, stress, FPS |
| Phase 3–6 | Chưa làm trong đợt này |

## QA trên PC
1. Mở bằng Unity 6000.6.2f1, kiểm Console, không xóa PlayerPrefs. Chạy Box Pusher > QA > Combat Fidelity - Assets and Pool. Menu kiểm 728 sprite qua Resources và cap/reuse FX pool; chưa được thực thi ở đây.
2. MainMenu > Play. Thử save mới và save cũ (sao lưu trước). Kiểm tra 0/1/2/3, trượng trung tính, nạp Box trước khi học phép, không tốn tiền bắt buộc. Kiểm tra thu thập cung miễn phí, nhấc/đặt Box, reset, qua ải.
3. Kiểm 6 vũ khí × 8 hướng × 4 trạng thái; đánh thường/tụ lực/tuyệt kỹ. Thử thương bên sát tường, mục tiêu gần/xa/phía sau, kiếm khí tại mép bệ, cung nock/trượng muzzle. So khớp hit với visual ở tốc độ chậm.
4. Đổi slot, bị thương, pause/shop ở mỗi mốc .30/.48/.66; không xuất hiện nhát muộn. Đổi hệ trong lúc projectile bay; giữ sát thương/hệ tại thời điểm đòn. Kiểm boss shield, receiver, burn, chain và knockback. Kiểm cả 10 ải trước khi nghiệm thu.
5. Quay clip thực tế cùng Console và Profiler. Đo stress projectile/FX, frame time, FPS; không suy ra FPS từ static pass. Nếu có lỗi, gửi Console stack trace, ải, vũ khí và bước tái hiện.

## Giới hạn
Không có Unity Editor/compiler trong môi trường tạo bản này. Các script Python chỉ kiểm file, hash, cấu trúc, source tokens và mô hình số học; không xác nhận compile, collision, playthrough, FPS hay bản .exe. Hình contact sheet là PNG game mới, không phải screenshot gameplay. Chưa đủ tiêu chuẩn để kết luận giai đoạn 2 hoàn thành.
