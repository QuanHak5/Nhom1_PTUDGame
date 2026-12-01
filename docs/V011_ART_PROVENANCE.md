# Nguồn tài nguyên v0.11
- Hero: ImageGen tạo atlas nền magenta, sau đó Python tách pose thủ công, khử chroma, chuẩn hóa khung 112×112. `V011_IMAGEGEN_SOURCE.png`, `V011_HERO_SPRITESHEET.png`, `V011_HERO_SPRITESHEET_INDEX.txt` lưu nguồn và ánh xạ. Frame runtime nằm trong Assets/Resources/Art.
- Vũ khí, một số quái, chest: cắt asset minh họa từ các concept do người dùng cung cấp, khử nền, chuẩn hóa kích thước; các frame wind/hurt/bob có biến đổi hình học. Boss dùng cả art crop concept/ImageGen và silhouette cũ.
- Box, tile, vòm, banner, nền, âm thanh: procedural. VFX: sửa texture hiện có, thêm halo; giữ hệ thống combat cũ. Không dùng nguyên ảnh poster làm sprite hoặc nền gameplay.
- Không phải 100% đồ họa được ImageGen vẽ lại độc lập. Không có screenshot gameplay trong môi trường này. Preview là ghép trực tiếp các PNG đã tích hợp.
