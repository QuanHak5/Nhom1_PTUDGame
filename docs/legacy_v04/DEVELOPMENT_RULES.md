# Quy tắc phát triển

- Bảo toàn thay đổi người khác, GUID `.meta`, serialized field và tài nguyên Unity.
- Không tự ý nâng Unity/URP, đổi pipeline/input, sửa tags/layers/physics, scene hoặc package ngoài yêu cầu.
- Giữ nguyên API component/field serialized nếu có thể; kiểm tra toàn bộ caller khi sửa.
- Dùng `SerializeField` cho cấu hình Inspector; tránh API lỗi thời và cấp phát lặp không cần thiết trong vòng lặp physics.
- Chuyển động physics trong `FixedUpdate`; cập nhật camera/render trong `LateUpdate`; dùng `Time.fixedDeltaTime`/`deltaTime` phù hợp.
- Kiểm tra null/lifecycle cho tham chiếu scene; tránh tạo trạng thái runtime ẩn ngoài kiến trúc hiện tại.
- Không thêm tính năng ngoài phạm vi. Đề xuất roadmap không đồng nghĩa đã được duyệt.
- Cập nhật tài liệu liên quan và `CHANGELOG.md` khi hành vi/kiến trúc thay đổi.
- Không commit/push nếu chưa được yêu cầu; luôn xem lại `git diff`.

