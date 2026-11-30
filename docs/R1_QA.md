# v1.0 RC1 — Elemental Chronicles: báo cáo kỹ thuật

## Phạm vi
Source nền v0.20, Unity 6000.6.2f1. RC1 là ứng viên để kiểm thử, không phải bản phát hành đã nghiệm thu. Giữ 10 map, 11 scene, 67 Box thường, 5 Box boss, 6 loại vũ khí, 3 hệ phép × 4 cấp, 6 nhóm quái, 5 boss và 4 độ khó. Không đổi layout hay cơ chế cổng. Chưa bổ sung 6 nguyên tố chiến đấu mở rộng hoặc 9 nhóm quái tùy chọn.

## Cập nhật
- Hình ảnh: 10 nền xa raster được vẽ bằng thuật toán và 10 lớp khí quyển, 4 chân dung, 1 biểu tượng menu. Hệ chuyển động của v0.16/v0.20 giữ nguyên. 3 trang phục mới dùng bảng màu/chất liệu từ bộ rig gốc, 1.770 sprite biến thể giữ alpha và kích thước; không phải pose vẽ tay mới. 1.795 PNG tổng cộng. Không sao chép art thương mại. Preview là tài nguyên thực tế, không phải ảnh Play Mode.
- Âm thanh: master lại 26 OGG gốc (không sáng tác 26 giai điệu mới); RMS đích -19 dBFS, kiểm soát đỉnh, giữ thời lượng. 10 loop môi trường stereo 12 giây được tổng hợp mới, 4 tiếng bước chân WAV (đá, băng, nước, mang nặng). Crossfade equal-power 1,25 giây, chờ 0,65s trước combat, 0,30s trước boss, 3,2s trước khi về explore; tám voice SFX ưu tiên cảnh báo, hạ nhạc tạm thời. Giữ âm lượng Master/Music/SFX/Ambient/UI. Mixer có sẵn thì định tuyến, nếu không dùng AudioSource; chưa kiểm thử nghe trong Unity.
- Điều khiển: WASD gọn, Space nhảy, W/S leo, C shop, V hồ sơ, X reset, Z trung tính, T/B đánh phụ, chuột giữa chuyển nguyên tố đã học. 22 thao tác có thể đổi và kiểm tra trùng phím; preset cổ điển giữ P/I/T/0/J/K nhưng W chỉ leo. Old custom binding không tự nhập. Xem R1_CONTROLS.md.
- RPG: 4 trang phục ngoại hình, 3 di vật tùy chọn mở miễn phí sau ải 3/5/7, chọn trước khi vào ải, không áp dụng thử thách. Không thay điều kiện bắt buộc của puzzle. Phản ứng Lửa/Băng/Sét giới hạn trên quái thường (không boss), sát thương cộng thêm 1, hồi 0,85s; cần cân bằng thực tế. Banner 10 chương và màn kết. Không thêm inventory giáp có chỉ số riêng/nhẫn/rèn nguyên liệu; không có 18 vũ khí hoặc New Game+.
- Save: giữ tên company/product và namespace v012 của v0.20; giữ file kỷ lục cũ; 160 nhóm kỷ lục mới = 10 ải × 4 độ khó × 4 lựa chọn di vật. Sao lưu schema mới bên cạnh cũ. Chưa test di trú PlayerPrefs trên Windows. Nên sao lưu trước khi mở.

## Kiểm tra
Xem R1_STATIC_QA.txt. Các assertion lịch sử được sửa có chủ đích ở 6 script để chấp nhận version, R1Far, bước chân R1, và RecordWin1. Đây là kiểm tra file, mã hash, dữ liệu, hook source, mô hình phụ thuộc Python; không phải compiler hoặc playthrough. Các câu NOT RUN lịch sử vẫn giữ nguyên, không được hiểu là tiến độ hiện tại. 13 bộ kiểm tra được chọn theo chuỗi kế thừa; không tuyên bố mọi script lịch sử đều được chạy.

## Nghiệm thu bắt buộc trước phát hành
1. Sao lưu PlayerPrefs và thư mục dự án. Giải nén riêng. Mở Unity 6000.6.2f1, xác nhận Console không lỗi đỏ.
2. Tools > Box Pusher Dungeon > Validate Campaign Assets và Run All-Chamber Spawn Audit. Chạy các menu QA Combat, Phase 2, Phase 5 có trong dự án.
3. MainMenu: thử bốn outfit, cả hai preset, đổi từng phím, trùng phím bị từ chối, thao tác bằng một tay, điều chỉnh âm lượng. Kiểm tra HUD 720p và 1080p.
4. Thử W/S tại thang, Space nhảy khỏi thang, E/F Box, X reset, nhặt/chọn/vứt vũ khí, C/V, chuột giữa, các phép chưa học bị khóa. Thử 72 nhóm đánh, projectile, đổi nguyên tố khi bay, đồng bộ VFX và hitbox.
5. Vượt cả 10 ải bằng đồ miễn phí, thử chết/reset/chơi lại, kiểm tra khóa/cầu/lift/boss. Chơi thử tất cả 4 độ khó; xác minh di vật không thay đổi challenge và kỷ lục tách riêng.
6. Nghe 26 track + 10 ambience, loop và chuyển trạng thái, tránh âm thanh cảnh báo bị che. Kiểm tra cài đặt giảm VFX, giảm flash và rung camera.
7. Dùng Unity Profiler tại 720p/1080p, ghi CPU/GPU/RAM/GC và FPS trên cấu hình xác định. Mục tiêu 60 FPS, không phải kết quả đã đo.
8. Sau khi đạt: File > Build Profiles > Windows x64, Tools > Box Pusher > Build Windows x64. Chạy Builds/Windows/BoxPusherAdventure.exe ngoài Editor. Không có Windows binary trong RC1 này.

## Giới hạn
Không có Unity Editor, C# compiler tương thích hoặc môi trường Windows ở đây. Không có bằng chứng gameplay, không nghiệm thu mỹ thuật ngang hình tham chiếu, không đảm bảo cân bằng hoặc hết softlock. Các cảnh nền/trang phục vẫn là raster lập trình; âm thanh là phối tổng hợp/master, không phải thu âm dàn nhạc. Phải đóng băng tính năng và sửa lỗi nghiệm thu trước khi bỏ nhãn RC1.
