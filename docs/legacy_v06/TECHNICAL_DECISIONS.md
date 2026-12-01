# Quyết định kỹ thuật v0.5
- Giữ pipeline, package, scene và GUID v0.4. Partial DungeonRun.Arsenal tránh viết lại hệ thống cũ.
- Vàng/chìa là pickup có vị trí gốc và hút gần; không dùng Rigidbody để tránh mất nhiệm vụ vì rơi vực.
- Khóa phụ dùng bộ đếm thay vì bool để giải câu đố lồng + gương độc lập. Gương dùng phản xạ theo tiếp tuyến 45 độ, không phải raytrace toàn scene.
- Nhấc hộp: Kinematic trong lúc mang, BoxCastAll kiểm tra đường đi, bỏ qua va chạm riêng với hero, khôi phục Dynamic khi thả.
- Học kỹ năng nhiệm vụ là bắt buộc; shop dự trữ vàng, rương đầu bảo đảm đủ chi phí. Save v05 riêng để không xóa bản cũ.
