# Bàn giao phiên làm việc

## Hoàn tất

Onboarding tĩnh repository và tạo bộ nhớ dự án trong `AGENTS.md` cùng `docs/`. Dự án là Box Pusher Adventure, Unity 6000.6.2f1 / URP 17.6.0, sáu màn giải đố platformer 2D được tạo runtime.

## Chưa xác minh

Chưa mở Unity, compile, chạy Play Mode/smoke test, kiểm tra hình ảnh/âm thanh trong game hay tạo build. Các kết luận gameplay là dựa trên code và cấu hình, không phải quan sát runtime.

## Trạng thái Git cần giữ

Ban đầu nhánh `main` tại `457fe15`. Có thay đổi có sẵn trong `ProjectSettings/ProjectAuditorSettings.asset`, `ProjectSettings/QualitySettings.asset` và file untracked `ProjectSettings/URPProjectSettings.asset`. Không sửa chúng trong onboarding.

## Tiếp theo

Người dùng có thể yêu cầu tính năng đầu tiên. Trước đó, nếu thuận tiện, chạy smoke test hiện có theo `docs/TESTING_GUIDE.md` và ghi nhận kết quả; không đánh dấu DONE khi chưa có bằng chứng kiểm thử.



## v0.2 handover
Source upgrade packaged; first task is import and run smoke + manual tests. Fix only evidenced issues. Confirm four new levels solvable and tune scores before adding worlds. See HUONG_DAN_MO_GAME.md and docs/UPGRADE_TEST_PLAN.md.
