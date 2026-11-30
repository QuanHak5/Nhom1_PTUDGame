# Kịch bản nghiệm thu v0.6 (chưa chạy trong Unity)
- Build/import: Unity 6000.6.2f1, Console không lỗi đỏ; Validate Campaign Assets; All-Chamber Spawn Audit. 11 scene, 10 ải, hai phòng mỗi ải. Kiểm tra rương ẩn khi quái còn sống.
- Vàng: giết từng quái, ví chưa tăng ngay; lại gần vàng mới tăng một lần; rời xa rồi quay lại vẫn nhặt được. Quái cuối hiện rương và chìa nếu NeedsKey. J ưu tiên rương đủ điều kiện; không xuất hiện lại khi mở.
- 6 vũ khí: mua/đổi đúng giá, không mua lại; J/K khác tầm và hình ảnh; kiếm K 3 nhát, gậy 5 cầu, cung 3 tên, giáo dài, đao 2 phía, rìu địa chấn; va chạm không xuyên địa hình. Kiểm tra hồi chiêu, đệm J, đánh bị ngắt khi trúng đòn. Phép L không nhầm với K; 1/2/3 chọn đúng; băng làm chậm, lửa/sét bắn đạn.
- Shop: 3 trang, đủ tiền/thiếu tiền, kỹ năng nhiệm vụ được dự trữ, mua mastery cần điều kiện, Sinh lực và Thể lực nâng máu đúng, không hồi quá max. Pause/P không gây sát thương trong overlay. Kiểm tra font tiếng Việt ở 720p/1080p.
- Hộp: U đẩy/kéo cả hai phía, Y nhấc/đặt trên đất và bệ, không xuyên tường, hộp đá thiếu Might không di chuyển, đang nhấc không dash/đánh, rơi vực/hurt buông an toàn. T không dời hộp neo và không mở khóa phụ chưa giải. Kiểm tra khi bị chắn ở chỗ spawn.
- Lồng: J khi thiếu chìa không mở, nhặt chìa rồi J mở đúng một lần, hộp vẫn khóa nếu còn khóa ánh sáng. Gương: J xoay A/B độc lập, tia phản xạ đúng hướng, receiver sáng khi A hướng phải, B hướng lên; gỡ đúng một khóa. Kiểm tra thứ tự ngược nhau ở ải 8–10.
- Ấn: sai loại/sai vị trí/chưa nạp/chưa giải phụ/đang nhấc không kích hoạt; đúng điều kiện và yên 0,28s neo hộp; đủ tất cả mới mở cửa. Kiểm tra cầu băng, bè sét, relay trên cao, phân vùng thứ tự và cửa cuối.
- Boss: ải 5/8/9/10, xem cả 3 pattern, báo trước, dưới nửa máu tăng nhịp, địa chấn né bằng nhảy, đạn bị địa hình cản, kill chỉ trao loot một lần.
- Tiến trình: ải 1→10 bằng save trắng; R/chết/hồi sinh/checkpoint; lưu vàng/kỹ năng/vũ khí/mastery khi thắng; mở lại game; reset v06 không xóa v05/v04. Sao/điểm và bộ đếm lượt gồm nhấc hộp.
- Đường đi ải 3–10: kiểm tra bệ cao bằng Y và Y đặt hướng ấn, bậc 0,73m/1,52m; kiểm tra công tắc cao và đường cuối; xác nhận từng ải thực sự có lời giải bằng thao tác người chơi.

## Bổ sung bắt buộc v0.6
- Mana: 100 lúc vào ải; từng K trừ đúng 24/36/30/28/32/40, L chiến đấu trừ 20/24/26, L nạp hộp tại 0 MP vẫn được. Không trừ khi thiếu mana, hồi chiêu, mang hộp hoặc rìu K trên không. Đánh thường không mất MP, trúng +3; chờ .85s rồi hồi 9/s, không vượt 100. Pause/shop không hồi. Rương chính +45, bí mật +20.
- Kiểm tra J ở cạnh lồng/gương khi còn quái không mất quyền đánh; sau khi dọn quái J mở đúng cơ quan; thiếu chìa không mở. J rương chỉ một lần.
- Nhấn ↑ hai lần sau khi học nhảy đôi; trước khi học không nhảy thêm; A/D hoặc ←/→ nhấn hai lần cùng hướng trong .30s mới dash, không dash khi giữ U hay mang Y. Thử ngắt bằng pause, đổi hướng, sát thương. Kiểm tra ải 2,7–10 và đường vượt vực.
- K kiếm đủ 3 nhát, cung thường 1 tên/K 3 tên xuyên, gậy thường 1 cầu/K 5 cầu nổ lan, giáo đâm dải hẹp, đao quét hai phía, rìu K trên mặt đất. Đạn không xuyên tường, không trúng mục tiêu phía sau tường; mỗi đạn không đánh cùng địch hai lần. Đổi vũ khí giữa windup không tạo hit sai vũ khí. Kiểm tra VFX tại điểm chạm và âm thanh, hiệu năng.
- P shop: icon 6 vũ khí, 9 kỹ năng, 6 mastery; coin cạnh giá kể cả item chưa mở; không mua thiếu tiền; không vượt tiền dự trữ; kiểm tra font ở 720p/1080p.
- Save v06 độc lập, không xóa v05. Kiểm thử 10 ải từ đầu.
