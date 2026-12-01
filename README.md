# SneakerHub

Website bán giày thể thao đa thương hiệu, phát triển bằng ASP.NET Core MVC 9, Razor Views, Entity Framework Core 9 và SQL Server LocalDB. Bản nền nhập từ `webdaythethao_SneakerHub_V7_1_4_Hero_Zoom_FULL.zip`.

## Bản Gentle Step / 01-12-2026

Slogan: **Not just shoes, but every gentle step.** UI Customer được thiết kế lại; giữ hai video gốc và tab Nam/Nữ/Trẻ em. Có 26 sản phẩm/phối màu thuộc 16 mẫu, 6 loại giày và 72 ảnh khớp mã, thay danh mục demo dùng ảnh minh họa cũ.

Header đã được căn lại, ô tìm kiếm rộng hơn; nút sáng/tối lưu lựa chọn và giữ màu ảnh giày. Bộ lọc tách đối tượng và loại giày, có tab Unisex riêng.

Repository hiện **public**: [Khiemnh158/SneakerHub](https://github.com/Khiemnh158/SneakerHub). **Source mới nhất được bàn giao trên nhánh `main`**, gồm toàn bộ bản Gentle Step và sửa header/dark mode/catalog. Nhánh `feature/customer-gentle-step` được giữ làm tham chiếu lịch sử.

Build và kiểm thử HTTP trên SQL LocalDB đã thành công, gồm giỏ khách → đăng ký → checkout → đơn COD QA. Xem [TODO đã làm/chưa làm và mức kiểm chứng](TODO.md), [bàn giao kỹ thuật](CODEX_HANDOFF.md) và [release Gentle Step](docs/GENTLE_STEP_RELEASE.md). Giá, size và tồn kho mới là dữ liệu demo; QR/MoMo/thẻ vẫn mô phỏng. Admin/Staff, chat trực tiếp và AI Google chưa được triển khai. Chưa nghiệm thu toàn bộ nghiệp vụ hoặc triển khai production.

## Hướng phát triển

Ưu tiên ổn định Customer/checkout và dữ liệu thật; xây nền tảng tài khoản và phân quyền Customer/Admin/Staff. Admin quản lý cửa hàng theo quyền; Staff nhận và xử lý hỗ trợ khách. Tiếp theo là chat trực tiếp và AI Google/Gemini chỉ hỏi đáp theo dữ liệu shop, chuyển Staff khi không đủ thông tin. Quota/gói miễn phí cần kiểm tra lúc tích hợp. Các nghiệp vụ nhân viên vận hành đơn trong kế hoạch chi tiết còn là đề xuất cần chốt; toàn bộ phần Admin/Staff/chat/AI chưa triển khai.

Xem [kế hoạch Admin, Staff và phân quyền](DEVELOPMENT_PLAN.md) để biết phạm vi từng vai trò, thay đổi dữ liệu dự kiến, thứ tự triển khai và tiêu chí nghiệm thu.

## Chức năng hiện có trong source

| Nhóm | Nội dung |
| --- | --- |
| Trang chủ | Carousel giày 2D, nhóm sản phẩm nổi bật/mới, đối tượng/loại giày và hai campaign video gốc |
| Sản phẩm | Tìm kiếm, lọc thương hiệu/danh mục/giới tính/môn thể thao/size/giá, sắp xếp, phân trang; trang chi tiết và sản phẩm liên quan |
| Giỏ hàng | Thêm/xóa/cập nhật số lượng, đổi biến thể, voucher và hợp nhất giỏ khách vào giỏ thành viên |
| Tài khoản | Đăng ký/đăng nhập/đăng xuất, cookie authentication, hash mật khẩu, hồ sơ, địa chỉ, đổi mật khẩu |
| Checkout | Khách xem shop/thêm giỏ; thanh toán yêu cầu đăng nhập Customer, giữ giỏ và returnUrl; kiểm tra tồn, tạo đơn, trừ tồn, lưu địa chỉ tùy chọn |
| Vận chuyển | Ước tính theo bảng khoảng cách quy ước; miễn phí khi giá trị sau giảm đạt 2 triệu đồng; chưa phải API hãng vận chuyển |
| Đơn hàng | Lịch sử, chi tiết theo tài khoản, hủy đơn chờ xác nhận có hoàn tồn, tra cứu bằng mã đơn + điện thoại |
| Yêu thích/đánh giá | Wishlist cho thành viên; đánh giá yêu cầu có đơn hoàn thành chứa sản phẩm |
| Hỗ trợ | Trang hỗ trợ tĩnh; chưa có chat Staff/Admin hoặc AI |

## Chạy trên Windows

Yêu cầu .NET 9 SDK và SQL Server Express LocalDB với instance `MSSQLLocalDB`. `global.json` hiện ghim SDK 9.0.316 đã được dùng để build; máy khác cần cài phiên bản này hoặc cập nhật cấu hình SDK phù hợp sau khi kiểm chứng.

```powershell
dotnet restore .\webdaythethao.sln
dotnet build .\webdaythethao.sln --no-restore
dotnet run --project .\webdaythethao\webdaythethao.csproj --no-build --launch-profile http
```

Truy cập `http://localhost:5073` sau khi ứng dụng thông báo đang lắng nghe. Có thể nhấp đúp `RUN-SneakerHub.cmd` sau khi build; file này chờ website phản hồi rồi mở trình duyệt.

Chuỗi kết nối mặc định dùng Windows authentication và database `WebDayTheThaoDb`. Nếu cần đổi SQL Server, dùng User Secrets hoặc biến môi trường `ConnectionStrings__DefaultConnection`; không commit mật khẩu thật. Lần khởi động đầu gọi `EnsureCreatedAsync()` và seed dữ liệu, vì vậy nên dùng database dành riêng cho bản demo.

## Cấu trúc

```text
webdaythethao.sln
webdaythethao/
  Controllers/      HTTP actions
  Data/             DbContext và seed
  Models/           Entity và enum
  Services/         Giỏ hàng và phí vận chuyển
  ViewModels/       Dữ liệu biểu mẫu/giao diện
  ViewComponents/   Số lượng giỏ hàng
  Views/            Razor Views
  wwwroot/          CSS, JavaScript, ảnh và video
```

Không đưa build output, cache SDK/NuGet, database, chứng chỉ hoặc cấu hình chứa bí mật lên Git. Giữ toàn bộ asset ứng dụng cần để chạy.

