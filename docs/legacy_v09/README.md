# BOX PUSHER ADVENTURE v0.9 — HUYỀN THOẠI NGUYÊN TỐ
Bản source thử nghiệm phát triển trực tiếp từ v0.8. Unity 6000.6.2f1, Built-in, 10 ải.
## Mở
Giải nén thư mục gốc, Unity Hub Add project from disk, mở Assets/Scenes/MainMenu.unity. Xem HUONG_DAN_MO_GAME.md và HUONG_DAN_VUOT_10_AI.md. Save v09 độc lập.
## Mới
- Không gian phòng rộng hơn, khu quái trước puzzle, 5 đấu trường cuối ải (5/7/8/9/10), bệ một chiều và nhánh rương thưởng.
- Vũ khí có pivot/arm/hand, xoay 360 độ theo chuột; tụ lực chuột trái, tuyệt chiêu chuột phải, hiệu ứng lửa/băng/sét.
- Sprite nền nhiều lớp, ánh đuốc, sprite chiến thắng/thất bại; asset tạo procedural, chưa phải sản phẩm artist thủ công.
- 20 phím tùy chỉnh, nhạc/ambient/SFX, VFX pool, công cụ tạo Audio Mixer trong Editor.
## QA
Chạy tools/validate_project.py, tools/check_v09_contract.py. Unity chưa chạy; chưa đo FPS, chưa xác minh 10 đường giải, chưa xuất EXE. Xem docs/QA_REPORT_V09.md. Tài liệu v08 và legacy chỉ là lịch sử.


# v0.9.1 — Hotfix CS0136

Lỗi người chơi báo: Assets/Scripts/DungeonElementBarrier.cs(23,265), CS0136.
Nguyên nhân: biến cục bộ `p` trong nhánh Wind/foreach xung đột với biến `p` trong phạm vi bao ngoài của FixedUpdate.
Sửa: đổi biến trong foreach thành `otherPosition` và cả ba tham chiếu. Giữ nguyên điều kiện và vật lý, không đổi GUID, asset, scene hay save v09.
Kiểm tra: đối chiếu source và ZIP; chưa biên dịch bằng Unity. Mở lại bằng Unity 6000.6.2f1, xác nhận Console không còn CS0136; kiểm thử hộp Gió nâng hộp nhẹ và các phản ứng nguyên tố. 10 cảnh báo CS0618 không thuộc hotfix này.
