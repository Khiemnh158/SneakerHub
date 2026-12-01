# Cập nhật bàn giao Gentle Step

- Nhánh hiện tại: `feature/customer-gentle-step`; repo đã public.
- Local app chính: `http://localhost:5073` / WebDayTheThaoDb. QA: `http://localhost:5074` / SneakerHubGentleUiQa.
- UI dùng `gentle-step.css`, `header-theme.css` và `gentle-step.js`, giữ nền cấu trúc MVC cùng JS nghiệp vụ cũ.
- Xem [GENTLE_STEP_RELEASE.md](docs/GENTLE_STEP_RELEASE.md) cho nguồn media, dữ liệu demo, phạm vi và kiểm thử.
- Hai video cũ giữ nguyên. Không đổi slogan: “Not just shoes, but every gentle step.” Giữ Nam/Nữ/Trẻ em.
- Danh mục hiện có 26 phối màu/16 mẫu/6 loại/72 ảnh. Đối tượng lọc chính xác, Unisex riêng. `header-theme.css` sửa header và dark mode; không bỏ quy tắc ảnh `mix-blend-mode:normal` ở theme tối.
- Seed mới dùng Data/customer-catalog.json, không ghi đè giá/tồn kho đã tồn tại; ngừng hiển thị một lần các slug demo cũ có ảnh không khớp, không xóa lịch sử.

---

# Bàn giao phát triển SneakerHub

Cập nhật 01/12/2026. Bản bàn giao ban đầu từng dùng repository private/nhánh `main`; trạng thái mới là public/nhánh `feature/customer-gentle-step` như ghi ở đầu tài liệu.

## Phạm vi và hiện trạng

Chủ dự án yêu cầu lưu source lên repo GitHub mới và ghi chi tiết phần đã làm/TODO để tiếp tục phát triển. Chủ dự án xác nhận hiện có luồng đăng nhập và UI khách hàng. Source còn có mã giỏ hàng/checkout/đơn/wishlist/review nhưng chưa có kết quả nghiệm thu toàn bộ hành trình. Chưa có Admin và Staff. Lần bàn giao này bổ sung tài liệu, không triển khai các module mới.

Đọc `README.md`, `TODO.md`, `DEVELOPMENT_PLAN.md` trước khi viết thêm code. Tài liệu kế hoạch phân biệt rõ hiện trạng với chức năng đề xuất, có ma trận quyền, thứ tự triển khai và tiêu chí nghiệm thu.

## Source và môi trường

- Bản gốc: `webdaythethao_SneakerHub_V7_1_4_Hero_Zoom_FULL.zip`.
- Workspace hiện mở trong VS Code: `C:\Users\Khiem158\Documents\Codex\2026-12-01\new-chat-2\SneakerHub_V7_1_4`.
- ASP.NET Core MVC/Razor, .NET 9, EF Core 9, SQL Server LocalDB; solution `webdaythethao.sln`.
- `global.json` ghim SDK 9.0.316. Có launcher `RUN-SneakerHub.cmd`.
- Build trước đó đạt 0 lỗi/0 cảnh báo; kết quả kiểm tra mới được ghi ở cuối TODO.
- Lần chạy trước lỗi LocalDB tại `EnsureCreatedAsync`; cần xác minh lại trong phiên Windows của người phát triển. Không coi database bị hỏng hoặc tự xóa database để xử lý.
- Giữ ảnh/video cần chạy ứng dụng. `.gitignore` loại build output, cache CLI, database, env và chứng chỉ; không commit secrets.

## Công việc tiếp theo

1. Chạy và nghiệm thu luồng khách hàng với DB demo, đặc biệt checkout success và xử lý đồng thời.
2. Chốt mô hình user/role rồi tạo migration nâng cấp an toàn; hiện cookie chỉ cấp role Customer.
3. Làm Admin quản lý sản phẩm/biến thể/ảnh/tồn kho; làm Staff xử lý chuỗi trạng thái đơn.
4. Hoàn thiện thanh toán/vận chuyển, test phân quyền và toàn bộ hành trình theo `DEVELOPMENT_PLAN.md`.
5. Mỗi thay đổi cập nhật TODO bằng kết quả thực tế; build pass không thay cho kiểm thử runtime.

GitHub đã truy cập được và repo mới đã tạo trong phiên hiện tại; ghi chú hạn chế GitHub của phiên cũ không còn mô tả trạng thái hiện nay. Khi tiếp tục dùng git pull/push bình thường và không force-push hoặc ghi đè công việc người khác. Chưa có yêu cầu deploy website hoặc tích hợp thanh toán thật.
