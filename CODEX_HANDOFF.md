# Bàn giao phát triển SneakerHub

## Mục tiêu người dùng

Đưa toàn bộ source dự án lên GitHub của Khiemnh158, ghi chi tiết phần đã làm và TODO, sau đó tiếp tục cải thiện thiết kế website bằng Codex. Tên repo dự kiến `SneakerHub`, mặc định Private; repo chưa được tạo hoặc xác nhận tồn tại.

## Nguồn và vị trí

- Archive gốc: `webdaythethao_SneakerHub_V7_1_4_Hero_Zoom_FULL.zip`.
- Workspace trên máy: `C:\Users\Khiem158\Documents\Codex\2026-12-01\new-chat-2\SneakerHub_V7_1_4`.
- Solution: `webdaythethao.sln`; ứng dụng ASP.NET Core MVC 9.
- Đọc `README.md` và `TODO.md` trước khi tiếp tục; giữ ảnh và video nguyên vẹn.

## Đã xác minh

Build SDK 9.0.316 thành công, 0 warning/0 error. Restore thành công bằng cache `C:\Users\Khiem158\.nuget\packages` với CLI home cục bộ. Đã mở source trang chủ trong VS Code.

Chạy ứng dụng thất bại ở khởi tạo LocalDB: SQL Network Interfaces error 50, automatic instance không tạo được trong môi trường thực thi. Chưa xác nhận runtime, database seed hoặc hành trình mua hàng. Không tự kết luận SQL Server trên máy hỏng chỉ từ giới hạn môi trường này.

## Trở ngại GitHub

Hai lần thao tác trình duyệt tới github.com bị từ chối; lần mới nhất báo saved permission/managed policy chặn network egress. Không dùng bề mặt khác, CLI, API hoặc tác vụ mới để lách hạn chế này. Chỉ tiếp tục upload sau khi người dùng thay đổi quyền và có xác nhận truy cập được. Chuẩn bị source local vẫn được phép. Không công bố repo/push thành công khi chưa có bằng chứng.

## Công việc tiếp theo

1. Chẩn đoán startup/LocalDB và chạy đúng source hiện tại trước khi thay đổi UI.
2. Kiểm tra các vấn đề P0 trong TODO, đặc biệt quyền xem trang checkout success và xử lý đồng thời tồn kho/voucher.
3. Cải thiện thiết kế trang chủ, listing, detail, giỏ và checkout theo P1; ưu tiên chất lượng mobile, tính nhất quán và trải nghiệm mua hàng.
4. Build và kiểm thử thực tế; cập nhật TODO với bằng chứng, không chỉ tick vì có mã.
5. Khi GitHub đã được mở quyền, tạo repo mới Private đúng tài khoản và upload toàn bộ source/assets cùng tài liệu. Bỏ qua bin/obj/cache, database và bí mật theo .gitignore. Không ghi đè repo có sẵn.

Không yêu cầu hoặc ghi lại mật khẩu GitHub, token hay bí mật người dùng trong tài liệu/commit. Chưa có yêu cầu deploy công khai hoặc tích hợp thanh toán thật.
