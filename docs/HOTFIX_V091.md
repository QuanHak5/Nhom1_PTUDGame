# v0.9.1 — Hotfix CS0136

Lỗi người chơi báo: Assets/Scripts/DungeonElementBarrier.cs(23,265), CS0136.
Nguyên nhân: biến cục bộ `p` trong nhánh Wind/foreach xung đột với biến `p` trong phạm vi bao ngoài của FixedUpdate.
Sửa: đổi biến trong foreach thành `otherPosition` và cả ba tham chiếu. Giữ nguyên điều kiện và vật lý, không đổi GUID, asset, scene hay save v09.
Kiểm tra: đối chiếu source và ZIP; chưa biên dịch bằng Unity. Mở lại bằng Unity 6000.6.2f1, xác nhận Console không còn CS0136; kiểm thử hộp Gió nâng hộp nhẹ và các phản ứng nguyên tố. 10 cảnh báo CS0618 không thuộc hotfix này.
