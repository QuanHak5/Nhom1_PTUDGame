# Box Pusher Adventure v0.8 — Huyền thoại nguyên tố
- Đọc README, HUONG_DAN_VUOT_10_AI.md, docs/QA_REPORT_V08.md trước khi sửa. Các tài liệu legacy_v* là lịch sử, v08 ưu tiên.
- Giữ Unity 6000.6.2f1, Built-in, Input Manager, GUID cũ. Giữ Box là trọng tâm; không bỏ khóa để né lỗi. Không chạy legacy builder.
- Kiểm thử ưu tiên chìa khóa ID, lồng vàng vs gương lam, 63 ấn thường + 5 hộp boss, receiver đúng vũ khí, nhấc hộp, save, khóa kép, tiến trình và AI. Giữ hai ô và giá nhiệm vụ miễn phí.
- Trước khi chỉnh: git status nếu có, bảo toàn thay đổi của người dùng. Sau sửa: chạy tools/validate_project.py và tools/check_v08_contract.py, kiểm thử Unity khi khả dụng, cập nhật docs. Không chạy check_v07_contract như tiêu chuẩn v08.
- Không tuyên bố compile, runtime, 60 FPS hoặc build đạt nếu chưa chạy. Không ghi đè v07, save v08 riêng.
