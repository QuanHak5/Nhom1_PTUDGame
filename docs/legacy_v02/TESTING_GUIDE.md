# Hướng dẫn kiểm thử

## Kiểm tra tĩnh đã thực hiện

Đọc cấu trúc source, scene YAML, build scene list, manifest/lock, ProjectVersion, một số ProjectSettings và danh sách resource. Đây không chứng minh project biên dịch hoặc gameplay đúng khi chạy.

## Smoke test có sẵn

Trong Unity Editor, dừng Play Mode, chọn **Tools → Box Pusher → Run Gameplay Smoke Test**. `DemoSmokeTest` mở scene đầu, vào Play Mode và `SmokeDriver` kiểm tra retry Level01, giải sáu phòng, trigger thắng, chuyển màn và quay lại menu; timeout 180 giây. Kết quả cần đọc trong Console/log. Chưa chạy trong lần onboarding.

## Kiểm tra thủ công cần thiết

- Menu: Start, chọn từng màn, Quit.
- Gameplay: trái/phải, nhảy, giữ E để kéo/đẩy, release, retry R, menu Esc.
- Cơ chế: cửa với một/hai công tắc; chốt công tắc; ngưỡng khối lượng; thang nâng; điều kiện thoát.
- Chết/rơi, retry, hoàn thành màn cuối và quay về menu.
- Quan sát Console, collider/physics, layout UI ở 1280×720 và tỷ lệ khác.
- Build Windows x64 qua **Tools → Box Pusher → Build Windows x64** sau khi chọn Windows x64 trong Build Profiles; xác nhận thành công bằng Build Report và chạy executable.

