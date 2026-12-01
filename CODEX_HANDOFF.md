# Bàn giao SneakerHub — 01/12/2026

## Source chính

- Repository **public**: [Khiemnh158/SneakerHub](https://github.com/Khiemnh158/SneakerHub).
- Nhánh tiếp tục phát triển: **`main`**. Toàn bộ source Gentle Step, catalog mới và sửa header/dark mode đã được đưa vào lịch sử `main` từ `feature/customer-gentle-step` bằng fast-forward.
- Bản UI/catalog gần nhất: `a88d16d`; commit bàn giao sau đó cập nhật tài liệu trên `main`. Nhánh tính năng cũ được giữ để tham chiếu.
- Workspace VS Code: `C:\Users\Khiem158\Documents\Codex\2026-12-01\new-chat-2\SneakerHub_V7_1_4`.
- Source nền: `webdaythethao_SneakerHub_V7_1_4_Hero_Zoom_FULL.zip`. Không cần upload lại archive hoặc build output.

## Đã làm và mức kiểm chứng

- UI Customer đồng bộ: home/carousel, listing/filter, detail/gallery/size/màu, giỏ/checkout, login/register, tài khoản, wishlist, đơn/tra cứu và hỗ trợ tĩnh.
- Giữ slogan “Not just shoes, but every gentle step.”, hai video cũ và tab Nam/Nữ/Trẻ em. Cho xem shop trước; checkout bắt buộc Customer và giữ giỏ/returnUrl.
- Catalog 26 phối màu/16 mẫu/6 loại/72 ảnh; Unisex riêng. Đã sửa menu lệch, search ngắn và ảnh/chữ bị chìm trong dark mode.
- Build .NET gần nhất 0 lỗi/0 cảnh báo; đã kiểm tra HTTP và trực quan Edge. Đã chạy giỏ khách → đăng ký → checkout → COD QA → trừ tồn trên database riêng. Đây không phải nghiệm thu toàn bộ nghiệp vụ hoặc thanh toán thật.
- Xem [TODO](TODO.md) để phân biệt việc hoàn thành, việc có code nhưng chưa kiểm thử đầy đủ và backlog; [release notes](docs/GENTLE_STEP_RELEASE.md) có nguồn media và phạm vi kiểm tra.

## Môi trường

- ASP.NET Core MVC/Razor, .NET 9, EF Core 9, SQL Server LocalDB `MSSQLLocalDB`.
- `global.json` ghim SDK **9.0.316**; solution `webdaythethao.sln`, có `RUN-SneakerHub.cmd`.
- App chính: `http://localhost:5073`, DB `WebDayTheThaoDb`. Môi trường QA đã dùng: cổng `5074`, DB `SneakerHubGentleUiQa`; không mặc định QA server đang chạy.
- Lỗi LocalDB ở phiên nhập source ban đầu đã được vượt qua; website đã chạy với DB. Không coi ghi chú lỗi cũ là blocker hiện tại.
- Cách restore/build/run xem [README](README.md). Chuỗi kết nối dùng Windows authentication; cấu hình riêng bằng User Secrets hoặc biến môi trường, không commit bí mật.

## Cấu trúc cần biết

- `wwwroot/css/gentle-step.css`, `header-theme.css`, `wwwroot/js/gentle-step.js` là lớp UI hiện tại, phía trên CSS/JS nghiệp vụ cũ. Kiểm tra specificity khi chỉnh; dark mode phải giữ `mix-blend-mode: normal` cho ảnh.
- `Data/customer-catalog.json` chứa catalog và nguồn ảnh; `Data/legacy-demo-slugs.json` đánh dấu demo cũ để ngừng hiển thị một lần, không xóa record/đơn.
- Seed thêm slug mới và không ghi đè giá/tồn đã tồn tại. Chỉnh JSON của slug cũ không tự cập nhật DB: cần thay đổi dữ liệu có kiểm soát khi thực hiện yêu cầu mới.
- Giá, size, tồn khởi tạo là demo. Hai video gốc giữ nguyên byte; hiệu ứng hiện là ảnh 2D, chưa có model giày xoay 360°.
- `CheckoutController.Success` đã yêu cầu Customer và lọc chủ đơn; không mở lại cách xem đơn chỉ bằng mã.
- `AccountController` chỉ cấp role Customer; chưa có model user/role nội bộ, Area Admin/Staff, chat hoặc AI.

## Phần chưa triển khai và hướng tiếp

1. Customer: cạnh tranh tồn/voucher/hủy đơn, chống gửi đơn lặp, kiểm thử dữ liệu ghi và quyền sở hữu; nhập giá/size/tồn thật.
2. Admin/Staff: nền tảng phân quyền và UI riêng. Staff hỗ trợ khách theo phạm vi được cấp; các quyền vận hành khác trong kế hoạch là đề xuất cần chốt.
3. Chat trực tiếp Customer–Staff/Admin: hội thoại, phân công, tin nhắn, trạng thái, lưu lịch sử và quyền truy cập; chưa có implementation.
4. Google/Gemini support: hỏi đáp theo dữ liệu shop, không bịa sản phẩm/đơn, thiếu dữ liệu chuyển Staff; kiểm tra quota/gói miễn phí lúc tích hợp.
5. Thanh toán thật, vận chuyển thật, migrations, test suite/CI, staging và production chưa hoàn tất. QR/MoMo/thẻ hiện mô phỏng; COD QA chỉ kiểm tra tạo đơn.

Không force-push hoặc xóa DB để giải quyết lỗi. Cập nhật TODO bằng kết quả thực thi; build pass không thay cho kiểm thử runtime. Lần bàn giao này đưa source lên `main` và cập nhật tài liệu, không triển khai website ra hosting.
