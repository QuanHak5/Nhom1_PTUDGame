# QA — Box Pusher Adventure v0.11 / Thức tỉnh nguyên tố
**Trạng thái: Alpha source tích hợp, chưa nghiệm thu runtime.**

## Cơ sở và môi trường
- ZIP v0.10 người dùng cung cấp: 1.689 entry, CRC kiểm tra thành công, giải nén bằng Python. Giữ thư mục Assets, Packages, ProjectSettings, 11 scene và các GUID gốc.
- Đối chiếu README, AGENTS, hướng dẫn 10 ải, QA v0.10, hotfix v0.9.1, master requirements và lịch sử/summary hiện có trong Project. Không có git repository trong ZIP nên dùng so sánh byte theo đường dẫn thay cho git diff. Không có quyền truy cập đảm bảo toàn bộ lịch sử chat ngoài nội dung hiện có.
- Python 3.13.5, Pillow, NumPy, SciPy chạy được. Không tìm thấy Unity Editor, dotnet, mcs, csc. Không có compile Unity hoặc playtest.

## Phạm vi thực hiện
| Hạng mục | Đã tích hợp | Giới hạn |
|---|---|---|
| Hero | ImageGen atlas, 59 frame tên riêng, transparent PNG, charge state mới, giữ vũ khí tách lớp | Một số pose được tái sử dụng, ảnh mang/đẩy chưa có rig tay độc lập, chưa kiểm tra pivot runtime |
| Vũ khí | 6 icon/held/grip cập nhật, liềm thay hình Saber và màu mới | Giữ enum Saber, sát thương, tầm và AI trước; chưa tinh chỉnh chính xác grip mọi hướng |
| Quái / boss | Sprite từ concept và frame dẫn xuất; 7 nhóm và 5 boss có art đổi; boss cuối tên mới | Không thêm AI độc lập cho goblin/ogre/sát thủ; một số boss dùng torso ghép, pose biến đổi và logic v0.10 |
| Box | 9 sprite procedural isometric, glyph riêng | Giữ Gỗ/Đá/Lửa/Băng/Sét/Gió/Ánh sáng/Bóng tối/Từ tính; không tự ý thay Gỗ/Từ tính bằng Nước/Huyền trong concept |
| Map | 20 layout cao, 15 hầm có bậc thoát, 16 ban công seal, rộng cell, vòm/cờ/màu biome | Giữ 20 phòng chính và logic cell; chưa dựng lại 10 scene hoàn toàn hoặc chứng minh giải được bằng playthrough |
| Giao diện | Reskin khung chung, menu hero, tên v0.11, icon mới | IMGUI hiện có, không chuyển sang uGUI/UI Toolkit |
| Audio/VFX | 3 WAV mới, 7 ảnh hiệu ứng chỉnh halo, art nền/viền/vòm, camera và parallax chỉnh | Không có đo âm lượng trong Unity hay AudioMixer nghiệm thu; không xây mới toàn bộ VFX theo từng frame |
| Tối ưu | Giữ cache Resources, pool VFX giới hạn 160, 8 audio voices, DX11 | Chưa đo CPU/GPU/GC/draw calls/FPS; tăng số prop và bệ có thể ảnh hưởng hiệu năng |

## Kiểm tra đã chạy
`tools/validate_project.py`, `tools/check_v10_contract.py`, `tools/check_v11_contract.py`: xem STATIC_VALIDATION_V011.txt. Đã đọc/giải mã toàn bộ PNG, WAV, kiểm tra metadata và GUID, scene/build, dấu C#, số hộp, kỹ năng, đồ thị ấn, 20 layout, 15 hầm, khoảng nhảy lý thuyết. Các kết quả PASS là kiểm tra tĩnh, không phải kết quả biên dịch hay gameplay.

## Nghiệm thu trên máy Windows (chưa chạy)
1. Giải nén vào thư mục mới, mở bằng MO_GAME_DX11.bat. Xác nhận Unity 6000.6.2f1, DX11, Console không lỗi đỏ. Nếu có lỗi, lưu Logs/V011_DX11.log.
2. Tools > Box Pusher Dungeon > Validate Campaign Assets; Run All-Chamber Spawn Audit. Xác nhận 11 scene, 20 phòng, 67+5 Box, số cage/mirror/receiver và cửa ải 1 mở khi không mở rương. Audit hiện hành không tự chơi 10 ải.
3. Chơi ải 1–10 theo hướng dẫn, không mở rương, không mua skill, không mua vũ khí. Giá cung/vũ khí nhiệm vụ miễn phí. Kiểm thử reset T, checkpoint, chìa đúng ID, các khóa kép và ấn sinh chìa.
4. Ải 3 P1 và ải 4–10: thử xuống hầm bằng S, nhảy lên bậc trái rồi trở lại mặt đường; thử khi chưa có nhảy đôi. Kiểm tra tuyến cao, bệ mới không chặn đạn hoặc khóa sai quái; thử không lấy các nhánh thưởng. Kiểm tra không thể vượt cửa 7.6m khi ấn chưa đủ.
5. Kiểm thử hiển thị cả hai hướng, vũ khí 360°, dash, attack, charge, cast, carry, defeat/victory, các boss. Kiểm tra pivot bàn tay và sprite không lệch khỏi collider.
6. UI 1280×720, 1920×1080; thao tác cửa hàng, menu, phím rebind, pause. Kiểm tra không đánh khi click HUD. Thử âm thanh, các hiệu ứng, FPS và Profiler trong ải 10 trên máy thực tế.
7. Chỉ build Windows sau khi Console và smoke test đạt. Không có file EXE trong ZIP này.

## Quyết định kỹ thuật
Giữ Unity/URP/Input Manager/GUID và scene hiện có. Tách prefix save v011 và đổi productName/version 0.11.0; save cũ không tự migrate. Ưu tiên bảo toàn tiến trình bắt buộc hơn là thay cấu trúc ải chưa kiểm thử. Không đổi 9 Rune enum theo tên concept mới. Các sprite được tái sử dụng pose hoặc tách từ art nguồn, không tuyên bố tất cả hoạt ảnh được vẽ tay độc lập.
