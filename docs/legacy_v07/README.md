# BOX PUSHER ADVENTURE — NGUYÊN GIỚI CỔ NGỮ v0.7

## Mở dự án
1. Giải nén ZIP vào thư mục mới D:\BoxPusherDungeon_v07; không ghi đè v0.6. Thư mục được chọn phải chứa trực tiếp Assets, Packages, ProjectSettings.
2. Unity Hub > Projects > Add > Add project from disk > chọn thư mục. Dùng Unity 6000.6.2f1 theo ProjectVersion.txt. Cảnh báo Built-in deprecated không phải lỗi biên dịch.
3. Sau import, kiểm tra Console. Nếu có lỗi đỏ, sửa lỗi đầu tiên trước. Mở Assets/Scenes/MainMenu.unity hoặc Tools > Box Pusher Dungeon > Open Main Menu, nhấn Play, chọn tab Game.
4. Menu chọn TIẾP TỤC hoặc ải đã mở. v0.7 có save riêng, không làm mất v0.6.

## Phím
| Phím | Tác dụng |
|---|---|
| ← → hoặc A D | Di chuyển |
| ↑ / W / Space | Nhảy; giữ để đạt độ cao tối đa. Sau học nhảy đôi, nhấn lần nữa khi trên không |
| Shift trái/phải | Lướt theo hướng đang giữ hoặc hướng nhìn (sau học Lướt) |
| U giữ | Đẩy/kéo hộp, đi trái/phải |
| Y | Nhấc hộp; nhấn lại để đặt theo hướng nhìn. Không mang hộp qua chỗ hẹp |
| J | Đánh thường; mở rương, lồng, xoay gương; nhặt vũ khí nếu an toàn |
| K | Tuyệt chiêu vũ khí, tốn mana |
| L | Nạp hộp Lửa/Băng/Sét miễn mana hoặc thi triển phép đã chọn |
| 1 / 2 / 3 | Chọn Lửa/Băng/Sét đã học |
| P | Cửa hàng; mua/trang bị/rèn |
| H | Đổi ô vũ khí chính và dự phòng |
| G | Thả vũ khí đang cầm khi đứng trong phòng, phải còn một vũ khí dự phòng |
| I | Hồ sơ nhân vật và bật/tắt rung camera |
| T | Phục hồi hộp chưa neo; không xóa các ấn/khóa đã hoàn thành |
| R / Esc | Chơi lại ải / tạm dừng |

## Vũ khí
Kiếm có sẵn; mua cung, gậy, giáo, đao, rìu ở P. Mua món thứ hai sẽ tạo ô dự phòng. H đổi vũ khí; sprite trên tay thay đổi, món dự phòng hiện phía sau. Mua món thứ ba khi hai ô đầy thì món chính cũ vào kho, món dự phòng giữ nguyên. Vào P để lấy lại món ở kho. G thả món đang cầm xuống vị trí hiện tại, ô dự phòng tự chuyển thành ô chính. J nhặt nếu ở gần và không đang đánh/mang hộp, không có quái sống quá gần. Nếu hai ô đầy, thả một món trước. Không cho thả vũ khí cuối cùng. Vũ khí bỏ quên sẽ mất khỏi kho khi qua ải (cấp rèn theo loại vẫn giữ); không thể mua lại món đang nằm trong ải để nhân bản.

## Hướng dẫn và test
Đọc HUONG_DAN_VUOT_10_AI.md. Để test: Tools > Box Pusher Dungeon > Validate Campaign Assets; dừng Play rồi chọn Run All-Chamber Spawn Audit. Sau đó chơi từng ải theo docs/DUNGEON_TEST_PLAN.md. Không sử dụng legacy smoke/builder cho dungeon. Build Windows chỉ sau khi không có lỗi đỏ và nghiệm thu đủ 10 ải.

**Trạng thái:** đã kiểm tra tĩnh source, tài nguyên, GUID, scene, phép tính độ cao và cấu trúc ZIP. Chưa có Unity Editor trong môi trường tạo bản này, chưa biên dịch C#, chưa đo FPS hay chơi hết ải, chưa có EXE.
