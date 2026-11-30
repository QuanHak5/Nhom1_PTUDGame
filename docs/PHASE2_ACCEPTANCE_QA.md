# BOX PUSHER ADVENTURE — v0.13.1 Phase 2 Combat
**Trạng thái: Development Preview – tích hợp source, chưa nghiệm thu Unity.**
Base trực tiếp: v0.13.0 Combat Fidelity (được phát triển từ ZIP v0.12.3 do người dùng chọn). Không tự nhận khôi phục nhánh v0.13.2 còn thiếu. Không sang giai đoạn 3.

## Phần triển khai mới
- 619 PNG mới: 285 pose thân và 285 pose áo choàng độc lập, 3 phần rig tay riêng, 18 biến thể vật liệu vũ khí, 24 frame phép nguyên tố và 4 frame đường điện lan. 225/285 cặp pose thân/cape có payload khác nhau; phần đầu và điểm kết thúc được tái sử dụng có chủ đích. Dùng atlas hero alpha v0.11 có sẵn trong docs làm nguồn cho phần đầu, phần thân/giáp/cape/joint được dựng bằng raster procedural; không cắt cả poster thành texture, không tuyên bố vẽ tay độc lập từng frame.
- 19 nhóm animation di chuyển/tương tác, gồm Apex riêng; 6 vũ khí × 3 mức đòn × 8 frame pose. Cặp vai trước/vài hỗ trợ nằm trong metadata theo từng frame, dùng chung với rig và điểm phát projectile. Hai tay có khuỷu; 6 vũ khí có material trên phần lưỡi/tinh thể/cánh cung, giữ chuôi và alpha gốc. Áo choàng ở renderer riêng phía sau.
- Frame active 4 tại .50 hoặc .30/.48/.66 (kiếm/thương special). Giữ cooldown, buffer và snapshot; aim chế độ bàn phím cũ được khóa khi bắt đầu đánh, không thay tại impact. Có neutral charged sword wave, liềm special kéo quái thường nhẹ, rìu special hướng xuống đất tạo vùng địa chấn ngang theo tầm clip hai phía. Chặn knockback ở tường, biên patrol và mép vực bằng hệ thống kiểm địa hình cũ. Không áp knockback lên boss. Mana/impact nâng cao chỉ khi HP thực giảm. Vẫn phải cân bằng và đối chiếu visual/hitbox.
- Cây Lửa/Băng/Sét: 3 nhánh × 4 cấp; cấp 1 tự mở từ ải 4/5/6, cấp 2–4 mua bằng vàng tùy chọn. Save mới nằm trong namespace v012 cũ; không đổi dữ liệu hiện hữu. Lửa: burn lâu hơn, splash tối đa ba mục tiêu, cooldown riêng và vùng hỏa khi special cấp 4. Băng: slow lâu hơn, ba dấu gây freeze ngắn trên quái thường với recovery, vùng băng cấp 4. Sét: tăng tầm lan, tối đa hai hop, special cấp 4 thêm sát thương kết thúc khi đủ hop. Kiểm LOS, boss shield, snapshot rank/mode/projectile. Vùng phép tối đa 8, tránh vùng cùng hệ gần nhau; không thêm khóa puzzle. Tương tác Rune Box không cần mua cấp cao. Đóng băng nước và phản ứng môi trường đầy đủ chưa triển khai.
- Bộ phép mới có 8 frame/element, vệt lửa, tinh thể, điện phân nhánh. Giảm chồng các lớp hiệu ứng phép cũ. Giữ 728 sprite VFX v0.13.0 đã tích hợp (576 attack, 72 aura, 48 projectile, 32 impact). Tùy chọn giảm flash trong I (hồ sơ nhân vật), giữ tùy chọn rung camera. Alpha pool tôn trọng alpha lúc spawn.

## Cổng nghiệm thu theo hồ sơ 25 trang
| ID | Tình trạng thực tế |
|---|---|
| C01 | Tích hợp fixes, static regression PASS; compile, kiểm save thật và cancellation vẫn cần chạy. |
| C02 | 285 cặp pose + rig + cape + anchors, 225 payload cặp khác nhau; chất lượng tạo hình và animation chưa đạt chứng nhận ngang concept. |
| C03 | Thương clip theo trục và timeline 3 hit từ v0.13.0; mới đồng bộ frame 4 và muzzle, còn cần kiểm collision/hitbox 8 hướng. |
| C04 | 72 chuỗi attack VFX v0.13.0 được giữ, thêm spell mới; chưa sản xuất lại toàn bộ theo concept v0.13.2, chưa đạt cổng review hình ảnh Unity. |
| C05 | VFX projectile/aura cũ + 18 material mới, mode/rank snapshot, chain mới. Trail chuyên sâu và clipping viền toàn hình chưa nghiệm thu. |
| C06 | Sáu script static PASS; menu QA cũ và mới có trong source. Chưa chạy Unity Editor, stress runtime, benchmark hoặc build. |

## Kiểm thử trên máy có Unity 6000.6.2f1
1. Sao lưu save hiện có. Giải nén thư mục mới, mở bằng Unity Hub. Kiểm Console trước khi Play. Chạy `Box Pusher > QA > Combat Fidelity - Assets and Pool`, sau đó `Box Pusher > QA > Phase 2 - Assets Anchors Geometry`. Menu mới kiểm import 619 sprite, 285 anchor, active timing và một test wall clip độc lập ở Editor. Hai menu chưa được chạy trong môi trường này.
2. MainMenu → vào ải; test chuyển động, dash, leo, Box, nhấc/đặt, chết/hồi sinh, victory. 6 vũ khí × 8 hướng × 4 trạng thái; đánh thường/tụ lực/tuyệt kỹ = 72 nhóm đòn; so sánh active frame với HP giảm. Thử 3 hit kiếm/thương, swap/hurt/pause/shop trước mỗi mốc. Đạn đổi slot/hệ không thay snapshot. Thử các nút tương tác và cả 10 ải không mua nâng cấp.
3. Ở ải 4–6, P → CÂY NGUYÊN TỐ. Test cấp 1 mở miễn phí, cấp 2–4 mua đúng thứ tự, không đủ vàng không mua, lưu qua ải và mở lại. Test burn/slow/freeze/chain, tường, boss shield và không stack vô hạn. I → GIẢM FLASH, test thời gian hit-stop và resume.
4. Đo FPS/GC bằng Profiler và stress cap VFX 160, projectile 64; kiểm 10 ải với save mới/cũ. Chụp/quay gameplay để nghiệm thu nghệ thuật và cân bằng. Không xóa PlayerPrefs của save thật trong lúc test.

## Giới hạn và quyết định thiết kế
Không có Unity Editor/C# compiler trong môi trường này. Không có EXE, log compile hoặc ảnh gameplay. 619 PNG được sinh theo kỹ thuật raster/rig, không phải 619 frame vẽ tay khác biệt. Preview là contact sheet, không phải runtime. Giá, số tick và tầm zone là giá trị thử nghiệm do người phát triển chọn; chưa balance thực tế. Giai đoạn 2 chỉ được gọi hoàn thành sau cổng QA theo hồ sơ. Tất cả bản đồ và cơ chế puzzle giữ nguyên, giai đoạn 3 chưa triển khai.
