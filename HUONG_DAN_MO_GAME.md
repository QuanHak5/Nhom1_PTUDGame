# RC6 – Reference Edition

Mở Unity 6000.6.2f1; chạy KIEM_TRA_RC6.bat và xem docs/RC6_QA.md. Nội dung bên dưới là hướng dẫn kế thừa.

# Box Pusher Adventure v1.0 RC5 – Elemental Regalia (candidate)
Unity 6000.6.2f1. Giải nén thư mục mới, đọc docs/RC5_QA.md. Chạy KIEM_TRA_RC5.bat để import/validate. BUILD_WINDOWS_RC5.bat chỉ build sau kiểm tra trên máy có Unity và Windows Build Support. Giữ nguyên gameplay, save và kỷ lục RC4. Không chạy lại generator lịch sử. Chưa nghiệm thu Unity.

# Box Pusher Adventure – Elemental Chronicles v1.0 RC3 (source candidate)
RC3: Asset cleanup, visual and audio polish. Unity 6000.6.2f1. Read `docs/RC3_QA.md` and `docs/RC3_ART_BIBLE.md`. New current test: `python tools/check_rc3.py`; RC2 gameplay model test `python tools/check_rc2.py`. Historical scripts and manifests below are preserved, not current acceptance gates. Some deliberately fail on archived files / changed hashes. Use original RC2 zip for full rollback. Open in new directory; preserve the old save. Run `KIEM_TRA_RC3.bat` after closing any editor on this project or use Tools > Box Pusher > RC3 > Validate Active Assets. No Unity compilation/Play Mode/Windows build performed here. Layout and RC2 controls/walkthrough unchanged.

# Box Pusher Adventure – Elemental Chronicles v1.0 RC2
Bản sửa theo playtest RC1. Unity 6000.6.2f1. Đọc `docs/RC2_QA.md`, `docs/RC2_STATIC_QA.txt` và `HUONG_DAN_VUOT_10_AI.md`. Phím WASD giữ nguyên; Q cần đúng nguyên tố, tại trạm miễn phí chọn Z rồi Q. Dây leo W/S, cần gạt kích hoạt khi đứng cạnh trên mặt sàn. HUD hồi chiêu thu gọn trên cùng. Save giữ nguyên namespace, kỷ lục RC2 tách riêng. Chưa compile/Play Mode/build trên môi trường này. Phần dưới là lịch sử RC1 và cũ hơn.

# Box Pusher Adventure – Elemental Chronicles v1.0 RC1
Release Candidate source, **chưa nghiệm thu Unity**. Unity 6000.6.2f1. Đọc `docs/R1_QA.md`, `docs/R1_CONTROLS.md`, `docs/R1_STATIC_QA.txt`. Preset WASD gọn: C shop, V hồ sơ, X reset Box, Z trung tính; W leo, Space nhảy; chuột trái/phải/giữa chiến đấu và chuyển nguyên tố. Menu Trang phục & Di vật. Giữ namespace save và tên công ty/sản phẩm của v0.20; giữ layout 10 ải. Hướng dẫn hiện hành `HUONG_DAN_VUOT_10_AI.md`. Build Windows: chọn Windows x64 trong File > Build Profiles, Tools > Box Pusher > Build Windows x64. Chỉ thực hiện khi không có lỗi compile và đã playtest. Những nội dung phía dưới là lịch sử, không phải trạng thái của RC1.

# Box Pusher Adventure v0.20.0 – World & Gameplay Revolution

Development Preview, Unity 6000.6.2f1. Đọc `docs/V020_QA.md` và `docs/V020_STATIC_QA.txt`. Ải 1–3 giữ layout v0.16; ải 4–10 dùng 14 phòng authored mới. Cài đặt menu chọn 4 độ khó; các thử thách thời gian/chính xác dùng Tiêu chuẩn. Hướng dẫn mới: `HUONG_DAN_VUOT_10_AI.md`. Giữ save namespace, tách kỷ lục v0.20. Nội dung dưới đây là lịch sử các bản cũ, không dùng để suy ra trạng thái hiện tại.

# Box Pusher Adventure v0.16.0 — Visual & Combat Revolution

Development Preview. Mở bằng Unity 6000.6.2f1. Đọc `docs/V016_QA.md`, `docs/V016_STATIC_QA.txt` và manifest. Nâng cấp hình ảnh và chuyển động runtime; chưa nghiệm thu Unity. Giữ layout, tiến trình và save của v0.15.0.

# Mở Box Pusher v0.14.0
- Xem docs/PHASE5_RPG_QA.md; chạy Box Pusher > QA > Phase 5 - RPG and Save sau khi import. P: mua/rèn có xác nhận. I: hồ sơ. Esc > Cài đặt. G: đồ đã sở hữu về kho khi thắng ải. Save vẫn commit khi qua ải; không lưu mua sắm giữa ải khi restart.

