# BOX PUSHER ADVENTURE v0.8 — HUYỀN THOẠI NGUYÊN TỐ

Bản thử nghiệm dựa trên ZIP v0.7 được cung cấp. Unity 6000.6.2f1, Built-in Render Pipeline, Input Manager; giữ các GUID cũ. Save chiến dịch v08 độc lập. Không ghi đè dự án v07.

## Mở game
1. Giải nén vào thư mục riêng, ví dụ `D:\BoxPusherDungeon_v08`. Kiểm tra Assets, Packages, ProjectSettings nằm ngay trong thư mục này.
2. Unity Hub > Add project from disk > chọn thư mục. Mở bằng Unity 6000.6.2f1.
3. Sau import, kiểm tra Console. Mở `Assets/Scenes/MainMenu.unity`, nhấn Play rồi chọn Game. Chọn Tiếp tục hoặc Hành trình mới (xác nhận nếu xóa save v08).
4. Nếu có lỗi đỏ, chụp lỗi đầu tiên và tên file/dòng. Không dùng legacy scene builder.

## Điều khiển mặc định
| Phím | Công dụng |
|---|---|
| A/D hoặc ←/→ | Di chuyển |
| Space/W/↑ | Nhảy; nhấn lần nữa trên không sau khi học Nhảy đôi |
| Shift | Lướt theo hướng di chuyển hoặc hướng nhìn, sau khi học |
| S | Đi xuống nền một chiều khi có nền phù hợp |
| Chuột | Hướng nhìn và góc ngắm |
| Chuột trái | Đánh thường hoặc nhấp vào rương/lồng/gương/giá vũ khí khi ở gần |
| Chuột phải | Tuyệt chiêu, tốn mana |
| Q | Nạp hộp đúng nguyên tố ở gần (miễn mana) hoặc thi triển phép |
| E giữ | Kết hợp A/D đẩy hoặc kéo hộp |
| F | Nhấc/đặt hộp |
| Tab / cuộn chuột | Đổi hai ô vũ khí |
| 1/2/3 | Lửa/Băng/Sét đã học |
| G | Thả vũ khí chính nếu còn vũ khí dự phòng |
| P / I | Cửa hàng / hồ sơ |
| T | Đặt lại hộp chưa neo |
| R | Chơi lại, cần xác nhận |
| Esc | Tạm dừng/đóng giao diện |

Cài đặt menu có chế độ bàn phím cũ: J/K/L, U/Y, H. Bàn phím cũ dùng hướng ngang. Trong chế độ chuột, đưa con trỏ lên vật thể tương tác, đứng gần và click trái; nếu không có mục tiêu hợp lệ thì đánh. J là phím dự phòng. Khi mang hộp, hướng vật lý không chạy theo chuột. Cung và gậy bắn theo góc ngắm. Giá vũ khí nhiệm vụ miễn phí, đứng cạnh và click/J. Hộp đã neo không thể tái sử dụng. Không đánh/lướt khi đang mang hộp.

## Chơi và kiểm thử
Đọc `HUONG_DAN_VUOT_10_AI.md`. Dùng `Tools > Box Pusher Dungeon > Validate Campaign Assets`, dừng Play và chạy `Run All-Chamber Spawn Audit` nếu menu hiện. Chơi đủ 10 ải theo hướng dẫn. Báo cáo Console, ảnh và ải/phòng/ô khi gặp lỗi. Các công cụ Python kiểm tra tĩnh: `python tools/validate_project.py` và `python tools/check_v08_contract.py`.

**Giới hạn:** Chưa chạy Unity Editor, compiler C#, Play Mode, kiểm thử đường đi thực tế hay đo FPS. Không có EXE. Đây là bản source thử nghiệm, không phải release đã nghiệm thu. Các tài liệu trong legacy_v* chỉ là lịch sử.
