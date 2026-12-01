# TODO và kết quả kiểm chứng

Cập nhật: 01/12/2026 (giờ Việt Nam). `[x]` ở phần chức năng chỉ xác nhận có triển khai trong source; chỉ các mục kiểm chứng mới xác nhận đã thực thi.

## Cập nhật Gentle Step

- [x] Sửa lệch menu, mở rộng tìm kiếm desktop/mobile, nút sáng/tối lưu lựa chọn.
- [x] Giữ độ sáng ảnh trong dark mode; sửa màu chữ tên sản phẩm/link chi tiết.
- [x] Tách bộ lọc đối tượng/loại giày; thay mẫu đại diện ba nhóm, thêm mẫu thật cho nữ/trẻ em.

- [x] Thiết kế lại hệ UI Customer, slogan mới, giữ hai video cũ và Nam/Nữ/Trẻ em.
- [x] 26 phối màu thuộc 16 mẫu, 6 loại giày, 72 ảnh có đối chiếu; loại danh mục minh họa sai khỏi kết quả mua sắm.
- [x] Kiểm thử đơn COD trên database QA, giỏ khách và quyền xem trang thành công.
- [x] Seed không ghi đè giá hoặc tự tăng lại tồn kho khi khởi động.
- [ ] Nhập giá, size và tồn kho thật; kiểm tra quyền media và thiết bị thật trước phát hành.

Xem [GENTLE_STEP_RELEASE.md](docs/GENTLE_STEP_RELEASE.md) cho trạng thái hiện tại. Các phần bên dưới giữ làm lịch sử bàn giao.

## Đã chuẩn bị source và môi trường (lịch sử bàn giao)

- [x] Tìm đúng archive V7.1.4 trên máy và giải nén sang thư mục riêng, không ghi đè các bản cũ.
- [x] Đọc csproj, Program.cs, cấu hình khởi chạy và chuỗi kết nối mặc định.
- [x] Mở thư mục SneakerHub_V7_1_4 và file `Views/Home/Index.cshtml` trong VS Code; xác nhận qua giao diện.
- [x] Xác định SDK mặc định dẫn đến yêu cầu reference pack không có trong cache.
- [x] Thêm `global.json` chọn SDK 9.0.316 và dùng thư mục CLI home cục bộ để tránh lỗi ghi vào thư mục người dùng.
- [x] Restore từ package cache sẵn có trên máy; build thành công: 0 warning, 0 error.
- [x] Thử chạy profile HTTP; ghi nhận lỗi SQL Network Interfaces 50 / LocalDB không tạo được automatic instance, tại Program.cs dòng khởi tạo database.
- [x] Tạo `RUN-SneakerHub.cmd` để người dùng chạy trong phiên Windows; chưa xác nhận launcher chạy thành công.
- [x] Chuẩn bị `.gitignore`, README, TODO và tài liệu bàn giao Codex.
- [x] Tạo repo Private `Khiemnh158/SneakerHub` ngày 01/12/2026 trong tab GitHub của chủ dự án. Upload source được theo dõi bằng nhánh `main` và commit remote.
- [x] Khởi tạo Git local nhánh `main`, kiểm tra `.gitignore` bỏ qua cache và build output.

## Tiến độ theo chủ dự án và kiểm tra source

- [x] Luồng đăng nhập và UI khách hàng: chủ dự án xác nhận đã làm được.
- [x] Có mã chức năng khách hàng như bảng dưới; cần nghiệm thu thực tế trước khi đánh dấu hoàn thành nghiệp vụ.
- [x] Rà lại `AccountController`, `CheckoutController`, `OrderController`, `ReviewController`, model, DbContext và cấu hình để lập kế hoạch phát triển.
- [x] Viết `DEVELOPMENT_PLAN.md`: phạm vi Customer/Admin/Staff, ma trận quyền, thay đổi dữ liệu dự kiến, lộ trình và tiêu chí nghiệm thu.
- [ ] Hoàn thiện toàn bộ hành trình khách hàng và kiểm thử end-to-end với database.
- [ ] Admin: chưa có implementation.
- [ ] Staff: chưa có implementation.

## TODO Admin/Staff ưu tiên

Checklist này là kế hoạch; xem [DEVELOPMENT_PLAN.md](DEVELOPMENT_PLAN.md) để biết chi tiết và điều kiện nghiệm thu từng mốc.

