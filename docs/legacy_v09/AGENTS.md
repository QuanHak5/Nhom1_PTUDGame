# Box Pusher Adventure v0.9 — Huyền thoại nguyên tố
Đọc README, HUONG_DAN_MO_GAME, HUONG_DAN_VUOT_10_AI và docs/QA_REPORT_V09.md trước khi sửa. Giữ Unity 6000.6.2f1, Built-in, Input Manager, GUID cũ; giữ Box làm trọng tâm. Không chạy legacy builder.
- Ưu tiên kiểm thử tụ lực, điểm cầm, hướng 360°, bệ một chiều, chìa khóa, rương trước boss, gate cuối ải, nhánh thưởng, các ấn, save và input rebind.
- Trước khi sửa: kiểm tra Git nếu có, bảo toàn thay đổi. Sau sửa chạy tools/validate_project.py và tools/check_v09_contract.py, cập nhật docs.
- Chưa có Unity Editor trong môi trường bàn giao; không tuyên bố biên dịch, FPS hoặc phá đảo đã đạt. Lưu v09 riêng.


# v0.9.1 — Hotfix CS0136

Lỗi người chơi báo: Assets/Scripts/DungeonElementBarrier.cs(23,265), CS0136.
Nguyên nhân: biến cục bộ `p` trong nhánh Wind/foreach xung đột với biến `p` trong phạm vi bao ngoài của FixedUpdate.
Sửa: đổi biến trong foreach thành `otherPosition` và cả ba tham chiếu. Giữ nguyên điều kiện và vật lý, không đổi GUID, asset, scene hay save v09.
Kiểm tra: đối chiếu source và ZIP; chưa biên dịch bằng Unity. Mở lại bằng Unity 6000.6.2f1, xác nhận Console không còn CS0136; kiểm thử hộp Gió nâng hộp nhẹ và các phản ứng nguyên tố. 10 cảnh báo CS0618 không thuộc hotfix này.
