# Nguồn hình ảnh và âm thanh

Tài nguyên đang dùng nằm trong [Art](../Assets/Resources/Art) và [Audio](../Assets/Resources/Audio). Khi thay sprite hoặc âm thanh tại chỗ, giữ tệp `.meta` tương ứng. Các công cụ tạo tài nguyên cũ chỉ dùng để tra cứu nguồn gốc. Chạy lại chúng trên RC6 có thể ghi đè nội dung đã chỉnh.

## Nhân vật và hiệu ứng

- **RC6** dùng hình tham chiếu do người dùng cung cấp. Xem [ảnh gốc](RC6_REFERENCE.png) và [ghi chú về nguồn, giới hạn và quyền sử dụng](RC6_QA.md#provenance). Nhóm chưa xác minh độc lập quyền khai thác thương mại của hình tham chiếu và các sprite phái sinh.
- **RC5** dùng `tools/rc5_regalia.py` và các đường cong chuyển động sẵn có. [Ghi chú nghiên cứu RC5](https://github.com/QuanHak5/Nhom1_PTUDGame/blob/16fd52c4fca0295babbe37d7f026b1fa0e145a7a/docs/RC5_QA.md#research-and-provenance) lưu các nguồn tham khảo tạo hình.
- **v0.11–0.12** sử dụng ảnh tạo bằng ImageGen, hình tham chiếu do người dùng cung cấp và tài nguyên tạo bằng mã. Xem [nguồn đồ họa v0.11](V011_ART_PROVENANCE.md) và [nhật ký đồ họa v0.12](https://github.com/QuanHak5/Nhom1_PTUDGame/blob/16fd52c4fca0295babbe37d7f026b1fa0e145a7a/docs/CHANGELOG_V012_ART.md).

## Tài nguyên kế thừa

| Phiên bản | Nguồn và cách tạo |
| --- | --- |
| v0.2 | Sprite công nhân, thùng và địa hình tạo bằng mã. Nhạc FoundryLoop và hiệu ứng WAV tổng hợp. Cần kiểm tra giấy phép riêng với nội dung kế thừa từ gói ban đầu. |
| v0.3–0.4 | `generate_dungeon_assets.py` tạo đồ họa hầm ngục, nhân vật, hộp, ấn và âm thanh. Các gói tải ngoài được nêu trong [ghi chú v0.4](https://github.com/QuanHak5/Nhom1_PTUDGame/blob/16fd52c4fca0295babbe37d7f026b1fa0e145a7a/docs/legacy_v04/ASSET_REGISTRY.md) chỉ là gợi ý. |
| v0.5–0.6 | `generate_v05_assets.py` và `generate_v06_assets.py` tạo tư thế nhân vật, quái, biểu tượng, hiệu ứng và WAV. |
| v0.7 | `generate_v07_assets.py` và `generate_v07_elements.py` tạo bộ V07, các sprite hộp và ấn của bốn nguyên tố bổ sung, cùng âm thanh va chạm. |
| v0.8–0.10 | `generate_v08_art_audio.py`, `generate_v08_enemies.py`, `generate_v09_art.py`, `generate_v10_art.py` và `generate_v10_ambient.py` tạo đồ họa, quái và âm thanh môi trường. |

Các script trên nằm trong [tools](../tools). Với tài nguyên tải từ bên ngoài, ghi tên tác giả, URL nguồn, giấy phép, điều kiện ghi công, quyền phân phối và đường dẫn trong dự án.
