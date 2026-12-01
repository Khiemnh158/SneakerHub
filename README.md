# SneakerHub

Website bán giày thể thao đa thương hiệu, phát triển bằng ASP.NET Core MVC 9, Razor Views, Entity Framework Core 9 và SQL Server LocalDB. Bản nền nhập từ `webdaythethao_SneakerHub_V7_1_4_Hero_Zoom_FULL.zip`.

## Trạng thái ngày 01/12/2026

- Đã giải nén toàn bộ source cùng ảnh/video và mở dự án trong VS Code trên máy người dùng.
- Restore bằng package cache có sẵn và build thành công với .NET SDK 9.0.316: **0 lỗi, 0 cảnh báo**.
- Theo chủ dự án: hiện đã làm được luồng đăng nhập và UI phía khách hàng; đang tiếp tục phát triển website.
- Source có thêm mã giỏ hàng, checkout, đơn hàng, wishlist và đánh giá; các luồng này chưa được nghiệm thu đầy đủ trong phiên kiểm tra này.
- **Chưa có khu vực Admin và Staff**, chưa có tài khoản nội bộ, phân quyền quản trị hoặc màn hình vận hành đơn hàng/tồn kho.
- Lần chạy thử trước gặp lỗi khởi tạo LocalDB tại `EnsureCreatedAsync()`; cần kiểm tra lại trong phiên Windows của người phát triển. Chưa có kết quả kiểm thử trình duyệt mới để kết luận lỗi đã được giải quyết.
- Repository Private đã tạo: [Khiemnh158/SneakerHub](https://github.com/Khiemnh158/SneakerHub). Trạng thái đồng bộ cần đối chiếu với commit trên nhánh `main`.

Chi tiết chức năng, bằng chứng và công việc tiếp theo nằm trong [TODO.md](TODO.md). Bàn giao tiếp tục phát triển ở [CODEX_HANDOFF.md](CODEX_HANDOFF.md).

## Hướng phát triển

Ưu tiên hoàn thiện nền tảng tài khoản và phân quyền Customer/Admin/Staff, sau đó làm Admin quản lý danh mục/sản phẩm/biến thể/tồn kho/tài khoản; làm Staff xác nhận, xử lý và giao đơn. Tiếp theo hoàn thiện checkout, trạng thái thanh toán, kiểm thử toàn bộ hành trình và chuẩn bị triển khai. Các đề xuất này là kế hoạch, chưa được triển khai.

Xem [kế hoạch Admin, Staff và phân quyền](DEVELOPMENT_PLAN.md) để biết phạm vi từng vai trò, thay đổi dữ liệu dự kiến, thứ tự triển khai và tiêu chí nghiệm thu.

## Chức năng hiện có trong source

| Nhóm | Nội dung |
| --- | --- |
| Trang chủ | Hero video, nhóm sản phẩm nổi bật/mới, danh mục, thương hiệu và nội dung campaign |
| Sản phẩm | Tìm kiếm, lọc thương hiệu/danh mục/giới tính/môn thể thao/size/giá, sắp xếp, phân trang; trang chi tiết và sản phẩm liên quan |
| Giỏ hàng | Thêm/xóa/cập nhật số lượng, đổi biến thể, voucher và hợp nhất giỏ khách vào giỏ thành viên |
| Tài khoản | Đăng ký/đăng nhập/đăng xuất, cookie authentication, hash mật khẩu, hồ sơ, địa chỉ, đổi mật khẩu |
| Checkout | Mua hàng khách hoặc thành viên, kiểm tra tồn kho, tạo đơn, trừ tồn, lưu địa chỉ tùy chọn |
| Vận chuyển | Ước tính theo bảng khoảng cách quy ước; miễn phí khi giá trị sau giảm đạt 2 triệu đồng; chưa phải API hãng vận chuyển |
| Đơn hàng | Lịch sử, chi tiết theo tài khoản, hủy đơn chờ xác nhận có hoàn tồn, tra cứu bằng mã đơn + điện thoại |
| Yêu thích/đánh giá | Wishlist cho thành viên; đánh giá yêu cầu có đơn hoàn thành chứa sản phẩm |
| Hỗ trợ | Trang hỗ trợ tĩnh |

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