- [ ] P0: mô hình tài khoản nội bộ, role Customer/Admin/Staff, policy server, khóa tài khoản/thu hồi phiên và bootstrap Admin bằng secret.
- [ ] P0: Area/route/layout riêng cho Admin và Staff; kiểm thử truy cập trực tiếp URL và gọi POST trái quyền.
- [ ] P0: migration dữ liệu có backup; bảo vệ trang checkout success, cạnh tranh tồn/voucher và gửi đơn lặp.
- [ ] P1 Admin: thương hiệu, danh mục, sản phẩm, giá, ảnh, SKU/size/màu, trạng thái bán.
- [ ] P1 Admin: nhập/điều chỉnh tồn có lịch sử; quản lý đơn, khách, nhân viên và quyền.
- [ ] P1 Admin: voucher, kiểm duyệt review, nội dung campaign, dashboard và audit log.
- [ ] P1 Staff: hàng đợi đơn, tìm/lọc, xác nhận, đóng gói, giao, hoàn thành và ghi mã vận đơn.
- [ ] P1 Staff: hủy theo quyền/trạng thái, hoàn tồn đúng một lần, ghi người thao tác/thời gian/lý do.
- [ ] P2: trạng thái thanh toán riêng, cổng thanh toán sandbox/webhook, phí ship thực tế, hỗ trợ khách.
- [ ] P2: integration test ba vai trò, CI, cấu hình staging, backup và chuẩn bị triển khai.

## Chức năng đã có mã

| Trạng thái | Chức năng | Bằng chứng | Mức xác minh |
| --- | --- | --- | --- |
| [x] | Hero/campaign video, khối nổi bật, sản phẩm mới, danh mục và thương hiệu | `Views/Home/Index.cshtml`, `Controllers/HomeController.cs` | Đã xem source trang chủ; chưa xem website chạy |
| [x] | Bộ lọc, tìm kiếm, sắp xếp và phân trang 10 sản phẩm | `Controllers/ProductController.cs: Index` | Đã đọc logic; chưa chạy với DB |
| [x] | Chi tiết, biến thể, sản phẩm liên quan, previous/next | `Controllers/ProductController.cs: Detail`, `Views/Product/Detail.cshtml` | Đã đọc controller; cần kiểm tra UI |
| [x] | Đăng ký/đăng nhập, hash mật khẩu, cookie, merge giỏ khách | `Controllers/AccountController.cs`, `Program.cs` | Đã đọc logic; chưa kiểm thử |
| [x] | Hồ sơ, địa chỉ mặc định, xóa địa chỉ, đổi mật khẩu | `Controllers/AccountController.cs` | Đã đọc logic; chưa kiểm thử |
| [x] | Giỏ hàng, số lượng, đổi biến thể, xóa, voucher | `Controllers/CartController.cs`, `Services/CartService.cs` | Đã đọc controller; service cần kiểm thử sâu |
| [x] | Checkout, tồn kho, tạo đơn, lưu địa chỉ | `Controllers/CheckoutController.cs` | Đã đọc logic; chưa kiểm thử cạnh tranh |
| [x] | Ước tính phí ship và ngưỡng freeship | `Services/ShippingService.cs` | Đã đọc bảng quy ước và công thức |
| [x] | Lịch sử, chi tiết theo chủ đơn, hủy đơn và tra cứu | `Controllers/OrderController.cs` | Đã đọc logic; chưa kiểm thử |
| [x] | Đánh giá có điều kiện đã mua, cập nhật đánh giá | `Controllers/ReviewController.cs` | Đã đọc logic; chưa kiểm thử |
| [x] | Wishlist và trang hỗ trợ | `Controllers/WishlistController.cs`, `Controllers/SupportController.cs` | Có controller; hỗ trợ là view tĩnh |
| [x] | Entity, chỉ mục duy nhất, seed và tài nguyên CSS/JS/ảnh/video | `Data/`, `Models/`, `wwwroot/` | Đã build toàn dự án; chưa kiểm tra mọi asset trong trình duyệt |

## P0 — chạy được và bảo vệ dữ liệu trước khi mở rộng

- [ ] Khởi chạy từ phiên Windows có quyền LocalDB; xác minh instance `MSSQLLocalDB`, database demo và lỗi cụ thể trước khi sửa cấu hình.
- [ ] Xác nhận HTTP 200 ở trang chủ, sản phẩm, ảnh, CSS/JS, video; giữ log startup phục vụ chẩn đoán.
- [ ] Kiểm thử đăng ký → đăng nhập → chọn size/màu → thêm giỏ → checkout → xem/tra cứu đơn.
- [ ] Kiểm tra `CheckoutController.Success`: hiện tìm đơn bằng mã và trả nguyên order, chưa thấy điều kiện chủ sở hữu hoặc xác thực bổ sung. Thiết kế lại quyền xem và tránh lộ địa chỉ/điện thoại qua mã đơn.
- [ ] Kiểm tra transaction/concurrency cho tồn kho, voucher, hủy đơn và mã đơn; bổ sung bảo vệ khỏi oversell, dùng voucher vượt giới hạn hoặc va chạm mã.
- [ ] Kiểm tra CSRF và ràng buộc quyền ở mọi thao tác ghi; xác minh ID giỏ, item, biến thể và đơn đều thuộc phạm vi người dùng.
- [ ] Kiểm tra UTF-8 thực tế bằng trình duyệt: một số nội dung tiếng Việt hiển thị sai trong đầu ra đọc file; phân biệt lỗi hiển thị terminal với byte nguồn trước khi chỉnh hàng loạt.

