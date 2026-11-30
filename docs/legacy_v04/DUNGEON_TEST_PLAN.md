# Kiểm thử v0.4 — chưa chạy runtime
## Smoke test
1. Import Unity 6000.6.2f1; Console không có lỗi đỏ. Tools > Box Pusher Dungeon > Validate Campaign Assets, rồi Run All-Chamber Spawn Audit. Kiểm tra 10 ải, số ấn/hộp/quái, vách và relay.
2. MainMenu tiếng Việt có dấu, chọn 16:9, thử nhiều độ phân giải. Menu, TAB, ESC, R, volume, lưu/xóa tiến độ (2 lần xác nhận).
3. A/D và mũi tên, nhảy, giữ E đẩy/kéo, thả E dừng hộp, J mở rương khi đủ điều kiện; đứng gần rương khóa vẫn đánh được, rương không cấp vàng 2 lần. Chém 3 đòn đúng timing, tấn công bị gián đoạn khi nhận sát thương; Q nạp đúng hộp, không xuyên vách; phép có thời gian hồi và tác dụng khác nhau.
4. Test sai nguyên tố/sai thứ tự/relay chưa bật/hộp chưa nạp: không mở ấn; đúng nguyên tố đứng yên 0,28s: neo hộp; T không dời hộp đã neo; hộp rơi tự trở về; T khi đứng ngay chỗ xuất phát không đè nhân vật.
5. Máu 6, Sinh lực 8, hồi rương không vượt tối đa, đòn liên tục bị chặn trong i-frame; giáp giảm đòn nặng, Dash không dính đòn, rơi vực mất 1 máu và về điểm an toàn; chết, checkpoint, restart không nhân đôi vàng. Test chiến đấu và đường đạn qua địa hình.
6. Điểm không phụ thuộc vàng cũ, thưởng sao thời gian + lượt đẩy, T/rơi làm mất sao kỹ thuật. Lưu vàng/kỹ năng chỉ khi thắng; chơi lại lưu kỷ lục tốt nhất.
## Playthrough bắt buộc — không chỉ kiểm tra spawn
- Ải 01 Cổng lãng quên: Gỗ; hạ slime, J mở rương, đứng yên hộp trên ấn; khe 1,25. Xác minh đường đi, hộp vào ấn, cổng mở, không softlock.
- Ải 02 Tàn tích rêu phong: Mua Lướt, khe 3,45; hai hộp gỗ phòng 2, đẩy và kéo ngược. Xác minh đường đi, hộp vào ấn, cổng mở, không softlock.
- Ải 03 Hang pha lê: Mua Sức mạnh, hộp đá; hộp làm bậc bật relay cao 1,72. Xác minh đường đi, hộp vào ấn, cổng mở, không softlock.
- Ải 04 Ngục lửa: Mua Lửa, Q nạp, công tắc cao và gai theo nhịp. Xác minh đường đi, hộp vào ấn, cổng mở, không softlock.
- Ải 05 Vực băng giá: Mua Băng, ấn băng mở cầu qua khe 5. Xác minh đường đi, hộp vào ấn, cổng mở, không softlock.
- Ải 06 Điện sấm sét: Mua Sét, bè qua khe 6,4; pháp sư bắn từ xa. Xác minh đường đi, hộp vào ấn, cổng mở, không softlock.
- Ải 07 Đền chìm: Mua Nhảy đôi; bậc cao và rương phụ; đích cao 3,4. Xác minh đường đi, hộp vào ấn, cổng mở, không softlock.
- Ải 08 Hầm mộ đỏ: Relay cao 2,85; nhiều ấn tuần tự, vách mở từng cụm. Xác minh đường đi, hộp vào ấn, cổng mở, không softlock.
- Ải 09 Vực ma thuật: Đa nguyên tố, nhiều ấn tuần tự, Guardian. Xác minh đường đi, hộp vào ấn, cổng mở, không softlock.
- Ải 10 Vua cổ ngữ: Relay cao 2,85; 4 ấn phòng cuối, boss, đích cao. Xác minh đường đi, hộp vào ấn, cổng mở, không softlock.

Đặc biệt kiểm tra công tắc cao: bật khi chân nhân vật đứng trên đài; giải được bằng hộp làm bậc; bậc cao 2,85 cần hộp + nhảy đôi. Kiểm tra góc va chạm dưới đài và bước xuống. Test mức vàng bằng save trắng. Chỉ ghi DONE khi chạy thực tế và lưu bằng chứng.
