# Theo dõi lỗi và rủi ro

Không xác nhận bug runtime nào trong lần khảo sát tĩnh này.

## Cần xác minh

- **P1 / cần kiểm tra Editor:** chạy `Tools/Box Pusher/Run Gameplay Smoke Test`; hiện chưa có kết quả thực tế.
- **P2 / khả năng bảo trì:** `GameManager.LoadLevel(int)` không kiểm tra index trước khi tạo tên scene; caller nội bộ hiện dùng index catalog hợp lệ, nhưng API công khai có thể nhận giá trị ngoài phạm vi.
- **P2 / đóng gói:** game tải hình/âm thanh bằng `Resources`; kiểm tra asset thiếu, kích thước build và import setting trên build thật.
- **P3 / kiến trúc:** dữ liệu màn và runtime scene factory gắn chặt trong code; thay đổi màn cần biên dịch lại.

Các điểm trên là rủi ro cần xác minh, không phải lỗi tái hiện được. Chưa có cách tái hiện hoặc nguyên nhân gốc đã xác nhận.