## P1 — cải thiện thiết kế và trải nghiệm

- [ ] Chụp baseline trang chủ, listing, detail, giỏ, checkout ở desktop và mobile khi chạy được.
- [ ] Chuẩn hóa token màu, font, spacing, radius, trạng thái nút và typography.
- [ ] Cải thiện header/nav/search/menu mobile, vị trí giỏ hàng và tài khoản.
- [ ] Điều chỉnh hero: crop/zoom theo breakpoint, độ tương phản chữ, CTA rõ mục đích, fallback poster, bật/tắt âm thanh và giảm chuyển động.
- [ ] Chuẩn hóa product card: tỉ lệ ảnh, giá gốc/giá sale, nhãn, wishlist và trạng thái hết hàng.
- [ ] Cải thiện bộ lọc mobile, chip bộ lọc đang áp dụng, reset, trạng thái không có kết quả và phân trang.
- [ ] Trang detail: gallery/zoom, size/màu có tồn kho, bảng size, CTA và phản hồi thao tác.
- [ ] Checkout: lỗi sát trường nhập, tổng tiền rõ, ước tính phí vận chuyển minh bạch, loading và chặn gửi lặp.
- [ ] Hỗ trợ bàn phím, focus visible, label, alt text và reduced-motion.
- [ ] Giảm CSS chồng lặp trong `premium.css`; xác minh thứ tự override trước khi tách file.
- [ ] Tối ưu ảnh/video, lazy loading ngoài màn hình và tránh layout shift; đo thay vì tự công bố điểm hiệu năng.

## P2 — hoàn thiện nghiệp vụ và triển khai

- [ ] Kiểm kê phương thức thanh toán đang có; phân biệt rõ QR demo với thanh toán thực. Chỉ tích hợp cổng thật khi có yêu cầu và môi trường sandbox phù hợp.
- [ ] Xác định nhu cầu quản trị sản phẩm/tồn kho/đơn; chưa thấy Admin controller trong bộ source hiện tại.
- [ ] Chuyển từ EnsureCreated sang EF migrations có kế hoạch khi schema cần nâng cấp; không xóa DB người dùng để áp dụng thay đổi.
- [ ] Bổ sung test có ý nghĩa cho phí ship, voucher, phân quyền đơn và cạnh tranh tồn kho.
- [ ] Thiết lập CI restore/build/test sau khi repo được tạo, không khai báo test pass khi chưa chạy.
- [ ] Chuẩn bị cấu hình deploy, HTTPS, secret và database production; thực hiện deploy khi người dùng yêu cầu.

## Tiêu chí hoàn thành vòng cải thiện đầu

- Build thành công và website chạy được với database demo.
- Có ảnh trước/sau ở desktop/mobile và kết quả kiểm tra luồng mua hàng.
- Không làm mất ảnh/video, không thay cấu trúc backend ngoài phạm vi cần thiết.
- README/TODO phản ánh đúng kết quả; các mục chưa chạy giữ trạng thái chưa kiểm chứng.
- Source trên GitHub khớp commit local; chỉ đánh dấu sau khi kiểm tra remote thành công.



## Kiểm tra trước upload GitHub — 01/12/2026

- [x] Build lại `dotnet build .\webdaythethao.sln --no-restore --nologo` với SDK đã ghim: **0 lỗi, 0 cảnh báo**.
- [x] Rà các mẫu private key/token GitHub/mật khẩu trong chuỗi kết nối: không có kết quả khớp ở source được kiểm tra; đây là kiểm tra mẫu, không phải kiểm toán bảo mật toàn diện.
- [x] Kiểm tra danh sách file Git: source và asset có trong Git; không có file trên 50 MB trong danh sách tracked đã kiểm tra.
- [ ] Chưa chạy kiểm thử trình duyệt hoặc nghiệm thu database trong phiên upload này; thông tin đăng nhập/UI hoạt động là xác nhận của chủ dự án.
- [x] Upload đầy đủ source/assets và tài liệu lên repo Private `Khiemnh158/SneakerHub`, nhánh `main`; đã xác minh SHA remote khớp HEAD local bằng `git ls-remote`.