# Mở Box Pusher v0.12
1. Giải nén ZIP ra thư mục mới (ví dụ D:\BoxPusher_v012). Đảm bảo Assets, Packages, ProjectSettings và MO_GAME_DX11.bat nằm cùng cấp.
2. Đóng Unity Editor của các bản cũ. Nhấp đúp MO_GAME_DX11.bat. File ưu tiên đường dẫn Unity đã ghi nhận trên máy người dùng; nếu Unity cài nơi khác, sửa biến UNITY trong BAT. Không cần chạy quyền admin. Có thể dùng Hub Add project from disk nhưng kiểm tra thanh tiêu đề DX11.
3. Mở Assets/Scenes/MainMenu.unity, nhấn Play. Unity 6000.6.2f1.
4. Nếu crash: gửi phần cuối Logs/V012_DX11.log, ghi rõ xảy ra khi mở Editor, vào Play hay chơi ải nào. Không chia sẻ token đăng nhập nếu có. Không xóa Assets/ProjectSettings.
5. Tools > Box Pusher Dungeon > Validate Campaign Assets; Run All-Chamber Spawn Audit. Audit kiểm tra cấu trúc tất cả ải và hồi quy mở cửa ải đầu mà không mở rương; không thay thế playtest.

## Phím mặc định
A/D di chuyển; Space/W nhảy; Space lần 2 nhảy đôi khi mở miễn phí; Shift lướt; W/S leo thang khi đứng cạnh thang; S xuống bệ một chiều; chuột ngắm; chuột trái tương tác hoặc đánh (giữ 0.85s để tụ lực, thả để đánh); chuột phải tuyệt chiêu; Q nạp hộp hoặc phép; E giữ đẩy/kéo; F nhấc/đặt; Tab/cuộn chuột đổi vũ khí; G thả; P cửa hàng; I hồ sơ; 1/2/3 chọn Lửa/Băng/Sét; T reset hộp chưa neo; R chơi lại; Esc tạm dừng.
Tùy chỉnh 20 thao tác bàn phím trong Cài đặt. Chuột giữ mặc định. Các gợi ý trong thế giới dùng bộ phím mặc định.

## Tiến trình không cần mua
Ải 2 Lướt, 3 Sức mạnh, 4 Lửa, 5 Băng, 6 Sét, 7 Nhảy đôi: tự mở khi vào ải. Không cần mua, không cần rương. Giá vũ khí nhiệm vụ miễn phí. Cửa hàng chỉ phục vụ nâng cấp tùy chọn. Rương hồi máu/mana và vàng. Checkpoint phòng 2 hồi 2 HP và 30 MP một lần.
## Đồ họa và âm thanh
DX11 được cấu hình nhằm tránh crash DX12 đã ghi nhận, chưa chứng minh hết crash. Giữ URP của source hiện tại. Có thể dùng Audio Mixer qua công cụ Editor v09 nếu chạy thành công; AudioSource fallback vẫn hoạt động. Không cần tạo mixer để test.

## Nội dung mới v0.12
- Chìa từ quái ở kho tầng cao; đến gần thấy tam giác, click trái mới nhặt. Tinh thể và vũ khí cũng vậy; vàng thường tự hút. HUD dưới trái hiển thị hồi chiêu theo từng loại. Tầng cao: nhảy qua các bệ, nhấn S để xuống bệ một chiều. Hầm nông: tới cửa hầm trên nền một chiều, nhấn S; dùng bậc thấp bên trái để trèo lên. Rương tùy chọn, nhưng công tắc ở hầm dưới phòng 1 từ ải 3 là bắt buộc. Không đi vòng qua vực bắt buộc.
- Ấn đầu của mỗi phòng từ ải 3 có thể tạo thêm ban công hai bậc và tinh thể hồi phục. Rương thường/hiếm/huyền thoại chỉ là phần thưởng.
- Save v012 tách riêng; có thể phải bắt đầu lại từ ải 1. Giữ bản v011 riêng nếu cần tiếp tục tiến độ cũ.
- Khi Unity nhập tài nguyên, nếu Console có lỗi đỏ, không sửa hàng loạt; sao chép nguyên văn lỗi đầu tiên và gửi log. Chưa có kết quả chạy Unity trên Windows.

## Alpha 2 Art Overhaul
Hầm mở rộng, có bậc hai bên và thang W/S. Camera theo xuống hầm. Cần chạy lại Unity audit; QA mới: docs/QA_REPORT_V012_ART.md. Giữ save v012, sao lưu trước khi thử.
