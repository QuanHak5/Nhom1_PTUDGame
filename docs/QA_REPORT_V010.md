# QA v0.10 – báo cáo bàn giao
## Đã kiểm tra trong môi trường tạo ZIP
- Source v0.9.1 chính xác, giữ asset/scene/GUID; DX11 đặt trong ProjectSettings và launcher buộc DX11.
- Kiểm tra ảnh PNG, WAV, GUID, 11 scene, cân bằng dấu trong C#, bảng nguyên tố và phụ thuộc chỉ hướng về sau. Xem STATIC_VALIDATION_V010.txt.
- Điều kiện cửa và boss không còn ChestOpened/paid talent; 6 kỹ năng cơ bản mở miễn phí, không cần vàng. 67 hộp thường; 5 hộp boss; 7 unlock link, 5 charge link, 3 seal key.
- Đã thêm vào DungeonAuditRunner kiểm tra skill mask, mô phỏng ải đầu bằng việc hạ quái và đặt hộp vào ấn, xác minh cửa mở khi ChestOpened=false. Chưa chạy Unity audit.
## Phải nghiệm thu trên Windows
1. Chạy MO_GAME_DX11.bat, xác nhận DX11 và Console 0 lỗi đỏ. v0.9.1 log trước có Tundra build success rồi crash D3D12 0x887A0005 ở Present; DX11 là cách tránh nhánh API, không chứng minh lỗi GPU đã hết.
2. Play menu, ải 1 và 2 không mở rương hoặc mua gì. Qua cửa, check điểm hồi sức và Shift tự mở ở ải 2. Tắt Play, chạy All-Chamber Spawn Audit.
3. Từng ải thử không mua, không mở rương, giải hộp đúng vị trí. Ải 4–10 không có lời giải cố định. Test khóa kép, bia cung, gương, năng lượng từ ấn, key do seal sinh (ải 8–10), reset và checkpoint. Kiểm tra thu chìa ở vùng gần ấn, không trùng.
4. Test các bệ cao, kéo/nhấc/đặt, hướng tấn công, boss cuối, vũ khí miễn phí, VFX, UI và audio. Test mọi cửa khi đủ ấn nhưng chưa mở rương.
5. Đo Profiler trên máy RTX 3050 Laptop, 16 GB: CPU, GPU, GC, draw calls, memory, 10 phút chạy, ải cuối nhiều vật thể. Ghi số liệu thực tế. Không tuyên bố 60 FPS.
## Chưa hoàn thành hoặc chưa xác minh
Unity compile, runtime, build EXE, playthrough đủ 10 ải và FPS chưa chạy. Background/tileset/VFX mới là art procedural, không phải sprite sheet do họa sĩ chuyên nghiệp vẽ tay; nhân vật cải tiến texture, giữ cấu trúc pose/cánh tay v09. Map vẫn 2 phòng chính, có nhánh phụ và bố cục cell chỉnh tay, chưa phải thế giới Metroidvania hoàn toàn thiết kế thủ công. Boss vẫn chung AI nền với đòn riêng; không có AI hoàn toàn độc lập. AudioSource có 10 ambient mới; Audio Mixer dùng công cụ cũ, chưa nghiệm thu. Chuột chưa rebind. Không bổ sung NPC, cây kỹ năng phân nhánh, Boss Rush hoặc online; ưu tiên ổn định tiến trình. Không coi bản này là release thương mại đã nghiệm thu.
